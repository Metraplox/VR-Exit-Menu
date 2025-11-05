using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace VRCUIDA.Locomotion
{
    /// <summary>
    /// Validates teleportation areas and provides visual feedback.
    /// Works with Unity XR Interaction Toolkit 3.x TeleportationAnchor and TeleportationArea.
    /// Follows Meta Quest VR best practices for comfortable teleportation.
    /// </summary>
    [RequireComponent(typeof(MeshRenderer))]
    public class TeleportAreaValidator : MonoBehaviour
    {
        [Header("Visual Feedback")]
        [Tooltip("Material for valid teleport area")]
        [SerializeField] private Material _validMaterial;

        [Tooltip("Material for invalid teleport area")]
        [SerializeField] private Material _invalidMaterial;

        [Tooltip("Material for hover state")]
        [SerializeField] private Material _hoverMaterial;

        [Header("Area Settings")]
        [Tooltip("Is this area currently accessible?")]
        [SerializeField] private bool _isAccessible = true;

        [Tooltip("Required key/item to access this area (optional)")]
        [SerializeField] private string _requiredKey = "";

        [Header("Validation Rules")]
        [Tooltip("Minimum player height to use this teleport area")]
        [SerializeField] private float _minPlayerHeight = 0.5f;

        [Tooltip("Maximum player height to use this teleport area")]
        [SerializeField] private float _maxPlayerHeight = 3.0f;

        [Header("Audio Feedback")]
        [Tooltip("Sound played when teleport is valid")]
        [SerializeField] private AudioClip _validSound;

        [Tooltip("Sound played when teleport is invalid")]
        [SerializeField] private AudioClip _invalidSound;

        [Header("Components")]
        [SerializeField] private MeshRenderer _meshRenderer;
        [SerializeField] private AudioSource _audioSource;

        [Header("Debug")]
        [SerializeField] private bool _debugMode = false;

        private BaseTeleportationInteractable _teleportInteractable;
        private Material _originalMaterial;
        private bool _isHovered = false;

        // Properties
        public bool IsAccessible
        {
            get => _isAccessible;
            set
            {
                _isAccessible = value;
                UpdateVisuals();
            }
        }

        public string RequiredKey
        {
            get => _requiredKey;
            set => _requiredKey = value;
        }

        private void Awake()
        {
            InitializeComponents();
        }

        private void Start()
        {
            UpdateVisuals();
        }

        private void OnEnable()
        {
            RegisterEvents();
        }

        private void OnDisable()
        {
            UnregisterEvents();
        }

        /// <summary>
        /// Initializes required components.
        /// </summary>
        private void InitializeComponents()
        {
            // Get mesh renderer
            if (_meshRenderer == null)
            {
                _meshRenderer = GetComponent<MeshRenderer>();
            }

            // Store original material
            if (_meshRenderer != null && _meshRenderer.material != null)
            {
                _originalMaterial = _meshRenderer.material;
            }

            // Get or add audio source
            if (_audioSource == null)
            {
                _audioSource = GetComponent<AudioSource>();
                if (_audioSource == null)
                {
                    _audioSource = gameObject.AddComponent<AudioSource>();
                    _audioSource.playOnAwake = false;
                    _audioSource.spatialBlend = 1.0f;  // 3D audio
                }
            }

            // Get teleportation interactable component
            _teleportInteractable = GetComponent<BaseTeleportationInteractable>();

            if (_debugMode)
            {
                Debug.Log($"[TeleportAreaValidator] 📍 Initialized on '{gameObject.name}'\n" +
                         $"  • Accessible: {_isAccessible}\n" +
                         $"  • Required Key: {(_requiredKey == "" ? "None" : _requiredKey)}");
            }
        }

        /// <summary>
        /// Registers to teleportation events.
        /// </summary>
        private void RegisterEvents()
        {
            if (_teleportInteractable != null)
            {
                _teleportInteractable.hoverEntered.AddListener(OnTeleportHoverEnter);
                _teleportInteractable.hoverExited.AddListener(OnTeleportHoverExit);
                _teleportInteractable.selectEntered.AddListener(OnTeleportSelect);
            }
        }

        /// <summary>
        /// Unregisters from teleportation events.
        /// </summary>
        private void UnregisterEvents()
        {
            if (_teleportInteractable != null)
            {
                _teleportInteractable.hoverEntered.RemoveListener(OnTeleportHoverEnter);
                _teleportInteractable.hoverExited.RemoveListener(OnTeleportHoverExit);
                _teleportInteractable.selectEntered.RemoveListener(OnTeleportSelect);
            }
        }

        /// <summary>
        /// Called when teleport ray hovers over this area.
        /// </summary>
        private void OnTeleportHoverEnter(UnityEngine.XR.Interaction.Toolkit.HoverEnterEventArgs args)
        {
            _isHovered = true;
            UpdateVisuals();

            if (_debugMode)
            {
                Debug.Log($"[TeleportAreaValidator] 👁️ Hover enter on '{gameObject.name}'");
            }
        }

        /// <summary>
        /// Called when teleport ray exits this area.
        /// </summary>
        private void OnTeleportHoverExit(UnityEngine.XR.Interaction.Toolkit.HoverExitEventArgs args)
        {
            _isHovered = false;
            UpdateVisuals();

            if (_debugMode)
            {
                Debug.Log($"[TeleportAreaValidator] 👁️ Hover exit on '{gameObject.name}'");
            }
        }

        /// <summary>
        /// Called when player attempts to teleport to this area.
        /// </summary>
        private void OnTeleportSelect(UnityEngine.XR.Interaction.Toolkit.SelectEnterEventArgs args)
        {
            if (_isAccessible)
            {
                PlaySound(_validSound);

                if (_debugMode)
                {
                    Debug.Log($"[TeleportAreaValidator] ✅ Teleport to '{gameObject.name}' successful!");
                }
            }
            else
            {
                PlaySound(_invalidSound);

                if (_debugMode)
                {
                    Debug.LogWarning($"[TeleportAreaValidator] ❌ Teleport to '{gameObject.name}' blocked!");
                }
            }
        }

        /// <summary>
        /// Updates visual appearance based on state.
        /// </summary>
        private void UpdateVisuals()
        {
            if (_meshRenderer == null) return;

            Material targetMaterial;

            if (_isHovered)
            {
                // Hover state - show hover material if accessible, invalid if not
                targetMaterial = _isAccessible ?
                    (_hoverMaterial != null ? _hoverMaterial : _validMaterial) :
                    _invalidMaterial;
            }
            else
            {
                // Default state
                targetMaterial = _isAccessible ? _validMaterial : _invalidMaterial;
            }

            if (targetMaterial != null)
            {
                _meshRenderer.material = targetMaterial;
            }
            else if (_originalMaterial != null)
            {
                _meshRenderer.material = _originalMaterial;
            }
        }

        /// <summary>
        /// Plays audio feedback.
        /// </summary>
        private void PlaySound(AudioClip clip)
        {
            if (_audioSource != null && clip != null)
            {
                _audioSource.PlayOneShot(clip);
            }
        }

        /// <summary>
        /// Validates if player can teleport here based on custom rules.
        /// </summary>
        public bool ValidateTeleport(GameObject player)
        {
            if (!_isAccessible)
                return false;

            // Check if player has required key (if any)
            if (!string.IsNullOrEmpty(_requiredKey))
            {
                // TODO: Implement key/inventory check system
                // For now, assume player doesn't have key
                if (_debugMode)
                {
                    Debug.LogWarning($"[TeleportAreaValidator] 🔑 Required key: {_requiredKey}");
                }
                return false;
            }

            // Check player height
            if (player != null)
            {
                float playerHeight = player.transform.position.y;
                if (playerHeight < _minPlayerHeight || playerHeight > _maxPlayerHeight)
                {
                    if (_debugMode)
                    {
                        Debug.LogWarning($"[TeleportAreaValidator] ⚠️ Player height {playerHeight}m " +
                                       $"outside valid range [{_minPlayerHeight}-{_maxPlayerHeight}m]");
                    }
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Grants access to this teleport area.
        /// </summary>
        public void GrantAccess()
        {
            IsAccessible = true;

            if (_debugMode)
            {
                Debug.Log($"[TeleportAreaValidator] 🔓 Access granted to '{gameObject.name}'");
            }
        }

        /// <summary>
        /// Revokes access to this teleport area.
        /// </summary>
        public void RevokeAccess()
        {
            IsAccessible = false;

            if (_debugMode)
            {
                Debug.Log($"[TeleportAreaValidator] 🔒 Access revoked from '{gameObject.name}'");
            }
        }

        #region Editor Gizmos

        private void OnDrawGizmos()
        {
            // Draw area bounds in editor
            Gizmos.color = _isAccessible ? Color.green : Color.red;
            Gizmos.color = new Color(Gizmos.color.r, Gizmos.color.g, Gizmos.color.b, 0.3f);

            // Draw wireframe of collider bounds
            Collider col = GetComponent<Collider>();
            if (col != null)
            {
                Gizmos.matrix = transform.localToWorldMatrix;
                Gizmos.DrawWireCube(col.bounds.center, col.bounds.size);
            }
        }

        private void OnDrawGizmosSelected()
        {
            // Draw detailed info when selected
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, 0.1f);

            // Draw height restrictions
            Gizmos.color = Color.cyan;
            Vector3 minPos = transform.position + Vector3.up * _minPlayerHeight;
            Vector3 maxPos = transform.position + Vector3.up * _maxPlayerHeight;
            Gizmos.DrawLine(minPos, maxPos);
            Gizmos.DrawWireSphere(minPos, 0.05f);
            Gizmos.DrawWireSphere(maxPos, 0.05f);
        }

        #endregion

        private void OnValidate()
        {
            // Ensure valid height ranges
            _minPlayerHeight = Mathf.Max(0f, _minPlayerHeight);
            _maxPlayerHeight = Mathf.Max(_minPlayerHeight, _maxPlayerHeight);
        }
    }
}
