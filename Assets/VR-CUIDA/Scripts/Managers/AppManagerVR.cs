using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using VRCUIDA.UI;

namespace VRCUIDA.Managers
{
    /// <summary>
    /// Manager principal persistente del sistema VR.
    /// Maneja el menú de muñeca y la lógica de salida.
    /// Se mantiene entre escenas usando DontDestroyOnLoad.
    /// 
    /// IMPORTANTE: Colocar este GameObject en la primera escena que se carga.
    /// Solo debe existir UNA instancia en todo el proyecto.
    /// </summary>
    public class AppManagerVR : MonoBehaviour
    {
        #region Singleton
        private static AppManagerVR instance;
        
        /// <summary>
        /// Acceso global al manager.
        /// </summary>
        public static AppManagerVR Instance
        {
            get
            {
                if (instance == null)
                {
                    Debug.LogError("[AppManagerVR] No está inicializado! Asegúrate de tener el prefab en la escena.");
                }
                return instance;
            }
        }
        #endregion

        [Header("=== INPUT CONFIGURATION ===")]
        [Tooltip("Referencia al Input Action del botón Menu del controlador")]
        [SerializeField] private InputActionReference menuButtonAction;
        
        [Tooltip("Segundos que el usuario debe mantener presionado el botón para abrir el menú")]
        [SerializeField] private float holdTimeToShowMenu = 1.0f;

        [Header("=== UI PREFABS ===")]
        [Tooltip("Prefab del menú de muñeca")]
        [SerializeField] private GameObject wristMenuPrefab;
        
        [Tooltip("Prefab del dialog de confirmación de salida")]
        [SerializeField] private GameObject confirmQuitDialogPrefab;

        [Header("=== REFERENCES (Autodetect si están vacías) ===")]
        [Tooltip("Transform del controlador izquierdo (se busca automáticamente si está vacío)")]
        [SerializeField] private Transform leftHandTransform;
        
        [Tooltip("Transform de la cámara principal (se busca automáticamente si está vacío)")]
        [SerializeField] private Transform cameraTransform;

        [Header("=== DEBUG ===")]
        [Tooltip("Mostrar mensajes de debug en consola")]
        [SerializeField] private bool debugMode = true;

        // Referencias privadas
        private GameObject wristMenuInstance;
        private GameObject confirmDialogInstance;
        private UI.WristMenuController wristMenuController;
        
        // Control de input
        private float menuButtonHoldTimer = 0f;
        private bool isMenuOpen = false;

        #region Unity Lifecycle

        void Awake()
        {
            // Patrón Singleton con DontDestroyOnLoad
            if (instance == null)
            {
                instance = this;
                DontDestroyOnLoad(gameObject);
                
                if (debugMode)
                    Debug.Log("[AppManagerVR] ✅ Inicializado y persistente entre escenas.");
                
                Initialize();
            }
            else
            {
                // Ya existe una instancia, destruir este duplicado
                if (debugMode)
                    Debug.LogWarning("[AppManagerVR] ⚠️ Ya existe una instancia. Destruyendo duplicado.");
                
                Destroy(gameObject);
                return;
            }
        }

        void Start()
        {
            // Buscar referencias automáticamente si no están asignadas
            FindReferences();
            
            // Habilitar el Input Action
            EnableInputAction();
        }

        void Update()
        {
            // Escuchar input del botón Menu
            HandleMenuButtonInput();
        }

        void OnDestroy()
        {
            // Limpiar la referencia del singleton
            if (instance == this)
            {
                instance = null;
                
                // Deshabilitar el Input Action
                DisableInputAction();
            }
        }

        #endregion

        #region Initialization

        /// <summary>
        /// Inicialización del sistema.
        /// Instancia el menú de muñeca y lo prepara.
        /// </summary>
        void Initialize()
        {
            // Validar que tenemos los prefabs necesarios
            if (wristMenuPrefab == null)
            {
                Debug.LogError("[AppManagerVR] ❌ Wrist Menu Prefab no asignado! Asigna el prefab en el Inspector.");
                return;
            }

            if (confirmQuitDialogPrefab == null)
            {
                Debug.LogError("[AppManagerVR] ❌ Confirm Quit Dialog Prefab no asignado! Asigna el prefab en el Inspector.");
                return;
            }

            // Instanciar el menú de muñeca como hijo de este GameObject
            wristMenuInstance = Instantiate(wristMenuPrefab, transform);
            wristMenuController = wristMenuInstance.GetComponent<UI.WristMenuController>();
            
            if (wristMenuController != null)
            {
                wristMenuController.Initialize(this);
                wristMenuInstance.SetActive(false); // Ocultar hasta que el usuario lo invoque
                
                if (debugMode)
                    Debug.Log("[AppManagerVR] 📱 Wrist Menu instanciado correctamente.");
            }
            else
            {
                Debug.LogError("[AppManagerVR] ❌ WristMenuController no encontrado en el prefab!");
            }
        }

        /// <summary>
        /// Busca automáticamente las referencias necesarias si no están asignadas.
        /// </summary>
        void FindReferences()
        {
            // Buscar cámara principal
            if (cameraTransform == null)
            {
                Camera mainCam = Camera.main;
                if (mainCam != null)
                {
                    cameraTransform = mainCam.transform;
                    
                    if (debugMode)
                        Debug.Log("[AppManagerVR] 📷 Main Camera encontrada automáticamente.");
                }
                else
                {
                    Debug.LogWarning("[AppManagerVR] ⚠️ Main Camera no encontrada! El menú no se posicionará correctamente.");
                }
            }

            // Buscar controlador izquierdo
            if (leftHandTransform == null)
            {
                // Buscar en jerarquía típica de XR Interaction Toolkit
                GameObject leftHand = GameObject.Find("LeftHand Controller");
                
                if (leftHand == null)
                    leftHand = GameObject.Find("Left Controller");
                
                if (leftHand == null)
                    leftHand = GameObject.Find("LeftHandController");
                
                if (leftHand != null)
                {
                    leftHandTransform = leftHand.transform;
                    
                    if (debugMode)
                        Debug.Log("[AppManagerVR] 🎮 Left Hand Controller encontrado automáticamente.");
                }
                else
                {
                    Debug.LogWarning("[AppManagerVR] ⚠️ Left Hand Controller no encontrado! El menú no se posicionará en la muñeca.");
                }
            }
        }

        /// <summary>
        /// Habilita el Input Action del botón Menu.
        /// </summary>
        void EnableInputAction()
        {
            if (menuButtonAction != null && menuButtonAction.action != null)
            {
                menuButtonAction.action.Enable();
                
                if (debugMode)
                    Debug.Log("[AppManagerVR] 🎮 Input Action habilitado.");
            }
            else
            {
                Debug.LogWarning("[AppManagerVR] ⚠️ Menu Button Action no asignado!");
            }
        }

        /// <summary>
        /// Deshabilita el Input Action del botón Menu.
        /// </summary>
        void DisableInputAction()
        {
            if (menuButtonAction != null && menuButtonAction.action != null)
            {
                menuButtonAction.action.Disable();
            }
        }

        #endregion

        #region Input Handling

        /// <summary>
        /// Maneja el input del botón Menu.
        /// Si se mantiene presionado el tiempo suficiente, abre el menú de muñeca.
        /// </summary>
        void HandleMenuButtonInput()
        {
            if (menuButtonAction == null || menuButtonAction.action == null)
                return;

            // Leer el valor del botón (0 = no presionado, 1 = presionado)
            float buttonValue = menuButtonAction.action.ReadValue<float>();

            // Usuario está manteniendo presionado el botón
            if (buttonValue > 0.5f)
            {
                menuButtonHoldTimer += Time.deltaTime;

                // Si alcanza el tiempo threshold y el menú no está abierto
                if (menuButtonHoldTimer >= holdTimeToShowMenu && !isMenuOpen)
                {
                    OpenWristMenu();
                    menuButtonHoldTimer = 0f; // Reset para evitar múltiples triggers
                }
            }
            else
            {
                // Usuario soltó el botón - reset del timer
                menuButtonHoldTimer = 0f;
            }
        }

        #endregion

        #region Wrist Menu Control

        /// <summary>
        /// Abre el menú de muñeca.
        /// </summary>
        public void OpenWristMenu()
        {
            if (wristMenuInstance == null || wristMenuController == null)
            {
                Debug.LogError("[AppManagerVR] ❌ No se puede abrir el menú: referencias nulas.");
                return;
            }

            isMenuOpen = true;
            wristMenuInstance.SetActive(true);
            wristMenuController.Show(leftHandTransform, cameraTransform);
            
            if (debugMode)
                Debug.Log("[AppManagerVR] 📱 Wrist Menu abierto.");
        }

        /// <summary>
        /// Cierra el menú de muñeca.
        /// </summary>
        public void CloseWristMenu()
        {
            if (wristMenuController != null)
            {
                wristMenuController.Hide();
            }

            isMenuOpen = false;
            
            if (debugMode)
                Debug.Log("[AppManagerVR] 📱 Wrist Menu cerrado.");
        }

        #endregion

        #region Quit Confirmation

        /// <summary>
        /// Muestra el dialog de confirmación para salir de la aplicación.
        /// </summary>
        public void ShowQuitConfirmation()
        {
            if (confirmQuitDialogPrefab == null)
            {
                Debug.LogError("[AppManagerVR] ❌ ConfirmQuitDialog prefab no asignado!");
                return;
            }

            if (confirmDialogInstance != null)
            {
                Debug.LogWarning("[AppManagerVR] ⚠️ Dialog de confirmación ya está abierto.");
                return;
            }

            // Cerrar el menú de muñeca primero
            CloseWristMenu();

            // Instanciar el dialog de confirmación
            confirmDialogInstance = Instantiate(confirmQuitDialogPrefab, transform);

            // Posicionar frente a la cámara del usuario
            if (cameraTransform != null)
            {
                // Posición: 1.2m frente a la cámara, a la altura de los ojos
                Vector3 position = cameraTransform.position + cameraTransform.forward * 1.2f;
                confirmDialogInstance.transform.position = position;
                
                // Rotar para que mire al usuario
                confirmDialogInstance.transform.LookAt(cameraTransform);
                confirmDialogInstance.transform.forward *= -1; // Invertir para que mire hacia el usuario
            }

            if (debugMode)
                Debug.Log("[AppManagerVR] ⚠️ Dialog de confirmación de salida mostrado.");
        }

        /// <summary>
        /// Llamado cuando el usuario confirma que quiere salir.
        /// Cierra la aplicación.
        /// </summary>
        public void ConfirmQuit()
        {
            Debug.Log("[AppManagerVR] 🚪 Usuario confirmó salir. Cerrando aplicación...");
            
            #if UNITY_EDITOR
                // En el editor, detener el play mode
                UnityEditor.EditorApplication.isPlaying = false;
            #else
                // En build, cerrar la aplicación
                Application.Quit();
            #endif
        }

        /// <summary>
        /// Llamado cuando el usuario cancela la salida.
        /// Cierra el dialog de confirmación.
        /// </summary>
        public void CancelQuit()
        {
            if (confirmDialogInstance != null)
            {
                Destroy(confirmDialogInstance);
                confirmDialogInstance = null;
            }

            if (debugMode)
                Debug.Log("[AppManagerVR] ↩️ Usuario canceló la salida.");
        }

        #endregion

        #region Public Utilities

        /// <summary>
        /// Verifica si el menú de muñeca está actualmente abierto.
        /// </summary>
        public bool IsMenuOpen()
        {
            return isMenuOpen;
        }

        /// <summary>
        /// Verifica si el dialog de confirmación está actualmente abierto.
        /// </summary>
        public bool IsConfirmDialogOpen()
        {
            return confirmDialogInstance != null;
        }

        #endregion
    }
}
