using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Inputs;

namespace VRCUIDA.UI
{
    /// <summary>
    /// Controla el menú de muñeca VR.
    /// Maneja posicionamiento, animaciones, visibilidad y feedback.
    /// 
    /// Este script debe estar en el prefab del menú de muñeca.
    /// </summary>
    public class WristMenuController : MonoBehaviour
    {
        [Header("=== MENU COMPONENTS ===")]
        [Tooltip("GameObject raíz del panel del menú")]
        [SerializeField] private GameObject menuPanel;
        
        [Header("=== POSITIONING ===")]
        [Tooltip("Offset vertical desde la muñeca (en metros)")]
        [SerializeField] private float wristOffsetY = 0.08f; // 8cm arriba
        
        [Tooltip("Offset hacia adelante desde la muñeca (en metros)")]
        [SerializeField] private float wristOffsetZ = 0.05f; // 5cm hacia el usuario
        
        [Header("=== ANIMATION ===")]
        [Tooltip("Duración de la animación de aparición (segundos)")]
        [SerializeField] private float showDuration = 0.25f;
        
        [Tooltip("Duración de la animación de desaparición (segundos)")]
        [SerializeField] private float hideDuration = 0.2f;
        
        [Header("=== AUDIO FEEDBACK ===")]
        [Tooltip("AudioSource para reproducir sonidos")]
        [SerializeField] private AudioSource audioSource;
        
        [Tooltip("Sonido al abrir el menú")]
        [SerializeField] private AudioClip showSound;
        
        [Tooltip("Sonido al cerrar el menú")]
        [SerializeField] private AudioClip hideSound;

        [Header("=== HAPTIC FEEDBACK ===")]
        [Tooltip("Referencia al controlador izquierdo para feedback háptico (opcional)")]
        [SerializeField] private Transform leftHandTransform;
        
        [Tooltip("Intensidad de vibración al abrir (0-1)")]
        [SerializeField] private float openHapticIntensity = 0.3f;
        
        [Tooltip("Duración de vibración al abrir (segundos)")]
        [SerializeField] private float openHapticDuration = 0.1f;

        [Header("=== DEBUG ===")]
        [Tooltip("Mostrar mensajes de debug")]
        [SerializeField] private bool debugMode = true;

        // Referencias privadas
        private Transform cameraTransform;
        private Managers.AppManagerVR appManager;
        
        // Control de animaciones
        private bool isAnimating = false;
        private Coroutine currentAnimation;

        #region Initialization

        /// <summary>
        /// Inicializa el menú con las referencias necesarias.
        /// Llamado por AppManagerVR al instanciar el menú.
        /// </summary>
        public void Initialize(Managers.AppManagerVR manager)
        {
            appManager = manager;
            
            // Ocultar el panel al inicio
            if (menuPanel != null)
            {
                menuPanel.SetActive(false);
            }
            else
            {
                Debug.LogError("[WristMenuController] ❌ Menu Panel no asignado!");
            }

            // Setup del AudioSource si no existe
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
                audioSource.spatialBlend = 0f; // Audio 2D (no espacial)
                audioSource.playOnAwake = false;
                audioSource.volume = 0.5f;
                
                if (debugMode)
                    Debug.Log("[WristMenuController] 🔊 AudioSource creado automáticamente.");
            }

            // Buscar controlador izquierdo si no está asignado
            if (leftHandTransform == null)
            {
                GameObject leftHand = GameObject.Find("LeftHand Controller");
                if (leftHand != null)
                {
                    leftHandTransform = leftHand.transform;
                    
                    if (leftHandTransform != null && debugMode)
                        Debug.Log("[WristMenuController] 🎮 Left Controller encontrado automáticamente.");
                }
            }

            if (debugMode)
                Debug.Log("[WristMenuController] ✅ Inicializado correctamente.");
        }

        #endregion

        #region Unity Lifecycle

        void Update()
        {
            // Si el menú está visible, actualizar su posición cada frame
            if (menuPanel != null && menuPanel.activeInHierarchy && !isAnimating)
            {
                UpdateMenuPosition();
            }
        }

        #endregion

        #region Show/Hide

        /// <summary>
        /// Muestra el menú de muñeca con animación.
        /// </summary>
        /// <param name="leftHand">Transform del controlador izquierdo</param>
        /// <param name="camera">Transform de la cámara</param>
        public void Show(Transform leftHand, Transform camera)
        {
            if (menuPanel == null)
            {
                Debug.LogError("[WristMenuController] ❌ Menu Panel es null!");
                return;
            }

            if (menuPanel.activeInHierarchy)
            {
                if (debugMode)
                    Debug.Log("[WristMenuController] ⚠️ El menú ya está visible.");
                return;
            }

            // Guardar referencias
            leftHandTransform = leftHand;
            cameraTransform = camera;

            // Detener animación previa si existe
            if (currentAnimation != null)
            {
                StopCoroutine(currentAnimation);
            }

            // Reproducir sonido de apertura
            if (audioSource != null && showSound != null)
            {
                audioSource.PlayOneShot(showSound);
            }

            // Iniciar animación de aparición
            currentAnimation = StartCoroutine(AnimateShow());

            if (debugMode)
                Debug.Log("[WristMenuController] 🖐️ Mostrando menú en muñeca izquierda");
        }

        /// <summary>
        /// Oculta el menú de muñeca con animación.
        /// </summary>
        public void Hide()
        {
            if (menuPanel == null || !menuPanel.activeInHierarchy)
                return;

            // Detener animación previa si existe
            if (currentAnimation != null)
            {
                StopCoroutine(currentAnimation);
            }

            // Reproducir sonido de cierre
            if (audioSource != null && hideSound != null)
            {
                audioSource.PlayOneShot(hideSound);
            }

            // Iniciar animación de desaparición
            currentAnimation = StartCoroutine(AnimateHide());

            if (debugMode)
                Debug.Log("[WristMenuController] � Ocultando menú");
        }

        #endregion

        #region Positioning

        /// <summary>
        /// Actualiza la posición y rotación del menú relativo a la muñeca.
        /// </summary>
        void UpdateMenuPosition()
        {
            if (leftHandTransform == null || cameraTransform == null || menuPanel == null)
                return;

            // Posición base: muñeca del usuario
            Vector3 basePosition = leftHandTransform.position;
            
            // Direcciones de la muñeca
            Vector3 wristUp = leftHandTransform.up;
            Vector3 wristForward = leftHandTransform.forward;

            // Calcular posición final con offsets
            Vector3 finalPosition = basePosition 
                                  + (wristUp * wristOffsetY)      // Subir 8cm
                                  + (wristForward * wristOffsetZ); // Adelantar 5cm

            menuPanel.transform.position = finalPosition;

            // Rotación: hacer que el menú mire hacia la cámara
            Vector3 directionToCamera = cameraTransform.position - menuPanel.transform.position;
            directionToCamera.y = 0f; // Mantener horizontal (opcional: quitar esta línea para que siga la inclinación de la cabeza)
            directionToCamera.Normalize();

            if (directionToCamera != Vector3.zero)
            {
                menuPanel.transform.rotation = Quaternion.LookRotation(-directionToCamera);
            }
        }

        #endregion

        #region Animations

        /// <summary>
        /// Animación de aparición del menú (scale from 0 to 1).
        /// </summary>
        IEnumerator AnimateShow()
        {
            isAnimating = true;
            float elapsed = 0f;

            // Empezar desde escala 0
            menuPanel.transform.localScale = Vector3.zero;

            while (elapsed < showDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / showDuration);

                // Ease out cubic para suavidad
                float easeT = 1f - Mathf.Pow(1f - t, 3f);

                menuPanel.transform.localScale = Vector3.one * easeT;

                yield return null;
            }

            // Asegurar escala final
            menuPanel.transform.localScale = Vector3.one;
            
            isAnimating = false;
            currentAnimation = null;

            if (debugMode)
                Debug.Log("[WristMenuController] ✅ Animación de apertura completada.");
        }

        /// <summary>
        /// Animación de desaparición del menú (scale from 1 to 0).
        /// </summary>
        IEnumerator AnimateHide()
        {
            isAnimating = true;
            float elapsed = 0f;

            while (elapsed < hideDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / hideDuration);

                // Linear fade out (rápido y simple)
                menuPanel.transform.localScale = Vector3.one * (1f - t);

                yield return null;
            }

            // Desactivar el panel
            menuPanel.SetActive(false);
            menuPanel.transform.localScale = Vector3.one; // Reset para próxima apertura
            
            isAnimating = false;
            currentAnimation = null;

            if (debugMode)
                Debug.Log("[WristMenuController] ✅ Animación de cierre completada.");
        }

        #endregion

        #region Feedback

        /// <summary>
        /// Reproduce un sonido de feedback.
        /// </summary>
        void PlaySound(AudioClip clip)
        {
            if (audioSource != null && clip != null)
            {
                audioSource.PlayOneShot(clip);
                
                if (debugMode)
                    Debug.Log("[WristMenuController] 🔊 Sonido reproducido.");
            }
        }

        /// <summary>
        /// Envía feedback háptico al controlador izquierdo.
        /// </summary>
        void SendHapticFeedback(float intensity, float duration)
        {
            // TODO: Implementar con nuevo sistema de haptics de XR Toolkit 3.0
            // Usar XRController con HapticImpulsePlayer component
            
            if (debugMode)
                Debug.Log($"[WristMenuController] 📳 Feedback háptico solicitado: {intensity} por {duration}s");
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Verifica si el menú está actualmente visible.
        /// </summary>
        public bool IsVisible()
        {
            return menuPanel != null && menuPanel.activeInHierarchy;
        }

        /// <summary>
        /// Verifica si hay una animación en curso.
        /// </summary>
        public bool IsAnimating()
        {
            return isAnimating;
        }

        #endregion
    }
}
