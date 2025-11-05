using UnityEngine;
using UnityEngine.Audio;
using System.Collections.Generic;

namespace VRCUIDA.Audio
{
    /// <summary>
    /// Singleton manager for spatial audio system in VR.
    /// Manages audio playback, volume control, and audio spatialization for elderly users.
    /// Integrates Unity Audio Spatializer for immersive 3D sound.
    /// </summary>
    public class VRAudioManager : MonoBehaviour
    {
        #region Singleton
        private static VRAudioManager _instance;
        public static VRAudioManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<VRAudioManager>();
                    if (_instance == null)
                    {
                        GameObject go = new GameObject("[VRAudioManager]");
                        _instance = go.AddComponent<VRAudioManager>();
                        DontDestroyOnLoad(go);
                    }
                }
                return _instance;
            }
        }
        #endregion

        [Header("Audio Mixer")]
        [SerializeField] private AudioMixerGroup masterMixerGroup;
        [SerializeField] private AudioMixerGroup uiMixerGroup;
        [SerializeField] private AudioMixerGroup ambientMixerGroup;
        [SerializeField] private AudioMixerGroup narrationMixerGroup;

        [Header("Volume Settings (0-1)")]
        [SerializeField, Range(0f, 1f)] private float masterVolume = 1f;
        [SerializeField, Range(0f, 1f)] private float uiVolume = 0.8f;
        [SerializeField, Range(0f, 1f)] private float ambientVolume = 0.5f;
        [SerializeField, Range(0f, 1f)] private float narrationVolume = 1f;

        [Header("3D Audio Settings")]
        [SerializeField] private bool enableSpatialization = true;
        [SerializeField, Range(0f, 500f)] private float maxDistance = 50f;
        [SerializeField] private AnimationCurve spatialBlend = AnimationCurve.Linear(0, 1, 1, 1);

        [Header("Audio Pool")]
        [SerializeField] private int audioSourcePoolSize = 10;
        private Queue<AudioSource> audioSourcePool = new Queue<AudioSource>();
        private List<AudioSource> activeAudioSources = new List<AudioSource>();

        [Header("Debug")]
        [SerializeField] private bool debugMode = false;

        private Transform listenerTransform;

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);

            InitializeAudioPool();
            FindAudioListener();

            if (debugMode)
            {
                Debug.Log($"[VRAudioManager] 🔊 Initialized:\n" +
                         $"  • Pool Size: {audioSourcePoolSize}\n" +
                         $"  • Spatialization: {(enableSpatialization ? "✓" : "✗")}\n" +
                         $"  • Master Volume: {masterVolume:F2}");
            }
        }

        private void InitializeAudioPool()
        {
            for (int i = 0; i < audioSourcePoolSize; i++)
            {
                AudioSource source = CreateAudioSource($"PooledAudioSource_{i}");
                audioSourcePool.Enqueue(source);
            }
        }

        private AudioSource CreateAudioSource(string name)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(transform);
            AudioSource source = go.AddComponent<AudioSource>();
            
            // Configure for 3D spatial audio
            source.playOnAwake = false;
            source.spatialBlend = enableSpatialization ? 1f : 0f;
            source.rolloffMode = AudioRolloffMode.Linear;
            source.maxDistance = maxDistance;
            source.dopplerLevel = 0f; // Disable doppler for comfort
            
            go.SetActive(false);
            return source;
        }

        private void FindAudioListener()
        {
            AudioListener listener = FindObjectOfType<AudioListener>();
            if (listener != null)
            {
                listenerTransform = listener.transform;
            }
            else if (Camera.main != null)
            {
                listenerTransform = Camera.main.transform;
            }
        }

        #region Public API

        /// <summary>
        /// Plays UI feedback sound (button clicks, menu open/close).
        /// </summary>
        public void PlayUISound(AudioClip clip, float volumeMultiplier = 1f)
        {
            if (clip == null) return;
            
            AudioSource source = GetPooledAudioSource();
            if (source == null) return;

            ConfigureAudioSource(source, clip, uiMixerGroup, uiVolume * volumeMultiplier, false);
            source.transform.position = listenerTransform != null ? listenerTransform.position : Vector3.zero;
            
            PlayAndReturnToPool(source, clip.length);

            if (debugMode)
                Debug.Log($"[VRAudioManager] 🔊 Playing UI sound: {clip.name}");
        }

        /// <summary>
        /// Plays 3D spatial audio at a specific world position.
        /// </summary>
        public void PlaySpatialSound(AudioClip clip, Vector3 position, float volumeMultiplier = 1f, AudioMixerGroup mixerGroup = null)
        {
            if (clip == null) return;

            AudioSource source = GetPooledAudioSource();
            if (source == null) return;

            ConfigureAudioSource(source, clip, mixerGroup ?? masterMixerGroup, masterVolume * volumeMultiplier, true);
            source.transform.position = position;

            PlayAndReturnToPool(source, clip.length);

            if (debugMode)
                Debug.Log($"[VRAudioManager] 🔊 Playing spatial sound: {clip.name} at {position}");
        }

        /// <summary>
        /// Plays ambient background music or environment sounds (looped).
        /// </summary>
        public AudioSource PlayAmbientSound(AudioClip clip, bool loop = true, float volumeMultiplier = 1f)
        {
            if (clip == null) return null;

            AudioSource source = GetPooledAudioSource();
            if (source == null) return null;

            ConfigureAudioSource(source, clip, ambientMixerGroup, ambientVolume * volumeMultiplier, false);
            source.loop = loop;
            source.transform.position = listenerTransform != null ? listenerTransform.position : Vector3.zero;
            
            source.gameObject.SetActive(true);
            source.Play();
            activeAudioSources.Add(source);

            if (debugMode)
                Debug.Log($"[VRAudioManager] 🎵 Playing ambient sound: {clip.name} (Loop: {loop})");

            return source;
        }

        /// <summary>
        /// Plays narration or instructional audio for elderly users.
        /// </summary>
        public AudioSource PlayNarration(AudioClip clip, float volumeMultiplier = 1f)
        {
            if (clip == null) return null;

            AudioSource source = GetPooledAudioSource();
            if (source == null) return null;

            ConfigureAudioSource(source, clip, narrationMixerGroup, narrationVolume * volumeMultiplier, false);
            source.transform.position = listenerTransform != null ? listenerTransform.position : Vector3.zero;

            source.gameObject.SetActive(true);
            source.Play();
            activeAudioSources.Add(source);

            if (debugMode)
                Debug.Log($"[VRAudioManager] 🗣️ Playing narration: {clip.name}");

            return source;
        }

        /// <summary>
        /// Stops a specific audio source and returns it to the pool.
        /// </summary>
        public void StopAudio(AudioSource source)
        {
            if (source == null) return;

            source.Stop();
            ReturnAudioSourceToPool(source);

            if (debugMode)
                Debug.Log($"[VRAudioManager] ⏹️ Stopped audio: {source.name}");
        }

        /// <summary>
        /// Stops all currently playing audio.
        /// </summary>
        public void StopAllAudio()
        {
            foreach (var source in activeAudioSources)
            {
                if (source != null)
                {
                    source.Stop();
                    ReturnAudioSourceToPool(source);
                }
            }
            activeAudioSources.Clear();

            if (debugMode)
                Debug.Log($"[VRAudioManager] ⏹️ Stopped all audio");
        }

        /// <summary>
        /// Sets master volume (0-1).
        /// </summary>
        public void SetMasterVolume(float volume)
        {
            masterVolume = Mathf.Clamp01(volume);
            // Apply to AudioMixer if available
        }

        /// <summary>
        /// Sets UI sounds volume (0-1).
        /// </summary>
        public void SetUIVolume(float volume)
        {
            uiVolume = Mathf.Clamp01(volume);
        }

        /// <summary>
        /// Sets ambient music volume (0-1).
        /// </summary>
        public void SetAmbientVolume(float volume)
        {
            ambientVolume = Mathf.Clamp01(volume);
        }

        /// <summary>
        /// Sets narration volume (0-1).
        /// </summary>
        public void SetNarrationVolume(float volume)
        {
            narrationVolume = Mathf.Clamp01(volume);
        }

        #endregion

        #region Audio Pool Management

        private AudioSource GetPooledAudioSource()
        {
            if (audioSourcePool.Count > 0)
            {
                return audioSourcePool.Dequeue();
            }

            // Pool exhausted, create new source
            if (debugMode)
                Debug.LogWarning($"[VRAudioManager] ⚠️ Audio pool exhausted, creating new source");

            return CreateAudioSource($"DynamicAudioSource_{System.Guid.NewGuid()}");
        }

        private void ConfigureAudioSource(AudioSource source, AudioClip clip, AudioMixerGroup mixerGroup, float volume, bool spatial)
        {
            source.clip = clip;
            source.outputAudioMixerGroup = mixerGroup;
            source.volume = volume;
            source.spatialBlend = spatial && enableSpatialization ? 1f : 0f;
            source.loop = false;
        }

        private void PlayAndReturnToPool(AudioSource source, float duration)
        {
            source.gameObject.SetActive(true);
            source.Play();
            StartCoroutine(ReturnToPoolAfterDelay(source, duration));
        }

        private System.Collections.IEnumerator ReturnToPoolAfterDelay(AudioSource source, float delay)
        {
            yield return new WaitForSeconds(delay + 0.1f);
            ReturnAudioSourceToPool(source);
        }

        private void ReturnAudioSourceToPool(AudioSource source)
        {
            if (source == null) return;

            source.Stop();
            source.clip = null;
            source.loop = false;
            source.gameObject.SetActive(false);
            
            activeAudioSources.Remove(source);
            audioSourcePool.Enqueue(source);
        }

        #endregion

        private void OnDestroy()
        {
            StopAllAudio();
        }
    }
}
