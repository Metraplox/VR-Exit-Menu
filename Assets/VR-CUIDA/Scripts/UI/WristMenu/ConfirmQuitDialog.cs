using UnityEngine;

namespace VRCUIDA.UI
{
    /// <summary>
    /// Controla el dialog de confirmación para salir de la aplicación.
    /// Muestra un panel con botones "SÍ" y "NO".
    /// 
    /// Este script debe estar en el prefab del dialog de confirmación.
    /// </summary>
    public class ConfirmQuitDialog : MonoBehaviour
    {
        [Header("=== DEBUG ===")]
        [Tooltip("Mostrar mensajes de debug")]
        [SerializeField] private bool debugMode = true;

        void Start()
        {
            if (debugMode)
                Debug.Log("[ConfirmQuitDialog] ⚠️ Dialog de confirmación instanciado.");
        }

        /// <summary>
        /// Llamado cuando el usuario presiona el botón "SÍ".
        /// Confirma la salida y cierra la aplicación.
        /// </summary>
        public void OnConfirmQuit()
        {
            if (debugMode)
                Debug.Log("[ConfirmQuitDialog] ✅ Usuario confirmó salir.");

            // Llamar al AppManager para cerrar la aplicación
            if (Managers.AppManagerVR.Instance != null)
            {
                Managers.AppManagerVR.Instance.ConfirmQuit();
            }
            else
            {
                Debug.LogError("[ConfirmQuitDialog] ❌ AppManagerVR no encontrado!");
            }
        }

        /// <summary>
        /// Llamado cuando el usuario presiona el botón "NO".
        /// Cancela la salida y cierra el dialog.
        /// </summary>
        public void OnCancelQuit()
        {
            if (debugMode)
                Debug.Log("[ConfirmQuitDialog] ❌ Usuario canceló la salida.");

            // Llamar al AppManager para cerrar este dialog
            if (Managers.AppManagerVR.Instance != null)
            {
                Managers.AppManagerVR.Instance.CancelQuit();
            }
            else
            {
                Debug.LogError("[ConfirmQuitDialog] ❌ AppManagerVR no encontrado!");
            }
        }
    }
}
