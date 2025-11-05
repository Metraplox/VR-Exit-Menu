using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using System;
using System.Collections;

namespace VRCUIDA.UI
{
    /// <summary>
    /// VR-optimized UI panel with WorldSpace Canvas.
    /// Designed for elderly users with large buttons, high contrast, and multimodal interaction.
    /// Supports both controller ray-cast and hand tracking (pinch) interaction.
    /// </summary>
    [RequireComponent(typeof(Canvas))]
    [RequireComponent(typeof(CanvasScaler))]
    [RequireComponent(typeof(GraphicRaycaster))]
    public class VRUIPanel : MonoBehaviour
    {
        [Header("Panel Configuration")]
        [Tooltip("Panel title shown at top")]
        [SerializeField] private string _panelTitle = "Menu Principal";
        
        [Tooltip("Panel description for accessibility")]
        [SerializeField] private string _panelDescription = "Panel de control del sistema";
        
        [Tooltip("Panel category for organization")]
        [SerializeField] private PanelCategory _category = PanelCategory.Menu;

        [Header("Positioning")]
        [Tooltip("Follow user's head (billboard effect)")]
        [SerializeField] private bool _followUser = false;
        
        [Tooltip("Distance from user when following")]
        [SerializeField][Range(0.5f, 5f)] private float _followDistance = 2f;
        
        [Tooltip("Smooth follow factor")]
        [SerializeField][Range(0.1f, 1f)] private float _followSmoothness = 0.15f;
        
        [Tooltip("Always face user (billboard)")]
        [SerializeField] private bool _alwaysFaceUser = true;

        [Header("Visibility")]
        [Tooltip("Panel starts visible")]
        [SerializeField] private bool _startVisible = true;
        
        [Tooltip("Fade animation duration")]
        [SerializeField] private float _fadeDuration = 0.3f;
        
        [Tooltip("Scale animation on show/hide")]
        [SerializeField] private bool _useScaleAnimation = true;

        [Header("Accessibility - Elderly Optimized")]
        [Tooltip("Scale multiplier for entire panel (larger = easier to see)")]
        [SerializeField][Range(1.0f, 3.0f)] private float _panelScale = 1.5f;
        
        [Tooltip("Enable high contrast mode")]
        [SerializeField] private bool _highContrastMode = true;
        
        [Tooltip("Background color for high contrast")]
        [SerializeField] private Color _backgroundColor = new Color(0.1f, 0.1f, 0.1f, 0.95f);
        
        [Tooltip("Text color for high contrast")]
        [SerializeField] private Color _textColor = new Color(1f, 1f, 1f, 1f);
        
        [Tooltip("Minimum button size (meters)")]
        [SerializeField] private float _minButtonSize = 0.15f;

        [Header("Audio Feedback")]
        [Tooltip("Sound when panel opens")]
        [SerializeField] private AudioClip _openSound;
        
        [Tooltip("Sound when panel closes")]
        [SerializeField] private AudioClip _closeSound;
        
        [Tooltip("Sound when button pressed")]
        [SerializeField] private AudioClip _buttonPressSound;
        
        [Tooltip("Audio volume")]
        [SerializeField][Range(0f, 1f)] private float _audioVolume = 0.7f;

        [Header("Components")]
        [SerializeField] private Canvas _canvas;
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private AudioSource _audioSource;
        [SerializeField] private Transform _userHead; // Main Camera

        [Header("Debug")]
        [SerializeField] private bool _debugMode = false;

        // Internal state
        private bool _isVisible;
        private Vector3 _targetPosition;
        private Quaternion _targetRotation;
        private Coroutine _fadeCoroutine;
        private Vector3 _originalScale;

        /// <summary>
        /// Panel categories for organization
        /// </summary>
        public enum PanelCategory
        {
            Menu,           // Main menus
            Settings,       // Configuration panels
            Information,    // Info displays
            Tutorial,       // Tutorial/help panels
            Medical,        // Medical information
            Emergency,      // Emergency/alert panels
            Social          // Communication panels
        }

        // Events
        public event Action<VRUIPanel> OnPanelOpened;
        public event Action<VRUIPanel> OnPanelClosed;

        // Properties
        public string PanelTitle => _panelTitle;
        public string PanelDescription => _panelDescription;
        public PanelCategory Category => _category;
        public bool IsVisible => _isVisible;
        public Canvas Canvas => _canvas;

        private void Awake()
        {
            InitializeComponents();
            ConfigureCanvas();
            ApplyAccessibilitySettings();
        }

        private void Start()
        {
            if (_userHead == null)
            {
                _userHead = Camera.main?.transform;
            }

            _originalScale = transform.localScale;
            transform.localScale = _originalScale * _panelScale;

            if (_startVisible)
            {
                Show(instant: true);
            }
            else
            {
                Hide(instant: true);
            }

            if (_debugMode)
            {
                Debug.Log($"[VRUIPanel] ✅ Panel '{_panelTitle}' initialized (Category: {_category})");
            }
        }

        private void Update()
        {
            if (_followUser && _isVisible && _userHead != null)
            {
                UpdateFollowPosition();
            }

            if (_alwaysFaceUser && _isVisible && _userHead != null)
            {
                UpdateFacingDirection();
            }
        }

        /// <summary>
        /// Initializes required components
        /// </summary>
        private void InitializeComponents()
        {
            // Canvas
            if (_canvas == null)
            {
                _canvas = GetComponent<Canvas>();
            }

            // CanvasGroup for fading
            if (_canvasGroup == null)
            {
                _canvasGroup = GetComponent<CanvasGroup>();
                if (_canvasGroup == null)
                {
                    _canvasGroup = gameObject.AddComponent<CanvasGroup>();
                }
            }

            // AudioSource
            if (_audioSource == null)
            {
                _audioSource = GetComponent<AudioSource>();
                if (_audioSource == null)
                {
                    _audioSource = gameObject.AddComponent<AudioSource>();
                    _audioSource.playOnAwake = false;
                    _audioSource.spatialBlend = 1.0f; // 3D sound
                    _audioSource.rolloffMode = AudioRolloffMode.Logarithmic;
                    _audioSource.maxDistance = 10f;
                }
            }
        }

        /// <summary>
        /// Configures Canvas for VR WorldSpace
        /// </summary>
        private void ConfigureCanvas()
        {
            _canvas.renderMode = RenderMode.WorldSpace;
            
            // Large enough to be easily readable in VR
            RectTransform rectTransform = _canvas.GetComponent<RectTransform>();
            rectTransform.sizeDelta = new Vector2(1000, 800); // Will be scaled by _panelScale
            
            // CanvasScaler for consistency
            CanvasScaler scaler = GetComponent<CanvasScaler>();
            if (scaler != null)
            {
                scaler.dynamicPixelsPerUnit = 100;
            }
        }

        /// <summary>
        /// Applies accessibility settings for elderly users
        /// </summary>
        private void ApplyAccessibilitySettings()
        {
            if (_highContrastMode)
            {
                // Apply to background if exists
                Image backgroundImage = GetComponent<Image>();
                if (backgroundImage != null)
                {
                    backgroundImage.color = _backgroundColor;
                }

                // Apply to all Text components
                var textComponents = GetComponentsInChildren<Text>(true);
                foreach (var text in textComponents)
                {
                    text.color = _textColor;
                    
                    // Increase font size for elderly
                    text.fontSize = Mathf.Max(text.fontSize, 36);
                    
                    // Bold for better visibility
                    text.fontStyle = FontStyle.Bold;
                }
            }
        }

        /// <summary>
        /// Updates panel position to follow user
        /// </summary>
        private void UpdateFollowPosition()
        {
            Vector3 direction = _userHead.forward;
            direction.y = 0; // Keep at same height
            direction.Normalize();

            _targetPosition = _userHead.position + direction * _followDistance;
            
            transform.position = Vector3.Lerp(
                transform.position,
                _targetPosition,
                _followSmoothness
            );
        }

        /// <summary>
        /// Updates panel rotation to face user
        /// </summary>
        private void UpdateFacingDirection()
        {
            Vector3 directionToUser = _userHead.position - transform.position;
            directionToUser.y = 0; // Keep upright
            
            if (directionToUser.sqrMagnitude > 0.001f)
            {
                _targetRotation = Quaternion.LookRotation(-directionToUser);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    _targetRotation,
                    _followSmoothness * 2f
                );
            }
        }

        #region Public API - Show/Hide

        /// <summary>
        /// Shows the panel with animation
        /// </summary>
        public void Show(bool instant = false)
        {
            if (_isVisible && !instant) return;

            _isVisible = true;
            gameObject.SetActive(true);

            if (instant)
            {
                _canvasGroup.alpha = 1f;
                transform.localScale = _originalScale * _panelScale;
            }
            else
            {
                if (_fadeCoroutine != null)
                {
                    StopCoroutine(_fadeCoroutine);
                }
                _fadeCoroutine = StartCoroutine(ShowAnimation());
            }

            PlaySound(_openSound);
            OnPanelOpened?.Invoke(this);

            if (_debugMode)
            {
                Debug.Log($"[VRUIPanel] 👁️ Panel '{_panelTitle}' shown");
            }
        }

        /// <summary>
        /// Hides the panel with animation
        /// </summary>
        public void Hide(bool instant = false)
        {
            if (!_isVisible && !instant) return;

            _isVisible = false;

            if (instant)
            {
                _canvasGroup.alpha = 0f;
                if (_useScaleAnimation)
                {
                    transform.localScale = Vector3.zero;
                }
                gameObject.SetActive(false);
            }
            else
            {
                if (_fadeCoroutine != null)
                {
                    StopCoroutine(_fadeCoroutine);
                }
                _fadeCoroutine = StartCoroutine(HideAnimation());
            }

            PlaySound(_closeSound);
            OnPanelClosed?.Invoke(this);

            if (_debugMode)
            {
                Debug.Log($"[VRUIPanel] 🚫 Panel '{_panelTitle}' hidden");
            }
        }

        /// <summary>
        /// Toggles panel visibility
        /// </summary>
        public void Toggle()
        {
            if (_isVisible)
            {
                Hide();
            }
            else
            {
                Show();
            }
        }

        #endregion

        #region Animations

        /// <summary>
        /// Show animation coroutine
        /// </summary>
        private IEnumerator ShowAnimation()
        {
            float elapsed = 0f;
            float startAlpha = _canvasGroup.alpha;
            Vector3 startScale = transform.localScale;
            Vector3 targetScale = _originalScale * _panelScale;

            while (elapsed < _fadeDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / _fadeDuration;
                
                // Ease out cubic
                t = 1f - Mathf.Pow(1f - t, 3f);

                _canvasGroup.alpha = Mathf.Lerp(startAlpha, 1f, t);
                
                if (_useScaleAnimation)
                {
                    transform.localScale = Vector3.Lerp(startScale, targetScale, t);
                }

                yield return null;
            }

            _canvasGroup.alpha = 1f;
            transform.localScale = targetScale;
            _fadeCoroutine = null;
        }

        /// <summary>
        /// Hide animation coroutine
        /// </summary>
        private IEnumerator HideAnimation()
        {
            float elapsed = 0f;
            float startAlpha = _canvasGroup.alpha;
            Vector3 startScale = transform.localScale;

            while (elapsed < _fadeDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / _fadeDuration;
                
                // Ease in cubic
                t = Mathf.Pow(t, 3f);

                _canvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, t);
                
                if (_useScaleAnimation)
                {
                    transform.localScale = Vector3.Lerp(startScale, Vector3.zero, t);
                }

                yield return null;
            }

            _canvasGroup.alpha = 0f;
            if (_useScaleAnimation)
            {
                transform.localScale = Vector3.zero;
            }
            
            gameObject.SetActive(false);
            _fadeCoroutine = null;
        }

        #endregion

        #region Audio

        /// <summary>
        /// Plays audio clip
        /// </summary>
        private void PlaySound(AudioClip clip)
        {
            if (clip != null && _audioSource != null)
            {
                _audioSource.volume = _audioVolume;
                _audioSource.PlayOneShot(clip);
            }
        }

        /// <summary>
        /// Plays button press sound (called by buttons)
        /// </summary>
        public void PlayButtonSound()
        {
            PlaySound(_buttonPressSound);
        }

        #endregion

        #region Configuration

        /// <summary>
        /// Sets follow behavior at runtime
        /// </summary>
        public void SetFollowUser(bool follow)
        {
            _followUser = follow;
            
            if (_debugMode)
            {
                Debug.Log($"[VRUIPanel] Follow user: {follow}");
            }
        }

        /// <summary>
        /// Sets follow distance
        /// </summary>
        public void SetFollowDistance(float distance)
        {
            _followDistance = Mathf.Clamp(distance, 0.5f, 5f);
        }

        /// <summary>
        /// Sets billboard behavior
        /// </summary>
        public void SetAlwaysFaceUser(bool faceUser)
        {
            _alwaysFaceUser = faceUser;
        }

        /// <summary>
        /// Updates panel title
        /// </summary>
        public void SetTitle(string newTitle)
        {
            _panelTitle = newTitle;
            // TODO: Update title Text component if exists
        }

        /// <summary>
        /// Enables/disables high contrast mode
        /// </summary>
        public void SetHighContrastMode(bool enabled)
        {
            _highContrastMode = enabled;
            ApplyAccessibilitySettings();
        }

        #endregion

        #region Debug

        private void OnDrawGizmosSelected()
        {
            if (!_debugMode) return;

            // Draw follow distance sphere
            if (_followUser && _userHead != null)
            {
                Gizmos.color = Color.cyan;
                Gizmos.DrawWireSphere(_userHead.position, _followDistance);
            }

            // Draw facing direction
            if (_alwaysFaceUser)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawRay(transform.position, transform.forward * 0.5f);
            }

            // Draw panel bounds
            if (_canvas != null)
            {
                Gizmos.color = Color.yellow;
                RectTransform rect = _canvas.GetComponent<RectTransform>();
                Vector3 size = new Vector3(
                    rect.sizeDelta.x * transform.lossyScale.x * 0.001f,
                    rect.sizeDelta.y * transform.lossyScale.y * 0.001f,
                    0.01f
                );
                Gizmos.DrawWireCube(transform.position, size);
            }
        }

        #endregion
    }
}
