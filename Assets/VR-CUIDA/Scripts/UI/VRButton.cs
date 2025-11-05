using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using System.Collections;

namespace VRCUIDA.UI
{
    /// <summary>
    /// Generic VR button for floating panels and content UI.
    /// Uses Unity UI (Canvas-based) with Image and Text components.
    /// 
    /// ⚠️ FOR WRIST MENU BUTTONS: Use WristMenuButton instead (XR Interactable-based)
    /// 
    /// Features:
    /// - Large size optimized for elderly users
    /// - High contrast colors
    /// - Audio/haptic/visual feedback
    /// - Works with controller ray-cast and hand tracking
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class VRButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        [Header("Button Configuration")]
        [Tooltip("Button label text")]
        [SerializeField] private string _buttonLabel = "Button";
        
        [Tooltip("Button description for accessibility")]
        [SerializeField] private string _buttonDescription = "Presiona para activar";
        
        [Tooltip("Icon sprite (optional)")]
        [SerializeField] private Sprite _icon;

        [Header("Size - Elderly Optimized")]
        [Tooltip("Minimum button size in Unity units")]
        [SerializeField][Range(0.1f, 0.5f)] private float _minSize = 0.15f;
        
        [Tooltip("Apply minimum size automatically")]
        [SerializeField] private bool _enforceMinSize = true;

        [Header("Visual Feedback")]
        [Tooltip("Normal state color")]
        [SerializeField] private Color _normalColor = new Color(0.2f, 0.2f, 0.2f, 1f);
        
        [Tooltip("Hover/highlighted color")]
        [SerializeField] private Color _hoverColor = new Color(0.4f, 0.6f, 1f, 1f);
        
        [Tooltip("Pressed color")]
        [SerializeField] private Color _pressedColor = new Color(0.1f, 0.8f, 0.3f, 1f);
        
        [Tooltip("Disabled color")]
        [SerializeField] private Color _disabledColor = new Color(0.3f, 0.3f, 0.3f, 0.5f);
        
        [Tooltip("Scale multiplier on press")]
        [SerializeField][Range(0.8f, 1.0f)] private float _pressScaleMultiplier = 0.95f;
        
        [Tooltip("Animation duration")]
        [SerializeField] private float _animationDuration = 0.15f;

        [Header("Text Settings")]
        [Tooltip("Text component reference")]
        [SerializeField] private Text _textComponent;
        
        [Tooltip("Text color")]
        [SerializeField] private Color _textColor = Color.white;
        
        [Tooltip("Minimum font size")]
        [SerializeField] private int _minFontSize = 36;
        
        [Tooltip("Bold text for better readability")]
        [SerializeField] private bool _useBoldText = true;

        [Header("Audio Feedback")]
        [Tooltip("Sound on hover")]
        [SerializeField] private AudioClip _hoverSound;
        
        [Tooltip("Sound on click")]
        [SerializeField] private AudioClip _clickSound;
        
        [Tooltip("Audio volume")]
        [SerializeField][Range(0f, 1f)] private float _audioVolume = 0.7f;

        [Header("Haptic Feedback")]
        [Tooltip("Enable haptic feedback")]
        [SerializeField] private bool _enableHaptics = true;
        
        [Tooltip("Haptic intensity on press")]
        [SerializeField][Range(0f, 1f)] private float _pressHapticIntensity = 0.6f;
        
        [Tooltip("Haptic duration")]
        [SerializeField] private float _pressHapticDuration = 0.1f;

        [Header("Events")]
        [Tooltip("Unity Event triggered on button press")]
        [SerializeField] private UnityEvent _onPressed = new UnityEvent();

        [Header("Components")]
        [SerializeField] private Button _button;
        [SerializeField] private Image _backgroundImage;
        [SerializeField] private Image _iconImage;
        [SerializeField] private AudioSource _audioSource;

        [Header("Debug")]
        [SerializeField] private bool _debugMode = false;

        // Internal state
        private Vector3 _originalScale;
        private bool _isHovered;
        private bool _isPressed;
        private Coroutine _animationCoroutine;
        private VRUIPanel _parentPanel;

        // Properties
        public string ButtonLabel => _buttonLabel;
        public string ButtonDescription => _buttonDescription;
        public bool IsInteractable => _button != null && _button.interactable;
        public UnityEvent OnPressed => _onPressed;

        private void Awake()
        {
            InitializeComponents();
            ApplyAccessibilitySettings();
        }

        private void Start()
        {
            _originalScale = transform.localScale;
            _parentPanel = GetComponentInParent<VRUIPanel>();

            if (_enforceMinSize)
            {
                EnforceMinimumSize();
            }

            UpdateVisualState();

            if (_debugMode)
            {
                Debug.Log($"[VRButton] ✅ Button '{_buttonLabel}' initialized");
            }
        }

        /// <summary>
        /// Initializes required components
        /// </summary>
        private void InitializeComponents()
        {
            // Button component
            if (_button == null)
            {
                _button = GetComponent<Button>();
            }

            // Subscribe to button onClick
            _button.onClick.AddListener(OnButtonClicked);

            // Background Image
            if (_backgroundImage == null)
            {
                _backgroundImage = GetComponent<Image>();
            }

            // Text component
            if (_textComponent == null)
            {
                _textComponent = GetComponentInChildren<Text>();
            }

            // Icon Image
            if (_iconImage == null)
            {
                // Look for child named "Icon"
                Transform iconTransform = transform.Find("Icon");
                if (iconTransform != null)
                {
                    _iconImage = iconTransform.GetComponent<Image>();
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
                }
            }
        }

        /// <summary>
        /// Applies accessibility settings for elderly users
        /// </summary>
        private void ApplyAccessibilitySettings()
        {
            // Text settings
            if (_textComponent != null)
            {
                _textComponent.text = _buttonLabel;
                _textComponent.color = _textColor;
                _textComponent.fontSize = Mathf.Max(_textComponent.fontSize, _minFontSize);
                
                if (_useBoldText)
                {
                    _textComponent.fontStyle = FontStyle.Bold;
                }
                
                // Center alignment for buttons
                _textComponent.alignment = TextAnchor.MiddleCenter;
            }

            // Icon
            if (_iconImage != null && _icon != null)
            {
                _iconImage.sprite = _icon;
            }
        }

        /// <summary>
        /// Enforces minimum button size for elderly users
        /// </summary>
        private void EnforceMinimumSize()
        {
            RectTransform rectTransform = GetComponent<RectTransform>();
            if (rectTransform != null)
            {
                Vector2 size = rectTransform.sizeDelta;
                
                // Convert _minSize (world units) to Canvas units
                // Assuming Canvas is 1000x800 with scale 0.001
                float minCanvasSize = _minSize * 1000f;
                
                if (size.x < minCanvasSize)
                {
                    size.x = minCanvasSize;
                }
                if (size.y < minCanvasSize)
                {
                    size.y = minCanvasSize;
                }
                
                rectTransform.sizeDelta = size;

                if (_debugMode)
                {
                    Debug.Log($"[VRButton] 📏 Enforced size: {size}");
                }
            }
        }

        #region Event Handlers

        /// <summary>
        /// Called when pointer enters button
        /// </summary>
        public void OnPointerEnter(PointerEventData eventData)
        {
            if (!_button.interactable) return;

            _isHovered = true;
            UpdateVisualState();
            PlaySound(_hoverSound);

            if (_debugMode)
            {
                Debug.Log($"[VRButton] 👆 Hover entered: {_buttonLabel}");
            }
        }

        /// <summary>
        /// Called when pointer exits button
        /// </summary>
        public void OnPointerExit(PointerEventData eventData)
        {
            _isHovered = false;
            _isPressed = false;
            UpdateVisualState();

            if (_debugMode)
            {
                Debug.Log($"[VRButton] 👆 Hover exited: {_buttonLabel}");
            }
        }

        /// <summary>
        /// Called when button is clicked
        /// </summary>
        public void OnPointerClick(PointerEventData eventData)
        {
            if (!_button.interactable) return;

            if (_debugMode)
            {
                Debug.Log($"[VRButton] 🖱️ Pointer click: {_buttonLabel}");
            }
        }

        /// <summary>
        /// Called by Unity Button component
        /// </summary>
        private void OnButtonClicked()
        {
            if (!_button.interactable) return;

            // Visual feedback
            if (_animationCoroutine != null)
            {
                StopCoroutine(_animationCoroutine);
            }
            _animationCoroutine = StartCoroutine(PressAnimation());

            // Audio feedback
            PlaySound(_clickSound);
            
            // Play parent panel button sound if available
            if (_parentPanel != null)
            {
                _parentPanel.PlayButtonSound();
            }

            // Haptic feedback
            if (_enableHaptics)
            {
                // TODO: Get interactor that pressed button
                // TriggerHapticFeedback(interactor, _pressHapticIntensity, _pressHapticDuration);
            }

            // Invoke custom event
            _onPressed?.Invoke();

            if (_debugMode)
            {
                Debug.Log($"[VRButton] ✅ Button pressed: {_buttonLabel}");
            }
        }

        #endregion

        #region Visual State

        /// <summary>
        /// Updates button visual state based on interaction
        /// </summary>
        private void UpdateVisualState()
        {
            if (_backgroundImage == null) return;

            Color targetColor;

            if (!_button.interactable)
            {
                targetColor = _disabledColor;
            }
            else if (_isPressed)
            {
                targetColor = _pressedColor;
            }
            else if (_isHovered)
            {
                targetColor = _hoverColor;
            }
            else
            {
                targetColor = _normalColor;
            }

            _backgroundImage.color = targetColor;
        }

        /// <summary>
        /// Press animation coroutine
        /// </summary>
        private IEnumerator PressAnimation()
        {
            _isPressed = true;
            UpdateVisualState();

            float elapsed = 0f;
            Vector3 pressedScale = _originalScale * _pressScaleMultiplier;

            // Scale down
            while (elapsed < _animationDuration * 0.5f)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / (_animationDuration * 0.5f);
                transform.localScale = Vector3.Lerp(_originalScale, pressedScale, t);
                yield return null;
            }

            transform.localScale = pressedScale;

            // Scale back up
            elapsed = 0f;
            while (elapsed < _animationDuration * 0.5f)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / (_animationDuration * 0.5f);
                transform.localScale = Vector3.Lerp(pressedScale, _originalScale, t);
                yield return null;
            }

            transform.localScale = _originalScale;
            _isPressed = false;
            UpdateVisualState();
            
            _animationCoroutine = null;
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

        #endregion

        #region Public API

        /// <summary>
        /// Sets button interactable state
        /// </summary>
        public void SetInteractable(bool interactable)
        {
            _button.interactable = interactable;
            UpdateVisualState();

            if (_debugMode)
            {
                Debug.Log($"[VRButton] {(interactable ? "✓" : "✗")} Button '{_buttonLabel}' interactable: {interactable}");
            }
        }

        /// <summary>
        /// Updates button label text
        /// </summary>
        public void SetLabel(string newLabel)
        {
            _buttonLabel = newLabel;
            if (_textComponent != null)
            {
                _textComponent.text = newLabel;
            }
        }

        /// <summary>
        /// Updates button icon
        /// </summary>
        public void SetIcon(Sprite newIcon)
        {
            _icon = newIcon;
            if (_iconImage != null)
            {
                _iconImage.sprite = newIcon;
                _iconImage.enabled = newIcon != null;
            }
        }

        /// <summary>
        /// Programmatically presses the button
        /// </summary>
        public void Press()
        {
            if (_button.interactable)
            {
                _button.onClick.Invoke();
            }
        }

        #endregion

        #region Debug

        private void OnValidate()
        {
            // Update text in editor
            if (_textComponent != null && !string.IsNullOrEmpty(_buttonLabel))
            {
                _textComponent.text = _buttonLabel;
            }
        }

        #endregion
    }
}
