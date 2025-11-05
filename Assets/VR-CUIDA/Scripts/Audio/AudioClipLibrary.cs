using UnityEngine;
using System.Collections.Generic;

namespace VRCUIDA.Audio
{
    /// <summary>
    /// Centralized library of audio clips for the VR-CUIDA project.
    /// Organizes clips by category (UI, Ambient, Narration) for easy access.
    /// </summary>
    [CreateAssetMenu(fileName = "AudioClipLibrary", menuName = "VR-CUIDA/Audio/Audio Clip Library")]
    public class AudioClipLibrary : ScriptableObject
    {
        [System.Serializable]
        public class AudioClipEntry
        {
            public string id;
            public AudioClip clip;
            [Range(0f, 1f)] public float defaultVolume = 1f;
            [TextArea(2, 4)] public string description;
        }

        [Header("UI Sounds")]
        [Tooltip("Button click, hover, menu open/close sounds")]
        public List<AudioClipEntry> uiSounds = new List<AudioClipEntry>();

        [Header("Ambient Sounds")]
        [Tooltip("Background music, environment sounds")]
        public List<AudioClipEntry> ambientSounds = new List<AudioClipEntry>();

        [Header("Narration")]
        [Tooltip("Instructions, guidance, feedback for elderly users")]
        public List<AudioClipEntry> narrationClips = new List<AudioClipEntry>();

        [Header("Feedback Sounds")]
        [Tooltip("Success, error, warning sounds")]
        public List<AudioClipEntry> feedbackSounds = new List<AudioClipEntry>();

        private Dictionary<string, AudioClipEntry> _clipCache;

        private void OnEnable()
        {
            BuildCache();
        }

        private void BuildCache()
        {
            _clipCache = new Dictionary<string, AudioClipEntry>();

            AddToCache(uiSounds);
            AddToCache(ambientSounds);
            AddToCache(narrationClips);
            AddToCache(feedbackSounds);
        }

        private void AddToCache(List<AudioClipEntry> entries)
        {
            foreach (var entry in entries)
            {
                if (!string.IsNullOrEmpty(entry.id) && entry.clip != null)
                {
                    if (_clipCache.ContainsKey(entry.id))
                    {
                        Debug.LogWarning($"[AudioClipLibrary] ⚠️ Duplicate ID: {entry.id}");
                    }
                    else
                    {
                        _clipCache[entry.id] = entry;
                    }
                }
            }
        }

        /// <summary>
        /// Gets an audio clip entry by ID.
        /// </summary>
        public AudioClipEntry GetClipEntry(string id)
        {
            if (_clipCache == null) BuildCache();

            if (_clipCache.TryGetValue(id, out AudioClipEntry entry))
            {
                return entry;
            }

            Debug.LogWarning($"[AudioClipLibrary] ⚠️ Clip not found: {id}");
            return null;
        }

        /// <summary>
        /// Gets an audio clip by ID.
        /// </summary>
        public AudioClip GetClip(string id)
        {
            return GetClipEntry(id)?.clip;
        }

        /// <summary>
        /// Gets the default volume for a clip by ID.
        /// </summary>
        public float GetDefaultVolume(string id)
        {
            return GetClipEntry(id)?.defaultVolume ?? 1f;
        }

        #region Quick Access Methods

        // UI Sounds
        public AudioClip GetMenuOpenSound() => GetClip("menu_open");
        public AudioClip GetMenuCloseSound() => GetClip("menu_close");
        public AudioClip GetButtonHoverSound() => GetClip("button_hover");
        public AudioClip GetButtonClickSound() => GetClip("button_click");

        // Feedback
        public AudioClip GetSuccessSound() => GetClip("success");
        public AudioClip GetErrorSound() => GetClip("error");
        public AudioClip GetWarningSound() => GetClip("warning");

        // Ambient
        public AudioClip GetCalmbientMusic() => GetClip("calm_ambient");

        #endregion

        #region Editor Utilities
        
#if UNITY_EDITOR
        [ContextMenu("Validate Library")]
        private void ValidateLibrary()
        {
            int totalClips = uiSounds.Count + ambientSounds.Count + narrationClips.Count + feedbackSounds.Count;
            int missingClips = 0;
            int duplicateIds = 0;

            HashSet<string> ids = new HashSet<string>();

            foreach (var list in new[] { uiSounds, ambientSounds, narrationClips, feedbackSounds })
            {
                foreach (var entry in list)
                {
                    if (entry.clip == null) missingClips++;
                    if (!string.IsNullOrEmpty(entry.id))
                    {
                        if (ids.Contains(entry.id)) duplicateIds++;
                        else ids.Add(entry.id);
                    }
                }
            }

            Debug.Log($"[AudioClipLibrary] 📊 Validation Report:\n" +
                     $"  • Total Entries: {totalClips}\n" +
                     $"  • Unique IDs: {ids.Count}\n" +
                     $"  • Missing Clips: {missingClips}\n" +
                     $"  • Duplicate IDs: {duplicateIds}");
        }

        [ContextMenu("Setup Default UI Sounds")]
        private void SetupDefaultUISounds()
        {
            uiSounds = new List<AudioClipEntry>
            {
                new AudioClipEntry { id = "menu_open", defaultVolume = 0.8f, description = "Wrist menu open sound" },
                new AudioClipEntry { id = "menu_close", defaultVolume = 0.8f, description = "Wrist menu close sound" },
                new AudioClipEntry { id = "button_hover", defaultVolume = 0.6f, description = "Button hover feedback" },
                new AudioClipEntry { id = "button_click", defaultVolume = 0.9f, description = "Button click confirmation" },
            };

            feedbackSounds = new List<AudioClipEntry>
            {
                new AudioClipEntry { id = "success", defaultVolume = 1f, description = "Task completed successfully" },
                new AudioClipEntry { id = "error", defaultVolume = 1f, description = "Error occurred" },
                new AudioClipEntry { id = "warning", defaultVolume = 0.8f, description = "Warning notification" },
            };

            Debug.Log("[AudioClipLibrary] ✅ Created default UI sound entries");
            UnityEditor.EditorUtility.SetDirty(this);
        }
#endif

        #endregion
    }
}
