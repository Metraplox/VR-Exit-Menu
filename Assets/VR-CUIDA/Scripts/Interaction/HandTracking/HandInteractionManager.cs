using UnityEngine;
using UnityEngine.XR.Hands;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace VRCUIDA.Interaction.HandTracking
{
    /// <summary>
    /// Manages hand-based interactions for grabbing and manipulating objects in VR.
    /// Allows users to interact without controllers using hand tracking.
    /// Compatible with Meta Quest 2/3 hand tracking features.
    /// </summary>
    public class HandInteractionManager : MonoBehaviour
    {
        [Header("Hand References")]
        [Tooltip("Left hand gesture detector")]
        [SerializeField] private HandGestureDetector _leftHandGesture;
        
        [Tooltip("Right hand gesture detector")]
        [SerializeField] private HandGestureDetector _rightHandGesture;

        [Header("Interaction Settings")]
        [Tooltip("Maximum distance to grab objects (meters)")]
        [SerializeField] private float _grabDistance = 0.1f;
        
        [Tooltip("Maximum distance for raycast interactions (meters)")]
        [SerializeField] private float _raycastDistance = 3.0f;
        
        [Tooltip("Layer mask for interactable objects")]
        [SerializeField] private LayerMask _interactableLayers = ~0;

        [Header("Grab Settings")]
        [Tooltip("Smooth factor for object following hand")]
        [SerializeField][Range(0f, 1f)] private float _grabSmoothness = 0.8f;
        
        [Tooltip("Enable physics when throwing objects")]
        [SerializeField] private bool _enableThrowPhysics = true;
        
        [Tooltip("Throw force multiplier")]
        [SerializeField] private float _throwForceMultiplier = 1.5f;

        [Header("Visual Feedback")]
        [Tooltip("Show ray when pointing")]
        [SerializeField] private bool _showPointingRay = true;
        
        [Tooltip("Ray color")]
        [SerializeField] private Color _rayColor = Color.cyan;
        
        [Tooltip("Ray width")]
        [SerializeField] private float _rayWidth = 0.005f;

        [Header("Audio Feedback")]
        [Tooltip("Sound when grabbing object")]
        [SerializeField] private AudioClip _grabSound;
        
        [Tooltip("Sound when releasing object")]
        [SerializeField] private AudioClip _releaseSound;

        [Header("Components")]
        [SerializeField] private AudioSource _audioSource;
        [SerializeField] private LineRenderer _leftRayLine;
        [SerializeField] private LineRenderer _rightRayLine;

        [Header("Debug")]
        [SerializeField] private bool _debugMode = false;

        // Current grabbed objects
        private XRGrabInteractable _leftGrabbedObject;
        private XRGrabInteractable _rightGrabbedObject;

        // Current hovered objects (for raycast)
        private GameObject _leftHoveredObject;
        private GameObject _rightHoveredObject;

        // Hand velocities for throwing
        private Vector3 _leftHandVelocity;
        private Vector3 _rightHandVelocity;
        private Vector3 _leftHandLastPosition;
        private Vector3 _rightHandLastPosition;

        private void Awake()
        {
            InitializeComponents();
        }

        private void Start()
        {
            SubscribeToGestureEvents();
        }

        private void Update()
        {
            UpdateHandVelocities();
            UpdateRayInteractions();
            UpdateGrabbedObjects();
        }

        private void OnDestroy()
        {
            UnsubscribeFromGestureEvents();
        }

        /// <summary>
        /// Initializes required components
        /// </summary>
        private void InitializeComponents()
        {
            // Auto-find gesture detectors if not assigned
            if (_leftHandGesture == null)
            {
                var gestures = FindObjectsByType<HandGestureDetector>(FindObjectsSortMode.None);
                foreach (var gesture in gestures)
                {
                    if (gesture.Hand == HandGestureDetector.Handedness.Left)
                        _leftHandGesture = gesture;
                    else if (gesture.Hand == HandGestureDetector.Handedness.Right)
                        _rightHandGesture = gesture;
                }
            }

            // Get or create audio source
            if (_audioSource == null)
            {
                _audioSource = gameObject.AddComponent<AudioSource>();
                _audioSource.playOnAwake = false;
                _audioSource.spatialBlend = 0.5f;
            }

            // Create line renderers for rays
            if (_showPointingRay)
            {
                CreateRayLineRenderer(ref _leftRayLine, "LeftHandRay");
                CreateRayLineRenderer(ref _rightRayLine, "RightHandRay");
            }

            if (_debugMode)
            {
                Debug.Log($"[HandInteractionManager] 🤲 Initialized:\n" +
                         $"  • Left Hand: {(_leftHandGesture != null ? "✓" : "✗")}\n" +
                         $"  • Right Hand: {(_rightHandGesture != null ? "✓" : "✗")}");
            }
        }

        /// <summary>
        /// Creates a line renderer for visual ray feedback
        /// </summary>
        private void CreateRayLineRenderer(ref LineRenderer lineRenderer, string name)
        {
            GameObject rayObj = new GameObject(name);
            rayObj.transform.SetParent(transform);
            
            lineRenderer = rayObj.AddComponent<LineRenderer>();
            lineRenderer.startWidth = _rayWidth;
            lineRenderer.endWidth = _rayWidth;
            lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
            lineRenderer.startColor = _rayColor;
            lineRenderer.endColor = new Color(_rayColor.r, _rayColor.g, _rayColor.b, 0.5f);
            lineRenderer.positionCount = 2;
            lineRenderer.enabled = false;

            // Use simple shader for performance
            lineRenderer.useWorldSpace = true;
            lineRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            lineRenderer.receiveShadows = false;
        }

        /// <summary>
        /// Subscribes to hand gesture events
        /// </summary>
        private void SubscribeToGestureEvents()
        {
            if (_leftHandGesture != null)
            {
                _leftHandGesture.OnGestureDetected += OnLeftHandGesture;
                _leftHandGesture.OnGestureReleased += OnLeftHandGestureReleased;
            }

            if (_rightHandGesture != null)
            {
                _rightHandGesture.OnGestureDetected += OnRightHandGesture;
                _rightHandGesture.OnGestureReleased += OnRightHandGestureReleased;
            }
        }

        /// <summary>
        /// Unsubscribes from hand gesture events
        /// </summary>
        private void UnsubscribeFromGestureEvents()
        {
            if (_leftHandGesture != null)
            {
                _leftHandGesture.OnGestureDetected -= OnLeftHandGesture;
                _leftHandGesture.OnGestureReleased -= OnLeftHandGestureReleased;
            }

            if (_rightHandGesture != null)
            {
                _rightHandGesture.OnGestureDetected -= OnRightHandGesture;
                _rightHandGesture.OnGestureReleased -= OnRightHandGestureReleased;
            }
        }

        /// <summary>
        /// Updates hand velocities for throw physics
        /// </summary>
        private void UpdateHandVelocities()
        {
            if (_leftHandGesture != null && _leftHandGesture.IsHandTracked)
            {
                Vector3 currentPos = _leftHandGesture.transform.position;
                _leftHandVelocity = (currentPos - _leftHandLastPosition) / Time.deltaTime;
                _leftHandLastPosition = currentPos;
            }

            if (_rightHandGesture != null && _rightHandGesture.IsHandTracked)
            {
                Vector3 currentPos = _rightHandGesture.transform.position;
                _rightHandVelocity = (currentPos - _rightHandLastPosition) / Time.deltaTime;
                _rightHandLastPosition = currentPos;
            }
        }

        /// <summary>
        /// Updates ray-based interactions for pointing gesture
        /// </summary>
        private void UpdateRayInteractions()
        {
            // Left hand
            if (_leftHandGesture != null && 
                _leftHandGesture.CurrentGesture == HandGestureDetector.GestureType.Point)
            {
                PerformRaycast(_leftHandGesture.transform, ref _leftHoveredObject, _leftRayLine);
            }
            else
            {
                if (_leftRayLine != null) _leftRayLine.enabled = false;
                _leftHoveredObject = null;
            }

            // Right hand
            if (_rightHandGesture != null && 
                _rightHandGesture.CurrentGesture == HandGestureDetector.GestureType.Point)
            {
                PerformRaycast(_rightHandGesture.transform, ref _rightHoveredObject, _rightRayLine);
            }
            else
            {
                if (_rightRayLine != null) _rightRayLine.enabled = false;
                _rightHoveredObject = null;
            }
        }

        /// <summary>
        /// Performs raycast from hand for distance interaction
        /// </summary>
        private void PerformRaycast(Transform handTransform, ref GameObject hoveredObject, LineRenderer lineRenderer)
        {
            Ray ray = new Ray(handTransform.position, handTransform.forward);
            
            if (Physics.Raycast(ray, out RaycastHit hit, _raycastDistance, _interactableLayers))
            {
                hoveredObject = hit.collider.gameObject;

                // Update line renderer
                if (lineRenderer != null)
                {
                    lineRenderer.enabled = true;
                    lineRenderer.SetPosition(0, handTransform.position);
                    lineRenderer.SetPosition(1, hit.point);
                }

                // Visual feedback on hovered object
                // TODO: Implement highlight effect
            }
            else
            {
                hoveredObject = null;

                // Draw full-length ray
                if (lineRenderer != null)
                {
                    lineRenderer.enabled = true;
                    lineRenderer.SetPosition(0, handTransform.position);
                    lineRenderer.SetPosition(1, handTransform.position + handTransform.forward * _raycastDistance);
                }
            }
        }

        /// <summary>
        /// Updates position of grabbed objects
        /// </summary>
        private void UpdateGrabbedObjects()
        {
            // Update left grabbed object
            if (_leftGrabbedObject != null && _leftHandGesture != null)
            {
                UpdateGrabbedObjectPosition(
                    _leftGrabbedObject, 
                    _leftHandGesture.transform.position,
                    _leftHandGesture.transform.rotation
                );
            }

            // Update right grabbed object
            if (_rightGrabbedObject != null && _rightHandGesture != null)
            {
                UpdateGrabbedObjectPosition(
                    _rightGrabbedObject, 
                    _rightHandGesture.transform.position,
                    _rightHandGesture.transform.rotation
                );
            }
        }

        /// <summary>
        /// Updates grabbed object position smoothly
        /// </summary>
        private void UpdateGrabbedObjectPosition(XRGrabInteractable grabbedObject, Vector3 targetPos, Quaternion targetRot)
        {
            if (grabbedObject == null) return;

            Transform objTransform = grabbedObject.transform;
            
            // Smooth position
            objTransform.position = Vector3.Lerp(
                objTransform.position, 
                targetPos, 
                _grabSmoothness
            );

            // Smooth rotation
            objTransform.rotation = Quaternion.Slerp(
                objTransform.rotation, 
                targetRot, 
                _grabSmoothness
            );
        }

        #region Gesture Event Handlers

        /// <summary>
        /// Called when left hand gesture is detected
        /// </summary>
        private void OnLeftHandGesture(HandGestureDetector.GestureType gesture)
        {
            switch (gesture)
            {
                case HandGestureDetector.GestureType.Grab:
                    TryGrabObject(_leftHandGesture.transform.position, ref _leftGrabbedObject);
                    break;

                case HandGestureDetector.GestureType.Pinch:
                    if (_leftHoveredObject != null)
                    {
                        TryInteractWithUI(_leftHoveredObject);
                    }
                    break;
            }

            if (_debugMode)
            {
                Debug.Log($"[HandInteractionManager] 👈 Left hand: {gesture}");
            }
        }

        /// <summary>
        /// Called when left hand gesture is released
        /// </summary>
        private void OnLeftHandGestureReleased(HandGestureDetector.GestureType gesture)
        {
            if (gesture == HandGestureDetector.GestureType.Grab && _leftGrabbedObject != null)
            {
                ReleaseObject(ref _leftGrabbedObject, _leftHandVelocity);
            }
        }

        /// <summary>
        /// Called when right hand gesture is detected
        /// </summary>
        private void OnRightHandGesture(HandGestureDetector.GestureType gesture)
        {
            switch (gesture)
            {
                case HandGestureDetector.GestureType.Grab:
                    TryGrabObject(_rightHandGesture.transform.position, ref _rightGrabbedObject);
                    break;

                case HandGestureDetector.GestureType.Pinch:
                    if (_rightHoveredObject != null)
                    {
                        TryInteractWithUI(_rightHoveredObject);
                    }
                    break;
            }

            if (_debugMode)
            {
                Debug.Log($"[HandInteractionManager] 👉 Right hand: {gesture}");
            }
        }

        /// <summary>
        /// Called when right hand gesture is released
        /// </summary>
        private void OnRightHandGestureReleased(HandGestureDetector.GestureType gesture)
        {
            if (gesture == HandGestureDetector.GestureType.Grab && _rightGrabbedObject != null)
            {
                ReleaseObject(ref _rightGrabbedObject, _rightHandVelocity);
            }
        }

        #endregion

        #region Interaction Methods

        /// <summary>
        /// Attempts to grab nearest object
        /// </summary>
        private void TryGrabObject(Vector3 handPosition, ref XRGrabInteractable grabbedObject)
        {
            // Find all nearby grabable objects
            Collider[] nearbyColliders = Physics.OverlapSphere(handPosition, _grabDistance, _interactableLayers);
            
            XRGrabInteractable closestGrabbable = null;
            float closestDistance = float.MaxValue;

            foreach (var collider in nearbyColliders)
            {
                var grabbable = collider.GetComponent<XRGrabInteractable>();
                if (grabbable != null && !grabbable.isSelected)
                {
                    float distance = Vector3.Distance(handPosition, collider.transform.position);
                    if (distance < closestDistance)
                    {
                        closestDistance = distance;
                        closestGrabbable = grabbable;
                    }
                }
            }

            if (closestGrabbable != null)
            {
                grabbedObject = closestGrabbable;
                PlaySound(_grabSound);

                if (_debugMode)
                {
                    Debug.Log($"[HandInteractionManager] ✊ Grabbed: {closestGrabbable.gameObject.name}");
                }
            }
        }

        /// <summary>
        /// Releases grabbed object with throw physics
        /// </summary>
        private void ReleaseObject(ref XRGrabInteractable grabbedObject, Vector3 handVelocity)
        {
            if (grabbedObject == null) return;

            PlaySound(_releaseSound);

            // Apply throw physics
            if (_enableThrowPhysics)
            {
                Rigidbody rb = grabbedObject.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.linearVelocity = handVelocity * _throwForceMultiplier;
                }
            }

            if (_debugMode)
            {
                Debug.Log($"[HandInteractionManager] 🤚 Released: {grabbedObject.gameObject.name} " +
                         $"(velocity: {handVelocity.magnitude:F2}m/s)");
            }

            grabbedObject = null;
        }

        /// <summary>
        /// Attempts to interact with UI element
        /// </summary>
        private void TryInteractWithUI(GameObject uiObject)
        {
            // Check if object has button component
            var button = uiObject.GetComponent<UnityEngine.UI.Button>();
            if (button != null)
            {
                button.onClick.Invoke();
                PlaySound(_grabSound);

                if (_debugMode)
                {
                    Debug.Log($"[HandInteractionManager] 🖱️ Clicked UI: {uiObject.name}");
                }
            }
        }

        /// <summary>
        /// Plays audio feedback
        /// </summary>
        private void PlaySound(AudioClip clip)
        {
            if (_audioSource != null && clip != null)
            {
                _audioSource.PlayOneShot(clip);
            }
        }

        #endregion

        #region Public API

        /// <summary>
        /// Gets whether left hand is grabbing something
        /// </summary>
        public bool IsLeftHandGrabbing()
        {
            return _leftGrabbedObject != null;
        }

        /// <summary>
        /// Gets whether right hand is grabbing something
        /// </summary>
        public bool IsRightHandGrabbing()
        {
            return _rightGrabbedObject != null;
        }

        /// <summary>
        /// Forces release of all grabbed objects
        /// </summary>
        public void ReleaseAllObjects()
        {
            if (_leftGrabbedObject != null)
            {
                ReleaseObject(ref _leftGrabbedObject, Vector3.zero);
            }

            if (_rightGrabbedObject != null)
            {
                ReleaseObject(ref _rightGrabbedObject, Vector3.zero);
            }
        }

        #endregion

        private void OnValidate()
        {
            _grabDistance = Mathf.Max(0.01f, _grabDistance);
            _raycastDistance = Mathf.Max(0.1f, _raycastDistance);
            _grabSmoothness = Mathf.Clamp01(_grabSmoothness);
            _throwForceMultiplier = Mathf.Max(0f, _throwForceMultiplier);
            _rayWidth = Mathf.Max(0.001f, _rayWidth);
        }
    }
}
