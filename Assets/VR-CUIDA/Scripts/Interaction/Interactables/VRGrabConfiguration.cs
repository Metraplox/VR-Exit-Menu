using UnityEngine;

namespace VRCUIDA.Interaction.Interactables
{
    /// <summary>
    /// ScriptableObject configuration for grab interactions.
    /// Provides preset profiles optimized for different user abilities.
    /// Designed specifically for elderly users with varying dexterity levels.
    /// </summary>
    [CreateAssetMenu(fileName = "GrabConfig", menuName = "VR-CUIDA/Grab Configuration", order = 1)]
    public class VRGrabConfiguration : ScriptableObject
    {
        [Header("Profile Information")]
        [Tooltip("Name of the configuration profile")]
        public string profileName = "Default";
        
        [Tooltip("Description of when to use this profile")]
        [TextArea(2, 4)]
        public string description = "Configuración estándar de interacción";
        
        [Tooltip("Difficulty level this profile is designed for")]
        public DifficultyLevel difficultyLevel = DifficultyLevel.Normal;

        [Header("Grab Settings")]
        [Tooltip("Radius multiplier for grab detection (higher = easier)")]
        [Range(1.0f, 3.0f)]
        public float interactionRadiusMultiplier = 1.5f;
        
        [Tooltip("How smooth the object follows the hand")]
        [Range(0.5f, 1.0f)]
        public float followSmoothness = 0.8f;
        
        [Tooltip("Enable snapping to attach points")]
        public bool snapToAttachPoint = true;
        
        [Tooltip("Allow grabbing with both hands simultaneously")]
        public bool allowTwoHandedGrab = true;

        [Header("Visual Feedback")]
        [Tooltip("Scale multiplier when highlighting")]
        [Range(1.0f, 1.3f)]
        public float highlightScaleMultiplier = 1.1f;
        
        [Tooltip("Highlight color for visibility")]
        public Color highlightColor = new Color(1f, 0.9f, 0.3f, 1f);
        
        [Tooltip("Show outline around object")]
        public bool showOutline = true;
        
        [Tooltip("Outline width in pixels")]
        [Range(2f, 10f)]
        public float outlineWidth = 4f;

        [Header("Audio Feedback")]
        [Tooltip("Volume for interaction sounds")]
        [Range(0f, 1f)]
        public float soundVolume = 0.6f;
        
        [Tooltip("Enable audio cues")]
        public bool enableAudioFeedback = true;

        [Header("Haptic Feedback")]
        [Tooltip("Enable controller vibration")]
        public bool enableHaptics = true;
        
        [Tooltip("Grab haptic intensity")]
        [Range(0f, 1f)]
        public float grabHapticIntensity = 0.6f;
        
        [Tooltip("Grab haptic duration")]
        [Range(0.05f, 0.3f)]
        public float grabHapticDuration = 0.12f;
        
        [Tooltip("Hover haptic intensity (subtle)")]
        [Range(0f, 0.5f)]
        public float hoverHapticIntensity = 0.2f;

        [Header("Physics")]
        [Tooltip("Throw force multiplier")]
        [Range(0.5f, 2.0f)]
        public float throwMultiplier = 1.0f;
        
        [Tooltip("Enable throwing objects")]
        public bool canBeThrown = true;
        
        [Tooltip("Physics drag when held")]
        [Range(0f, 2f)]
        public float heldDrag = 0.5f;

        /// <summary>
        /// Difficulty levels for user profiles
        /// </summary>
        public enum DifficultyLevel
        {
            Easy,       // Maximum assistance, large zones, strong feedback
            Normal,     // Balanced settings for most users
            Precise,    // Smaller zones, less assistance for skilled users
            Custom      // User-defined settings
        }

        /// <summary>
        /// Creates an Easy preset (elderly users with limited dexterity)
        /// </summary>
        public static VRGrabConfiguration CreateEasyPreset()
        {
            var config = CreateInstance<VRGrabConfiguration>();
            config.profileName = "Fácil - Adultos Mayores";
            config.description = "Configuración optimizada para usuarios con movilidad reducida. " +
                                "Zonas de agarre grandes, retroalimentación fuerte, movimientos suaves.";
            config.difficultyLevel = DifficultyLevel.Easy;
            
            // Generous interaction zones
            config.interactionRadiusMultiplier = 2.2f;
            config.followSmoothness = 0.9f;
            config.snapToAttachPoint = true;
            config.allowTwoHandedGrab = true;
            
            // Strong visual feedback
            config.highlightScaleMultiplier = 1.25f;
            config.highlightColor = new Color(1f, 1f, 0f, 1f); // Bright yellow
            config.showOutline = true;
            config.outlineWidth = 8f;
            
            // Loud audio
            config.soundVolume = 0.8f;
            config.enableAudioFeedback = true;
            
            // Strong haptics
            config.enableHaptics = true;
            config.grabHapticIntensity = 0.8f;
            config.grabHapticDuration = 0.18f;
            config.hoverHapticIntensity = 0.35f;
            
            // Gentle physics
            config.throwMultiplier = 0.7f;
            config.canBeThrown = true;
            config.heldDrag = 1.0f;
            
            return config;
        }

        /// <summary>
        /// Creates a Normal preset (standard elderly users)
        /// </summary>
        public static VRGrabConfiguration CreateNormalPreset()
        {
            var config = CreateInstance<VRGrabConfiguration>();
            config.profileName = "Normal - Estándar";
            config.description = "Configuración balanceada para la mayoría de usuarios. " +
                                "Buen equilibrio entre asistencia y control preciso.";
            config.difficultyLevel = DifficultyLevel.Normal;
            
            // Balanced settings
            config.interactionRadiusMultiplier = 1.7f;
            config.followSmoothness = 0.82f;
            config.snapToAttachPoint = true;
            config.allowTwoHandedGrab = true;
            
            // Clear visual feedback
            config.highlightScaleMultiplier = 1.12f;
            config.highlightColor = new Color(1f, 0.9f, 0.3f, 1f);
            config.showOutline = true;
            config.outlineWidth = 5f;
            
            // Normal audio
            config.soundVolume = 0.65f;
            config.enableAudioFeedback = true;
            
            // Balanced haptics
            config.enableHaptics = true;
            config.grabHapticIntensity = 0.65f;
            config.grabHapticDuration = 0.13f;
            config.hoverHapticIntensity = 0.25f;
            
            // Standard physics
            config.throwMultiplier = 1.0f;
            config.canBeThrown = true;
            config.heldDrag = 0.6f;
            
            return config;
        }

        /// <summary>
        /// Creates a Precise preset (users with good dexterity)
        /// </summary>
        public static VRGrabConfiguration CreatePrecisePreset()
        {
            var config = CreateInstance<VRGrabConfiguration>();
            config.profileName = "Preciso - Avanzado";
            config.description = "Configuración para usuarios con buena destreza. " +
                                "Zonas de agarre más pequeñas, control preciso.";
            config.difficultyLevel = DifficultyLevel.Precise;
            
            // Smaller interaction zones
            config.interactionRadiusMultiplier = 1.3f;
            config.followSmoothness = 0.75f;
            config.snapToAttachPoint = false;
            config.allowTwoHandedGrab = true;
            
            // Subtle visual feedback
            config.highlightScaleMultiplier = 1.05f;
            config.highlightColor = new Color(0.8f, 0.9f, 1f, 1f);
            config.showOutline = true;
            config.outlineWidth = 3f;
            
            // Normal audio
            config.soundVolume = 0.5f;
            config.enableAudioFeedback = true;
            
            // Subtle haptics
            config.enableHaptics = true;
            config.grabHapticIntensity = 0.5f;
            config.grabHapticDuration = 0.1f;
            config.hoverHapticIntensity = 0.15f;
            
            // Responsive physics
            config.throwMultiplier = 1.3f;
            config.canBeThrown = true;
            config.heldDrag = 0.3f;
            
            return config;
        }

        /// <summary>
        /// Applies this configuration to a VRInteractableObject
        /// </summary>
        public void ApplyToInteractable(VRInteractableObject interactable)
        {
            if (interactable == null)
            {
                Debug.LogError("[VRGrabConfiguration] Cannot apply config to null interactable");
                return;
            }

            // Use reflection to apply settings since VRInteractableObject fields are serialized
            var serializedObject = new UnityEditor.SerializedObject(interactable);
            
            serializedObject.FindProperty("_interactionRadiusMultiplier").floatValue = interactionRadiusMultiplier;
            serializedObject.FindProperty("_followSmoothness").floatValue = followSmoothness;
            serializedObject.FindProperty("_allowTwoHandedGrab").boolValue = allowTwoHandedGrab;
            serializedObject.FindProperty("_snapToAttachPoint").boolValue = snapToAttachPoint;
            
            serializedObject.FindProperty("_highlightScaleMultiplier").floatValue = highlightScaleMultiplier;
            serializedObject.FindProperty("_highlightColor").colorValue = highlightColor;
            serializedObject.FindProperty("_showOutline").boolValue = showOutline;
            serializedObject.FindProperty("_outlineWidth").floatValue = outlineWidth;
            
            serializedObject.FindProperty("_soundVolume").floatValue = soundVolume;
            
            serializedObject.FindProperty("_enableHaptics").boolValue = enableHaptics;
            serializedObject.FindProperty("_grabHapticIntensity").floatValue = grabHapticIntensity;
            serializedObject.FindProperty("_grabHapticDuration").floatValue = grabHapticDuration;
            serializedObject.FindProperty("_hoverHapticIntensity").floatValue = hoverHapticIntensity;
            
            serializedObject.FindProperty("_throwMultiplier").floatValue = throwMultiplier;
            serializedObject.FindProperty("_canBeThrown").boolValue = canBeThrown;
            
            serializedObject.ApplyModifiedProperties();
            
            Debug.Log($"[VRGrabConfiguration] ✓ Applied '{profileName}' preset to {interactable.ObjectName}");
        }

        /// <summary>
        /// Validates configuration values
        /// </summary>
        private void OnValidate()
        {
            // Ensure values are within reasonable ranges
            interactionRadiusMultiplier = Mathf.Clamp(interactionRadiusMultiplier, 1.0f, 3.0f);
            followSmoothness = Mathf.Clamp01(followSmoothness);
            highlightScaleMultiplier = Mathf.Clamp(highlightScaleMultiplier, 1.0f, 1.3f);
            soundVolume = Mathf.Clamp01(soundVolume);
            grabHapticIntensity = Mathf.Clamp01(grabHapticIntensity);
            hoverHapticIntensity = Mathf.Clamp(hoverHapticIntensity, 0f, 0.5f);
            throwMultiplier = Mathf.Clamp(throwMultiplier, 0.5f, 2.0f);
            outlineWidth = Mathf.Clamp(outlineWidth, 2f, 10f);
        }
    }
}