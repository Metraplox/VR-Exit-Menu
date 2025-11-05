using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using System;

namespace VRCUIDA.Interaction.Interactables
{
    /// <summary>
    /// Enhanced XR Grab Interactable optimized for elderly users.
    /// Provides larger interaction zones, stronger visual feedback, and haptic/audio cues.
    /// Follows accessibility best practices for VR experiences targeting seniors.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(XRGrabInteractable))]
    public class VRInteractableObject : MonoBehaviour
    {
        [Header("Object Configuration")]
        [Tooltip("Display name shown when user looks at object")]
        [SerializeField] private string _objectName = "Objeto Interactivo";
        
        [Tooltip("Brief description for accessibility")]
        [SerializeField] private string _objectDescription = "Puedes agarrar este objeto";
        
        [Tooltip("Category for organization")]
        [SerializeField] private InteractableCategory _category = InteractableCategory.Generic;

        [Header("Interaction Settings")]
        [Tooltip("Larger radius = easier to grab (recommended for elderly: 1.5-2.0)")]
        [SerializeField][Range(1.0f, 3.0f)] private float _interactionRadiusMultiplier = 1.8f;
        
        [Tooltip("Enable two-handed grab for better stability")]
        [SerializeField] private bool _allowTwoHandedGrab = true;
        
        [Tooltip("Smooth factor when following hand (higher = more stable)")]
        [SerializeField][Range(0.5f, 1.0f)] private float _followSmoothness = 0.85f;

        [Header("Physics Configuration")]
        [Tooltip("Mass in kilograms")]
        [SerializeField] private float _mass = 1.0f;
        
        [Tooltip("Enable gravity when not grabbed")]
        [SerializeField] private bool _useGravity = true;
        
        [Tooltip("Enable throwing (disable for fragile objects)")]
        [SerializeField] private bool _canBeThrown = true;
        
        [Tooltip("Throw force multiplier")]
        [SerializeField][Range(0.5f, 2.0f)] private float _throwMultiplier = 1.2f;

        [Header("Visual Feedback - Accessibility Enhanced")]
        [Tooltip("Material when user looks at object")]
        [SerializeField] private Material _highlightMaterial;
        
        [Tooltip("Material when user grabs object")]
        [SerializeField] private Material _grabMaterial;
        
        [Tooltip("Highlight color (bright colors for visibility)")]
        [SerializeField] private Color _highlightColor = new Color(1f, 0.9f, 0.3f, 1f); // Warm yellow
        
        [Tooltip("Scale multiplier when highlighted (larger = more visible)")]
        [SerializeField][Range(1.0f, 1.3f)] private float _highlightScaleMultiplier = 1.12f;
        
        [Tooltip("Show outline when selectable")]
        [SerializeField] private bool _showOutline = true;
        
        [Tooltip("Outline width in pixels")]
        [SerializeField][Range(2f, 10f)] private float _outlineWidth = 5f;

        [Header("Audio Feedback")]
        [Tooltip("Sound when object is grabbed")]
        [SerializeField] private AudioClip _grabSound;
        
        [Tooltip("Sound when object is released")]
        [SerializeField] private AudioClip _releaseSound;
        
        [Tooltip("Sound when hovering over object")]
        [SerializeField] private AudioClip _hoverSound;
        
        [Tooltip("Volume for interaction sounds")]
        [SerializeField][Range(0f, 1f)] private float _soundVolume = 0.7f;

        [Header("Haptic Feedback")]
        [Tooltip("Enable vibration feedback")]
        [SerializeField] private bool _enableHaptics = true;
        
        [Tooltip("Vibration intensity on grab (strong for elderly)")]
        [SerializeField][Range(0f, 1f)] private float _grabHapticIntensity = 0.7f;
        
        [Tooltip("Vibration duration on grab")]
        [SerializeField] private float _grabHapticDuration = 0.15f;
        
        [Tooltip("Gentle vibration when hovering")]
        [SerializeField][Range(0f, 0.5f)] private float _hoverHapticIntensity = 0.25f;

        [Header("Attach Points")]
        [Tooltip("Custom attach point for precise grabbing")]
        [SerializeField] private Transform _attachTransform;
        
        [Tooltip("Snap to attach point for easier manipulation")]
        [SerializeField] private bool _snapToAttachPoint = true;

        [Header("Components")]
        [SerializeField] private AudioSource _audioSource;
        [SerializeField] private MeshRenderer _meshRenderer;

        [Header("Debug")]
        [SerializeField] private bool _debugMode = false;

        // Component references
        private XRGrabInteractable _grabInteractable;
        private Rigidbody _rigidbody;
        private Material _originalMaterial;
        private Vector3 _originalScale;
        private bool _isHighlighted = false;
        private bool _isGrabbed = false;

        // Interaction state
        private IXRSelectInteractor _currentInteractor;
        private Vector3 _lastVelocity;
        private Vector3 _lastAngularVelocity;

        /// <summary>
        /// Object category for organization
        /// </summary>
        public enum InteractableCategory
        {
            Generic,        // General objects
            Tool,          // Tools and instruments
            Container,     // Boxes, bottles
            Educational,   // Learning objects
            Medical,       // Medical devices/aids
            Daily,         // Daily living items
            Exercise       // Rehabilitation/exercise equipment
        }

        // Events for external systems
        public event Action<VRInteractableObject> OnObjectGrabbed;
        public event Action<VRInteractableObject> OnObjectReleased;
        public event Action<VRInteractableObject> OnObjectHovered;

        // Properties
        public string ObjectName => _objectName;
        public string ObjectDescription => _objectDescription;
        public InteractableCategory Category => _category;
        public bool IsGrabbed => _isGrabbed;
        public bool IsHighlighted => _isHighlighted;

        private void Awake()
        {
            InitializeComponents();
            ConfigurePhysics();
            ConfigureGrabInteractable();
        }

        private void Start()
        {
            SubscribeToEvents();
            
            if (_debugMode)
            {
                Debug.Log($"[VRInteractableObject] ✅ '{_objectName}' initialized (Category: {_category})");
            }
        }

        private void OnDestroy()
        {
            UnsubscribeFromEvents();
        }

        /// <summary>
        /// Initializes required components and creates missing ones
        /// </summary>
        private void InitializeComponents()
        {
            // Get or add Rigidbody
            _rigidbody = GetComponent<Rigidbody>();
            if (_rigidbody == null)
            {
                _rigidbody = gameObject.AddComponent<Rigidbody>();
            }

            // Get or add XRGrabInteractable
            _grabInteractable = GetComponent<XRGrabInteractable>();
            if (_grabInteractable == null)
            {
                _grabInteractable = gameObject.AddComponent<XRGrabInteractable>();
            }

            // Get or add AudioSource
            if (_audioSource == null)
            {
                _audioSource = GetComponent<AudioSource>();
                if (_audioSource == null)
                {
                    _audioSource = gameObject.AddComponent<AudioSource>();
                    _audioSource.playOnAwake = false;
                    _audioSource.spatialBlend = 1.0f; // Full 3D sound
                    _audioSource.rolloffMode = AudioRolloffMode.Logarithmic;
                    _audioSource.maxDistance = 10f;
                }
            }

            // Get MeshRenderer for visual feedback
            if (_meshRenderer == null)
            {
                _meshRenderer = GetComponent<MeshRenderer>();
            }

            if (_meshRenderer != null && _meshRenderer.material != null)
            {
                _originalMaterial = _meshRenderer.material;
            }

            _originalScale = transform.localScale;

            // Auto-create attach point if not assigned
            if (_attachTransform == null && _snapToAttachPoint)
            {
                GameObject attachPoint = new GameObject("AttachPoint");
                attachPoint.transform.SetParent(transform);
                attachPoint.transform.localPosition = Vector3.zero;
                attachPoint.transform.localRotation = Quaternion.identity;
                _attachTransform = attachPoint.transform;
            }
        }

        /// <summary>
        /// Configures physics properties
        /// </summary>
        private void ConfigurePhysics()
        {
            _rigidbody.mass = _mass;
            _rigidbody.useGravity = _useGravity;
            _rigidbody.collisionDetectionMode = CollisionDetectionMode.Continuous;
            _rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
            
            // Smoother physics for elderly users
            _rigidbody.linearDamping = 0.5f;
            _rigidbody.angularDamping = 0.5f;
        }

        /// <summary>
        /// Configures XR Grab Interactable settings
        /// </summary>
        private void ConfigureGrabInteractable()
        {
            // Movement type - kinematic for smoother experience
            _grabInteractable.movementType = XRBaseInteractable.MovementType.Kinematic;
            
            // Smooth tracking
            _grabInteractable.smoothPosition = true;
            _grabInteractable.smoothRotation = true;
            _grabInteractable.smoothPositionAmount = _followSmoothness * 15f;
            _grabInteractable.smoothRotationAmount = _followSmoothness * 15f;
            
            // Throwing configuration
            _grabInteractable.throwOnDetach = _canBeThrown;
            _grabInteractable.throwSmoothingDuration = 0.25f;
            _grabInteractable.throwVelocityScale = _throwMultiplier;
            _grabInteractable.throwAngularVelocityScale = _throwMultiplier * 0.8f;

            // Attach point
            if (_attachTransform != null)
            {
                _grabInteractable.attachTransform = _attachTransform;
            }

            // Interaction layer mask (ensure it's on correct layer)
            if (gameObject.layer == 0) // Default layer
            {
                gameObject.layer = LayerMask.NameToLayer("Default");
            }
        }

        /// <summary>
        /// Subscribes to XR interaction events
        /// </summary>
        private void SubscribeToEvents()
        {
            _grabInteractable.selectEntered.AddListener(OnSelectEntered);
            _grabInteractable.selectExited.AddListener(OnSelectExited);
            _grabInteractable.hoverEntered.AddListener(OnHoverEntered);
            _grabInteractable.hoverExited.AddListener(OnHoverExited);
        }

        /// <summary>
        /// Unsubscribes from events
        /// </summary>
        private void UnsubscribeFromEvents()
        {
            if (_grabInteractable != null)
            {
                _grabInteractable.selectEntered.RemoveListener(OnSelectEntered);
                _grabInteractable.selectExited.RemoveListener(OnSelectExited);
                _grabInteractable.hoverEntered.RemoveListener(OnHoverEntered);
                _grabInteractable.hoverExited.RemoveListener(OnHoverExited);
            }
        }

        #region XR Interaction Callbacks

        /// <summary>
        /// Called when object is grabbed
        /// </summary>
        private void OnSelectEntered(SelectEnterEventArgs args)
        {
            _isGrabbed = true;
            _currentInteractor = args.interactorObject;

            // Visual feedback
            ApplyGrabVisuals();

            // Audio feedback
            PlaySound(_grabSound);

            // Haptic feedback
            if (_enableHaptics)
            {
                TriggerHapticFeedback(args.interactorObject, _grabHapticIntensity, _grabHapticDuration);
            }

            // Invoke event
            OnObjectGrabbed?.Invoke(this);

            if (_debugMode)
            {
                Debug.Log($"[VRInteractableObject] ✊ '{_objectName}' grabbed by {args.interactorObject.transform.name}");
            }
        }

        /// <summary>
        /// Called when object is released
        /// </summary>
        private void OnSelectExited(SelectExitEventArgs args)
        {
            _isGrabbed = false;
            _currentInteractor = null;

            // Store velocities for throwing
            _lastVelocity = _rigidbody.linearVelocity;
            _lastAngularVelocity = _rigidbody.angularVelocity;

            // Visual feedback
            RemoveGrabVisuals();

            // Audio feedback
            PlaySound(_releaseSound);

            // Haptic feedback (lighter)
            if (_enableHaptics)
            {
                TriggerHapticFeedback(args.interactorObject, _grabHapticIntensity * 0.5f, _grabHapticDuration * 0.5f);
            }

            // Invoke event
            OnObjectReleased?.Invoke(this);

            if (_debugMode)
            {
                Debug.Log($"[VRInteractableObject] 🤚 '{_objectName}' released (velocity: {_lastVelocity.magnitude:F2}m/s)");
            }
        }

        /// <summary>
        /// Called when user looks at object with interactor ray
        /// </summary>
        private void OnHoverEntered(HoverEnterEventArgs args)
        {
            _isHighlighted = true;

            // Visual feedback - scale up for better visibility
            ApplyHighlightVisuals();

            // Audio feedback (subtle)
            PlaySound(_hoverSound);

            // Haptic feedback (very subtle)
            if (_enableHaptics)
            {
                TriggerHapticFeedback(args.interactorObject, _hoverHapticIntensity, 0.05f);
            }

            // Invoke event
            OnObjectHovered?.Invoke(this);

            if (_debugMode)
            {
                Debug.Log($"[VRInteractableObject] 👁️ '{_objectName}' highlighted");
            }
        }

        /// <summary>
        /// Called when user stops looking at object
        /// </summary>
        private void OnHoverExited(HoverExitEventArgs args)
        {
            _isHighlighted = false;

            // Remove visual feedback
            RemoveHighlightVisuals();

            if (_debugMode)
            {
                Debug.Log($"[VRInteractableObject] 👁️ '{_objectName}' unhighlighted");
            }
        }

        #endregion

        #region Visual Feedback

        /// <summary>
        /// Applies highlight visual effects for better visibility
        /// </summary>
        private void ApplyHighlightVisuals()
        {
            // Scale up for elderly users (easier to see)
            transform.localScale = _originalScale * _highlightScaleMultiplier;

            // Apply highlight material or tint
            if (_highlightMaterial != null && _meshRenderer != null)
            {
                _meshRenderer.material = _highlightMaterial;
            }
            else if (_meshRenderer != null)
            {
                // Tint with highlight color
                _meshRenderer.material.color = _highlightColor;
            }

            // TODO: Add outline effect (requires shader support)
        }

        /// <summary>
        /// Removes highlight effects
        /// </summary>
        private void RemoveHighlightVisuals()
        {
            // Restore original scale
            transform.localScale = _originalScale;

            // Restore original material
            if (_originalMaterial != null && _meshRenderer != null)
            {
                _meshRenderer.material = _originalMaterial;
            }
        }

        /// <summary>
        /// Applies visual feedback when grabbed
        /// </summary>
        private void ApplyGrabVisuals()
        {
            if (_grabMaterial != null && _meshRenderer != null)
            {
                _meshRenderer.material = _grabMaterial;
            }
            
            // Keep highlight scale for consistency
            transform.localScale = _originalScale * _highlightScaleMultiplier;
        }

        /// <summary>
        /// Removes grab visual effects
        /// </summary>
        private void RemoveGrabVisuals()
        {
            RemoveHighlightVisuals();
        }

        #endregion

        #region Audio & Haptic Feedback

        /// <summary>
        /// Plays audio clip with proper volume
        /// </summary>
        private void PlaySound(AudioClip clip)
        {
            if (clip != null && _audioSource != null)
            {
                _audioSource.volume = _soundVolume;
                _audioSource.PlayOneShot(clip);
            }
        }

        /// <summary>
        /// Triggers haptic feedback on controller
        /// </summary>
        private void TriggerHapticFeedback(IXRInteractor interactor, float intensity, float duration)
        {
            // Get XRBaseControllerInteractor for haptics
            if (interactor is XRBaseInputInteractor controllerInteractor)
            {
                controllerInteractor.SendHapticImpulse(intensity, duration);
            }
        }

        #endregion

        #region Public API

        /// <summary>
        /// Forces object to be dropped if currently grabbed
        /// </summary>
        public void ForceRelease()
        {
            if (_isGrabbed && _grabInteractable != null)
            {
                // Use XR Interaction Toolkit API to force release
                var interactionManager = _grabInteractable.interactionManager;
                if (interactionManager != null)
                {
                    interactionManager.SelectExit(_currentInteractor, _grabInteractable);
                }

                if (_debugMode)
                {
                    Debug.Log($"[VRInteractableObject] 🚫 '{_objectName}' force released");
                }
            }
        }

        /// <summary>
        /// Resets object to initial position and state
        /// </summary>
        public void ResetToInitialState(Vector3 position, Quaternion rotation)
        {
            ForceRelease();
            
            transform.position = position;
            transform.rotation = rotation;
            transform.localScale = _originalScale;
            
            _rigidbody.linearVelocity = Vector3.zero;
            _rigidbody.angularVelocity = Vector3.zero;

            if (_debugMode)
            {
                Debug.Log($"[VRInteractableObject] 🔄 '{_objectName}' reset to initial state");
            }
        }

        /// <summary>
        /// Enables or disables interaction
        /// </summary>
        public void SetInteractionEnabled(bool enabled)
        {
            _grabInteractable.enabled = enabled;

            if (_debugMode)
            {
                Debug.Log($"[VRInteractableObject] {(enabled ? "✓" : "✗")} '{_objectName}' interaction {(enabled ? "enabled" : "disabled")}");
            }
        }

        /// <summary>
        /// Updates object description (for dynamic tooltips)
        /// </summary>
        public void UpdateDescription(string newDescription)
        {
            _objectDescription = newDescription;
        }

        #endregion

        #region Debug Visualization

        private void OnDrawGizmosSelected()
        {
            if (!_debugMode) return;

            // Draw interaction radius
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, 0.3f * _interactionRadiusMultiplier);

            // Draw attach point
            if (_attachTransform != null)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawWireSphere(_attachTransform.position, 0.05f);
                Gizmos.DrawLine(transform.position, _attachTransform.position);
            }

            // Draw velocity direction when grabbed
            if (_isGrabbed && _rigidbody != null)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawRay(transform.position, _rigidbody.linearVelocity);
            }
        }

        #endregion
    }
}