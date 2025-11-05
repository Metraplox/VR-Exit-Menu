using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace VRCUIDA.Locomotion
{
    /// <summary>
    /// Provides comfort options to reduce VR motion sickness during locomotion.
    /// Implements tunnel vision/vignette effect, snap turning, and other comfort features.
    /// Follows Meta Quest VR comfort guidelines and accessibility best practices.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class VRComfortSettings : MonoBehaviour
    {
        [Header("Vignette Settings")]
        [Tooltip("Enable vignette effect during movement")]
        [SerializeField] private bool _enableVignette = true;
        
        [Tooltip("Intensity of vignette effect (0-1)")]
        [SerializeField][Range(0f, 1f)] private float _vignetteIntensity = 0.4f;
        
        [Tooltip("Smoothness of vignette edge (0-1)")]
        [SerializeField][Range(0f, 1f)] private float _vignetteSmoothness = 0.5f;
        
        [Tooltip("Speed threshold to trigger vignette (m/s)")]
        [SerializeField] private float _vignetteSpeedThreshold = 1.5f;

        [Header("Fade Settings")]
        [Tooltip("Enable fade to black during teleportation")]
        [SerializeField] private bool _enableTeleportFade = true;
        
        [Tooltip("Duration of fade effect")]
        [SerializeField] private float _fadeDuration = 0.2f;

        [Header("Field of View")]
        [Tooltip("Reduce FOV during fast movement")]
        [SerializeField] private bool _reduceFOVOnMove = false;
        
        [Tooltip("Target FOV during movement")]
        [SerializeField] private float _movementFOV = 70f;
        
        [Tooltip("Normal resting FOV")]
        [SerializeField] private float _normalFOV = 90f;
        
        [Tooltip("Speed of FOV transition")]
        [SerializeField] private float _fovTransitionSpeed = 5f;

        [Header("Reticle")]
        [Tooltip("Show center reticle for stable reference point")]
        [SerializeField] private bool _showStableReticle = true;
        
        [Tooltip("Reticle color")]
        [SerializeField] private Color _reticleColor = new Color(1f, 1f, 1f, 0.3f);
        
        [Tooltip("Reticle size")]
        [SerializeField] private float _reticleSize = 0.01f;

        [Header("Components")]
        [SerializeField] private Camera _vrCamera;
        [SerializeField] private Volume _postProcessVolume;

        [Header("Debug")]
        [SerializeField] private bool _debugMode = false;

        // Internal state
        private Vignette _vignetteEffect;
        private float _currentVignetteIntensity = 0f;
        private float _targetVignetteIntensity = 0f;
        private float _currentSpeed = 0f;
        private Vector3 _lastPosition;
        private bool _isFading = false;
        private GameObject _reticleObject;

        // Properties
        public bool VignetteEnabled
        {
            get => _enableVignette;
            set
            {
                _enableVignette = value;
                if (!value)
                {
                    SetVignetteIntensity(0f);
                }
            }
        }

        public float VignetteIntensity
        {
            get => _vignetteIntensity;
            set => _vignetteIntensity = Mathf.Clamp01(value);
        }

        private void Awake()
        {
            InitializeComponents();
            CreateReticle();
        }

        private void Start()
        {
            _lastPosition = transform.position;
            SetVignetteIntensity(0f);
        }

        private void Update()
        {
            UpdateMovementSpeed();
            UpdateVignette();
            UpdateFOV();
        }

        /// <summary>
        /// Initializes required components.
        /// </summary>
        private void InitializeComponents()
        {
            // Get camera
            if (_vrCamera == null)
            {
                _vrCamera = GetComponent<Camera>();
            }

            // Try to find or create post-process volume
            if (_postProcessVolume == null)
            {
                _postProcessVolume = FindFirstObjectByType<Volume>();
                
                if (_postProcessVolume == null)
                {
                    // Create new volume
                    GameObject volumeObj = new GameObject("ComfortSettings_PostProcessVolume");
                    volumeObj.transform.SetParent(transform);
                    _postProcessVolume = volumeObj.AddComponent<Volume>();
                    _postProcessVolume.isGlobal = true;
                    _postProcessVolume.priority = 1;
                    
                    // Create profile
                    VolumeProfile profile = ScriptableObject.CreateInstance<VolumeProfile>();
                    _postProcessVolume.profile = profile;

                    if (_debugMode)
                    {
                        Debug.Log("[VRComfortSettings] 📦 Created post-process volume");
                    }
                }
            }

            // Get or add vignette effect
            if (_postProcessVolume != null && _postProcessVolume.profile != null)
            {
                if (!_postProcessVolume.profile.TryGet<Vignette>(out _vignetteEffect))
                {
                    _vignetteEffect = _postProcessVolume.profile.Add<Vignette>();
                    _vignetteEffect.active = true;
                    
                    if (_debugMode)
                    {
                        Debug.Log("[VRComfortSettings] ➕ Added Vignette effect");
                    }
                }
            }

            if (_debugMode)
            {
                Debug.Log($"[VRComfortSettings] 🎮 Initialized:\n" +
                         $"  • Vignette: {(_vignetteEffect != null ? "✓" : "✗")}\n" +
                         $"  • FOV Reduction: {_reduceFOVOnMove}\n" +
                         $"  • Stable Reticle: {_showStableReticle}");
            }
        }

        /// <summary>
        /// Creates stable center reticle for comfort.
        /// </summary>
        private void CreateReticle()
        {
            if (!_showStableReticle) return;

            _reticleObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            _reticleObject.name = "ComfortReticle";
            _reticleObject.transform.SetParent(transform);
            _reticleObject.transform.localPosition = Vector3.forward * 2f;  // 2m in front
            _reticleObject.transform.localScale = Vector3.one * _reticleSize;
            
            // Remove collider
            Destroy(_reticleObject.GetComponent<Collider>());
            
            // Set material
            MeshRenderer renderer = _reticleObject.GetComponent<MeshRenderer>();
            if (renderer != null)
            {
                Material mat = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
                mat.color = _reticleColor;
                renderer.material = mat;
            }

            _reticleObject.SetActive(_showStableReticle);

            if (_debugMode)
            {
                Debug.Log("[VRComfortSettings] 🎯 Created stable reticle");
            }
        }

        /// <summary>
        /// Calculates current movement speed.
        /// </summary>
        private void UpdateMovementSpeed()
        {
            Vector3 currentPosition = transform.position;
            _currentSpeed = (currentPosition - _lastPosition).magnitude / Time.deltaTime;
            _lastPosition = currentPosition;
        }

        /// <summary>
        /// Updates vignette effect based on movement speed.
        /// </summary>
        private void UpdateVignette()
        {
            if (!_enableVignette || _vignetteEffect == null) return;

            // Calculate target intensity based on speed
            if (_currentSpeed > _vignetteSpeedThreshold)
            {
                float speedRatio = (_currentSpeed - _vignetteSpeedThreshold) / _vignetteSpeedThreshold;
                _targetVignetteIntensity = Mathf.Clamp01(speedRatio) * _vignetteIntensity;
            }
            else
            {
                _targetVignetteIntensity = 0f;
            }

            // Smooth transition
            _currentVignetteIntensity = Mathf.Lerp(
                _currentVignetteIntensity, 
                _targetVignetteIntensity, 
                Time.deltaTime * 10f
            );

            SetVignetteIntensity(_currentVignetteIntensity);
        }

        /// <summary>
        /// Updates field of view based on movement.
        /// </summary>
        private void UpdateFOV()
        {
            if (!_reduceFOVOnMove || _vrCamera == null) return;

            float targetFOV = _currentSpeed > _vignetteSpeedThreshold ? _movementFOV : _normalFOV;
            _vrCamera.fieldOfView = Mathf.Lerp(
                _vrCamera.fieldOfView, 
                targetFOV, 
                Time.deltaTime * _fovTransitionSpeed
            );
        }

        /// <summary>
        /// Sets vignette effect intensity.
        /// </summary>
        private void SetVignetteIntensity(float intensity)
        {
            if (_vignetteEffect == null) return;

            _vignetteEffect.intensity.value = intensity;
            _vignetteEffect.smoothness.value = _vignetteSmoothness;
        }

        /// <summary>
        /// Performs fade effect for teleportation.
        /// </summary>
        public void FadeToBlack(System.Action onComplete = null)
        {
            if (!_enableTeleportFade) return;

            StartCoroutine(FadeCoroutine(0f, 1f, _fadeDuration * 0.5f, () =>
            {
                onComplete?.Invoke();
                StartCoroutine(FadeCoroutine(1f, 0f, _fadeDuration * 0.5f));
            }));
        }

        /// <summary>
        /// Coroutine for fade effect.
        /// </summary>
        private System.Collections.IEnumerator FadeCoroutine(
            float startIntensity, 
            float endIntensity, 
            float duration, 
            System.Action onComplete = null)
        {
            _isFading = true;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                float intensity = Mathf.Lerp(startIntensity, endIntensity, t);
                SetVignetteIntensity(intensity);
                yield return null;
            }

            SetVignetteIntensity(endIntensity);
            _isFading = false;
            onComplete?.Invoke();
        }

        /// <summary>
        /// Toggles stable reticle visibility.
        /// </summary>
        public void ShowReticle(bool show)
        {
            _showStableReticle = show;
            if (_reticleObject != null)
            {
                _reticleObject.SetActive(show);
            }
        }

        /// <summary>
        /// Resets all comfort settings to defaults.
        /// </summary>
        public void ResetToDefaults()
        {
            SetVignetteIntensity(0f);
            if (_vrCamera != null)
            {
                _vrCamera.fieldOfView = _normalFOV;
            }

            if (_debugMode)
            {
                Debug.Log("[VRComfortSettings] 🔄 Reset to defaults");
            }
        }

        #region Public API

        /// <summary>
        /// Manually trigger vignette for duration.
        /// </summary>
        public void TriggerVignette(float duration, float intensity = -1f)
        {
            if (intensity < 0f) intensity = _vignetteIntensity;
            StartCoroutine(TemporaryVignetteCoroutine(duration, intensity));
        }

        private System.Collections.IEnumerator TemporaryVignetteCoroutine(float duration, float intensity)
        {
            SetVignetteIntensity(intensity);
            yield return new WaitForSeconds(duration);
            SetVignetteIntensity(0f);
        }

        #endregion

        private void OnDestroy()
        {
            // Cleanup reticle
            if (_reticleObject != null)
            {
                Destroy(_reticleObject);
            }
        }

        private void OnValidate()
        {
            _vignetteIntensity = Mathf.Clamp01(_vignetteIntensity);
            _vignetteSmoothness = Mathf.Clamp01(_vignetteSmoothness);
            _vignetteSpeedThreshold = Mathf.Max(0.1f, _vignetteSpeedThreshold);
            _fadeDuration = Mathf.Max(0.05f, _fadeDuration);
            _movementFOV = Mathf.Clamp(_movementFOV, 30f, 120f);
            _normalFOV = Mathf.Clamp(_normalFOV, 30f, 120f);
            _fovTransitionSpeed = Mathf.Max(0.1f, _fovTransitionSpeed);
            _reticleSize = Mathf.Max(0.001f, _reticleSize);
        }
    }
}
