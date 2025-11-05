using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Inputs;
using System.Collections;

namespace VRCUIDA.UI
{
    /// <summary>
    /// Wrist Menu specific button with XR Interaction Toolkit integration.
    /// Uses XRSimpleInteractable for VR controller/hand interaction.
    /// 
    /// ⚠️ ONLY FOR WRIST MENU: This component is designed specifically for WristMenu prefab
    /// For generic floating panels, use VRButton instead (Canvas-based)
    /// 
    /// Features:
    /// - XRSimpleInteractable integration
    /// - Hover/click animations (scale-based)
    /// - Action system (Resume, Settings, Quit)
    /// - Direct integration with WristMenuController
    /// 
    /// Debe estar adjunto a cada botón del menú.
    /// </summary>
    public class WristMenuButton : MonoBehaviour
    {
        [Header("=== BUTTON CONFIGURATION ===")]
        [Tooltip("Acción que ejecuta este botón")]
        [SerializeField] private ButtonAction action = ButtonAction.Resume;
        
        [Header("=== REFERENCES ===")]
        [Tooltip("Referencia al WristMenuController (se busca automáticamente si está vacío)")]
        [SerializeField] private WristMenuController menuController;
        
        [Header("=== VISUAL FEEDBACK ===")]
        [Tooltip("Transform del modelo del botón (para animaciones de escala)")]
        [SerializeField] private Transform buttonTransform;
        
        [Tooltip("Escala cuando el usuario apunta al botón (hover)")]
        [SerializeField] private float hoverScale = 1.15f;
        
        [Tooltip("Escala cuando el usuario hace click")]
        [SerializeField] private float clickScale = 0.9f;
        
        [Tooltip("Velocidad de la animación de escala")]
        [SerializeField] private float scaleAnimationSpeed = 10f;
        
        [Header("=== AUDIO FEEDBACK ===")]
        [Tooltip("AudioSource para sonidos del botón")]
        [SerializeField] private AudioSource audioSource;
        
        [Tooltip("Sonido al hacer hover")]
        [SerializeField] private AudioClip hoverSound;
        
        [Tooltip("Sonido al hacer click")]
        [SerializeField] private AudioClip clickSound;
        
        [Header("=== HAPTIC FEEDBACK ===")]
        [Tooltip("Feedback háptico habilitado (requiere configuración XR Toolkit 3.0)")]
        [SerializeField] private bool hapticsEnabled = true;
        
        [Tooltip("Intensidad de vibración al hover (0-1)")]
        [SerializeField] private float hoverHapticIntensity = 0.1f;
        
        [Tooltip("Duración de vibración al hover (segundos)")]
        [SerializeField] private float hoverHapticDuration = 0.05f;
        
        [Tooltip("Intensidad de vibración al click (0-1)")]
        [SerializeField] private float clickHapticIntensity = 0.4f;
        
        [Tooltip("Duración de vibración al click (segundos)")]
        [SerializeField] private float clickHapticDuration = 0.1f;

        [Header("=== DEBUG ===")]
        [Tooltip("Mostrar mensajes de debug")]
        [SerializeField] private bool debugMode = false;

        /// <summary>
        /// Tipo de acción que ejecuta el botón.
        /// </summary>
        public enum ButtonAction
        {
            Resume,    // Cerrar menú y continuar
            Settings,  // Abrir configuración (futuro)
            Quit       // Salir de la aplicación
        }

        // Variables privadas
        private XRSimpleInteractable interactable;
        private Vector3 originalScale;
        private Vector3 targetScale;
        private bool isHovering = false;

        #region Unity Lifecycle

        void Awake()
        {
            // Obtener componentes necesarios
            interactable = GetComponent<XRSimpleInteractable>();
            
            if (interactable == null)
            {
                Debug.LogError($"[WristMenuButton] ❌ XRSimpleInteractable no encontrado en {gameObject.name}!");
                return;
            }

            // Setup del AudioSource
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
                audioSource.spatialBlend = 0f; // Audio 2D
                audioSource.playOnAwake = false;
                audioSource.volume = 0.5f;
            }

            // Guardar escala original
            if (buttonTransform == null)
                buttonTransform = transform;
            
            originalScale = buttonTransform.localScale;
            targetScale = originalScale;

            // Suscribirse a eventos de XR Interaction
            interactable.hoverEntered.AddListener(OnHoverEnter);
            interactable.hoverExited.AddListener(OnHoverExit);
            interactable.selectEntered.AddListener(OnClick);

            if (debugMode)
                Debug.Log($"[WristMenuButton] ✅ {gameObject.name} inicializado con acción: {action}");
        }

        void Start()
        {
            // Buscar referencias automáticamente
            FindReferences();
        }

        void Update()
        {
            // Animar escala suavemente
            if (buttonTransform.localScale != targetScale)
            {
                buttonTransform.localScale = Vector3.Lerp(
                    buttonTransform.localScale,
                    targetScale,
                    Time.deltaTime * scaleAnimationSpeed
                );
            }
        }

        void OnDestroy()
        {
            // Desuscribirse de eventos para evitar memory leaks
            if (interactable != null)
            {
                interactable.hoverEntered.RemoveListener(OnHoverEnter);
                interactable.hoverExited.RemoveListener(OnHoverExit);
                interactable.selectEntered.RemoveListener(OnClick);
            }
        }

        #endregion

        #region Initialization

        /// <summary>
        /// Busca referencias automáticamente si no están asignadas.
        /// </summary>
        void FindReferences()
        {
            // Buscar WristMenuController en el padre
            if (menuController == null)
            {
                menuController = GetComponentInParent<WristMenuController>();
                
                if (menuController != null && debugMode)
                    Debug.Log($"[WristMenuButton] 🔍 WristMenuController encontrado automáticamente.");
                else if (menuController == null)
                    Debug.LogWarning($"[WristMenuButton] ⚠️ WristMenuController no encontrado en {gameObject.name}!");
            }

            if (debugMode)
                Debug.Log($"[WristMenuButton] ✅ Inicializado: {action} button en {gameObject.name}");
        }

        #endregion

        #region Interaction Events

        /// <summary>
        /// Llamado cuando el usuario apunta al botón con el rayo.
        /// </summary>
        void OnHoverEnter(HoverEnterEventArgs args)
        {
            isHovering = true;
            
            // Cambiar escala a hover
            targetScale = originalScale * hoverScale;
            
            // Feedback de audio
            PlaySound(hoverSound);
            
            // Feedback háptico
            SendHapticFeedback(hoverHapticIntensity, hoverHapticDuration, args.interactorObject);
            
            if (debugMode)
                Debug.Log($"[WristMenuButton] 👆 Hover en {action}");
        }

        /// <summary>
        /// Llamado cuando el usuario deja de apuntar al botón.
        /// </summary>
        void OnHoverExit(HoverExitEventArgs args)
        {
            isHovering = false;
            
            // Volver a escala normal
            targetScale = originalScale;
            
            if (debugMode)
                Debug.Log($"[WristMenuButton] 👋 Hover exit en {action}");
        }

        /// <summary>
        /// Llamado cuando el usuario hace click en el botón.
        /// </summary>
        void OnClick(SelectEnterEventArgs args)
        {
            // Animación de click
            StartCoroutine(ClickAnimation());
            
            // Feedback de audio
            PlaySound(clickSound);
            
            // Feedback háptico más fuerte
            SendHapticFeedback(clickHapticIntensity, clickHapticDuration, args.interactorObject);
            
            // Ejecutar la acción del botón
            ExecuteAction();
            
            if (debugMode)
                Debug.Log($"[WristMenuButton] 🖱️ Click en {action}");
        }

        #endregion

        #region Action Execution

        /// <summary>
        /// Ejecuta la acción asignada al botón.
        /// </summary>
        void ExecuteAction()
        {
            switch (action)
            {
                case ButtonAction.Resume:
                    // Cerrar el menú y continuar
                    if (Managers.AppManagerVR.Instance != null)
                    {
                        Managers.AppManagerVR.Instance.CloseWristMenu();
                    }
                    break;

                case ButtonAction.Settings:
                    // Abrir panel de configuración (implementar en el futuro)
                    Debug.Log("[WristMenuButton] ⚙️ Configuración - Por implementar");
                    break;

                case ButtonAction.Quit:
                    // Mostrar confirmación de salida
                    if (Managers.AppManagerVR.Instance != null)
                    {
                        Managers.AppManagerVR.Instance.ShowQuitConfirmation();
                    }
                    break;

                default:
                    Debug.LogWarning($"[WristMenuButton] ⚠️ Acción desconocida: {action}");
                    break;
            }
        }

        #endregion

        #region Animations

        /// <summary>
        /// Animación de click: shrink y bounce back.
        /// </summary>
        IEnumerator ClickAnimation()
        {
            float duration = 0.1f;
            float elapsed = 0f;

            Vector3 startScale = buttonTransform.localScale;
            Vector3 shrinkScale = originalScale * clickScale;

            // Shrink
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                buttonTransform.localScale = Vector3.Lerp(startScale, shrinkScale, t);
                yield return null;
            }

            elapsed = 0f;

            // Bounce back
            Vector3 endScale = isHovering ? originalScale * hoverScale : originalScale;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                buttonTransform.localScale = Vector3.Lerp(shrinkScale, endScale, t);
                yield return null;
            }

            targetScale = endScale;
        }

        #endregion

        #region Feedback

        /// <summary>
        /// Reproduce un sonido.
        /// </summary>
        void PlaySound(AudioClip clip)
        {
            if (clip == null) return;
            
            // Use VRAudioManager for centralized audio
            VRCUIDA.Audio.VRAudioManager.Instance?.PlayUISound(clip);
        }

        /// <summary>
        /// Envía feedback háptico al controlador que interactúa.
        /// </summary>
        void SendHapticFeedback(float intensity, float duration, IXRInteractor interactor)
        {
            if (!hapticsEnabled) return;
            
            // TODO: Implementar con nuevo sistema de haptics de XR Toolkit 3.0
            // El feedback háptico requiere HapticImpulsePlayer component
            // Ver: https://docs.unity3d.com/Packages/com.unity.xr.interaction.toolkit@3.0/
            
            if (debugMode)
                Debug.Log($"[WristMenuButton] 📳 Haptic feedback solicitado: {intensity} por {duration}s");
        }

        #endregion
    }
}
