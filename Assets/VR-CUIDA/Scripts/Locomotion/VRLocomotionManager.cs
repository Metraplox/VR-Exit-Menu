using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Movement;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Turning;

namespace VRCUIDA.Locomotion
{
    /// <summary>
    /// Manages all locomotion systems for VR including teleportation, continuous movement, and turning.
    /// Follows Unity XR Interaction Toolkit 3.x best practices and Meta Quest optimization guidelines.
    /// </summary>
    [DisallowMultipleComponent]
    public class VRLocomotionManager : MonoBehaviour
    {
        [Header("Locomotion Mode")]
        [Tooltip("Current active locomotion mode")]
        [SerializeField] private LocomotionMode _currentMode = LocomotionMode.Teleportation;

        [Header("Movement Settings")]
        [Tooltip("Speed for continuous movement in m/s")]
        [SerializeField] private float _moveSpeed = 2.0f;
        
        [Tooltip("Speed multiplier when sprint button is held")]
        [SerializeField] private float _sprintMultiplier = 1.5f;

        [Header("Turning Settings")]
        [Tooltip("Degrees to turn per snap turn activation")]
        [SerializeField] private float _snapTurnAmount = 45.0f;
        
        [Tooltip("Speed of continuous turning in degrees/s")]
        [SerializeField] private float _continuousTurnSpeed = 60.0f;

        [Header("Teleportation Settings")]
        [Tooltip("Maximum teleportation distance in meters")]
        [SerializeField] private float _maxTeleportDistance = 10.0f;
        
        [Tooltip("Duration of teleportation fade effect")]
        [SerializeField] private float _teleportFadeDuration = 0.2f;

        [Header("Comfort Settings")]
        [Tooltip("Enable vignette effect during movement to reduce motion sickness")]
        [SerializeField] private bool _enableComfortVignette = true;
        
        [Tooltip("Intensity of vignette effect (0-1)")]
        [SerializeField][Range(0f, 1f)] private float _vignetteIntensity = 0.3f;

        [Header("Components (Auto-assigned)")]
        [SerializeField] private TeleportationProvider _teleportationProvider;
        [SerializeField] private ContinuousMoveProvider _continuousMoveProvider;
        [SerializeField] private ContinuousTurnProvider _continuousTurnProvider;
        [SerializeField] private SnapTurnProvider _snapTurnProvider;

        [Header("Debug")]
        [SerializeField] private bool _debugMode = true;

        // Locomotion mode enum
        public enum LocomotionMode
        {
            Teleportation,
            ContinuousMovement,
            Hybrid  // Both teleportation and continuous movement
        }

        // Properties
        public LocomotionMode CurrentMode
        {
            get => _currentMode;
            set
            {
                _currentMode = value;
                UpdateLocomotionMode();
            }
        }

        public float MoveSpeed
        {
            get => _moveSpeed;
            set
            {
                _moveSpeed = Mathf.Max(0.1f, value);
                if (_continuousMoveProvider != null)
                {
                    _continuousMoveProvider.moveSpeed = _moveSpeed;
                }
            }
        }

        public float SnapTurnAmount
        {
            get => _snapTurnAmount;
            set
            {
                _snapTurnAmount = Mathf.Clamp(value, 15f, 180f);
                if (_snapTurnProvider != null)
                {
                    _snapTurnProvider.turnAmount = _snapTurnAmount;
                }
            }
        }

        private void Awake()
        {
            AutoAssignComponents();
            ValidateSetup();
        }

        private void Start()
        {
            InitializeLocomotion();
            UpdateLocomotionMode();
        }

        /// <summary>
        /// Automatically assigns locomotion components if not manually assigned.
        /// </summary>
        private void AutoAssignComponents()
        {
            // Try to find components in same GameObject first
            if (_teleportationProvider == null)
                _teleportationProvider = GetComponent<TeleportationProvider>();
            
            if (_continuousMoveProvider == null)
                _continuousMoveProvider = GetComponent<ContinuousMoveProvider>();
            
            if (_continuousTurnProvider == null)
                _continuousTurnProvider = GetComponent<ContinuousTurnProvider>();
            
            if (_snapTurnProvider == null)
                _snapTurnProvider = GetComponent<SnapTurnProvider>();

            // Try to find in parent/children if not found
            if (_teleportationProvider == null)
                _teleportationProvider = GetComponentInChildren<TeleportationProvider>();
            
            if (_continuousMoveProvider == null)
                _continuousMoveProvider = GetComponentInChildren<ContinuousMoveProvider>();
            
            if (_continuousTurnProvider == null)
                _continuousTurnProvider = GetComponentInChildren<ContinuousTurnProvider>();
            
            if (_snapTurnProvider == null)
                _snapTurnProvider = GetComponentInChildren<SnapTurnProvider>();

            if (_debugMode)
            {
                Debug.Log($"[VRLocomotionManager] 🎮 Components auto-assigned:\n" +
                         $"  • Teleportation: {(_teleportationProvider != null ? "✓" : "✗")}\n" +
                         $"  • Continuous Move: {(_continuousMoveProvider != null ? "✓" : "✗")}\n" +
                         $"  • Continuous Turn: {(_continuousTurnProvider != null ? "✓" : "✗")}\n" +
                         $"  • Snap Turn: {(_snapTurnProvider != null ? "✓" : "✗")}");
            }
        }

        /// <summary>
        /// Validates that required components are present.
        /// </summary>
        private void ValidateSetup()
        {
            bool hasErrors = false;

            if (_teleportationProvider == null)
            {
                Debug.LogError("[VRLocomotionManager] ❌ TeleportationProvider component not found! " +
                              "Add it to the Locomotion System GameObject.");
                hasErrors = true;
            }

            if (_continuousMoveProvider == null && _currentMode == LocomotionMode.ContinuousMovement)
            {
                Debug.LogWarning("[VRLocomotionManager] ⚠️ ContinuousMoveProvider not found but " +
                                "ContinuousMovement mode is selected.");
            }

            if (_snapTurnProvider == null && _continuousTurnProvider == null)
            {
                Debug.LogWarning("[VRLocomotionManager] ⚠️ No turn provider found. " +
                                "Add SnapTurnProvider or ContinuousTurnProvider.");
            }

            if (!hasErrors && _debugMode)
            {
                Debug.Log("[VRLocomotionManager] ✅ Setup validation passed!");
            }
        }

        /// <summary>
        /// Initializes locomotion system with configured settings.
        /// </summary>
        private void InitializeLocomotion()
        {
            // Configure continuous movement
            if (_continuousMoveProvider != null)
            {
                _continuousMoveProvider.moveSpeed = _moveSpeed;
                _continuousMoveProvider.enableStrafe = true;  // Allow strafing
                _continuousMoveProvider.useGravity = true;    // Use gravity for realistic movement
            }

            // Configure continuous turning
            if (_continuousTurnProvider != null)
            {
                _continuousTurnProvider.turnSpeed = _continuousTurnSpeed;
            }

            // Configure snap turning
            if (_snapTurnProvider != null)
            {
                _snapTurnProvider.turnAmount = _snapTurnAmount;
            }

            if (_debugMode)
            {
                Debug.Log($"[VRLocomotionManager] 🚀 Locomotion initialized:\n" +
                         $"  • Mode: {_currentMode}\n" +
                         $"  • Move Speed: {_moveSpeed}m/s\n" +
                         $"  • Snap Turn: {_snapTurnAmount}°\n" +
                         $"  • Continuous Turn: {_continuousTurnSpeed}°/s");
            }
        }

        /// <summary>
        /// Updates active locomotion providers based on current mode.
        /// </summary>
        private void UpdateLocomotionMode()
        {
            switch (_currentMode)
            {
                case LocomotionMode.Teleportation:
                    EnableTeleportation(true);
                    EnableContinuousMovement(false);
                    break;

                case LocomotionMode.ContinuousMovement:
                    EnableTeleportation(false);
                    EnableContinuousMovement(true);
                    break;

                case LocomotionMode.Hybrid:
                    EnableTeleportation(true);
                    EnableContinuousMovement(true);
                    break;
            }

            if (_debugMode)
            {
                Debug.Log($"[VRLocomotionManager] 🔄 Locomotion mode changed to: {_currentMode}");
            }
        }

        /// <summary>
        /// Enables or disables teleportation provider.
        /// </summary>
        private void EnableTeleportation(bool enabled)
        {
            if (_teleportationProvider != null)
            {
                _teleportationProvider.enabled = enabled;
            }
        }

        /// <summary>
        /// Enables or disables continuous movement provider.
        /// </summary>
        private void EnableContinuousMovement(bool enabled)
        {
            if (_continuousMoveProvider != null)
            {
                _continuousMoveProvider.enabled = enabled;
            }
        }

        /// <summary>
        /// Switches locomotion mode at runtime.
        /// </summary>
        public void SwitchMode(LocomotionMode newMode)
        {
            CurrentMode = newMode;
        }

        /// <summary>
        /// Toggles between teleportation and continuous movement modes.
        /// </summary>
        public void ToggleMode()
        {
            switch (_currentMode)
            {
                case LocomotionMode.Teleportation:
                    CurrentMode = LocomotionMode.ContinuousMovement;
                    break;
                case LocomotionMode.ContinuousMovement:
                    CurrentMode = LocomotionMode.Teleportation;
                    break;
                case LocomotionMode.Hybrid:
                    // Stay in hybrid mode
                    break;
            }
        }

        /// <summary>
        /// Enables sprint mode by multiplying movement speed.
        /// </summary>
        public void EnableSprint(bool enabled)
        {
            if (_continuousMoveProvider != null)
            {
                float targetSpeed = enabled ? _moveSpeed * _sprintMultiplier : _moveSpeed;
                _continuousMoveProvider.moveSpeed = targetSpeed;

                if (_debugMode && enabled)
                {
                    Debug.Log($"[VRLocomotionManager] 🏃 Sprint enabled! Speed: {targetSpeed}m/s");
                }
            }
        }

        #region Public API for External Control

        /// <summary>
        /// Gets whether teleportation is currently enabled.
        /// </summary>
        public bool IsTeleportationEnabled()
        {
            return _teleportationProvider != null && _teleportationProvider.enabled;
        }

        /// <summary>
        /// Gets whether continuous movement is currently enabled.
        /// </summary>
        public bool IsContinuousMovementEnabled()
        {
            return _continuousMoveProvider != null && _continuousMoveProvider.enabled;
        }

        /// <summary>
        /// Temporarily disables all locomotion (useful during cutscenes, menus, etc.)
        /// </summary>
        public void DisableAllLocomotion()
        {
            EnableTeleportation(false);
            EnableContinuousMovement(false);

            if (_debugMode)
            {
                Debug.Log("[VRLocomotionManager] 🛑 All locomotion disabled");
            }
        }

        /// <summary>
        /// Re-enables locomotion based on current mode.
        /// </summary>
        public void EnableLocomotion()
        {
            UpdateLocomotionMode();

            if (_debugMode)
            {
                Debug.Log("[VRLocomotionManager] ▶️ Locomotion re-enabled");
            }
        }

        #endregion

        #region Validation Methods

        private void OnValidate()
        {
            // Clamp values to valid ranges
            _moveSpeed = Mathf.Max(0.1f, _moveSpeed);
            _sprintMultiplier = Mathf.Max(1.0f, _sprintMultiplier);
            _snapTurnAmount = Mathf.Clamp(_snapTurnAmount, 15f, 180f);
            _continuousTurnSpeed = Mathf.Clamp(_continuousTurnSpeed, 10f, 180f);
            _maxTeleportDistance = Mathf.Max(1f, _maxTeleportDistance);
            _teleportFadeDuration = Mathf.Max(0.05f, _teleportFadeDuration);
        }

        #endregion
    }
}
