using UnityEngine;

namespace VRCUIDA.Audio
{
    /// <summary>
    /// Component for 3D spatial audio sources in VR.
    /// Optimized for elderly users with comfortable volume curves and distances.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class VRAudioSource3D : MonoBehaviour
    {
        [Header("Audio Clip")]
        [SerializeField] private AudioClip audioClip;
        [SerializeField] private bool playOnAwake = false;
        [SerializeField] private bool loop = false;

        [Header("Volume Settings")]
        [SerializeField, Range(0f, 1f)] private float volume = 0.8f;
        [SerializeField] private bool volumeRandomization = false;
        [SerializeField, Range(0f, 0.3f)] private float volumeVariation = 0.1f;

        [Header("Spatial Settings")]
        [SerializeField] private float minDistance = 1f;
        [SerializeField] private float maxDistance = 25f;
        [SerializeField] private AudioRolloffMode rolloffMode = AudioRolloffMode.Linear;

        [Header("Playback Settings")]
        [SerializeField] private bool pitchRandomization = false;
        [SerializeField, Range(0f, 0.3f)] private float pitchVariation = 0.05f;
        [SerializeField, Range(0f, 10f)] private float cooldownTime = 0.5f;

        [Header("Trigger Settings")]
        [SerializeField] private bool triggerOnProximity = false;
        [SerializeField] private float triggerDistance = 5f;
        [SerializeField] private LayerMask triggerLayers = -1;

        [Header("Debug")]
        [SerializeField] private bool debugMode = false;

        private AudioSource audioSource;
        private float lastPlayTime = -999f;
        private Transform playerTransform;
        private bool hasPlayedProximity = false;

        private void Awake()
        {
            audioSource = GetComponent<AudioSource>();
            ConfigureAudioSource();
        }

        private void Start()
        {
            if (playOnAwake && audioClip != null)
            {
                Play();
            }

            if (triggerOnProximity)
            {
                FindPlayerTransform();
            }
        }

        private void ConfigureAudioSource()
        {
            if (audioSource == null) return;

            audioSource.clip = audioClip;
            audioSource.playOnAwake = false;
            audioSource.loop = loop;
            audioSource.volume = volume;
            audioSource.spatialBlend = 1f; // Full 3D
            audioSource.rolloffMode = rolloffMode;
            audioSource.minDistance = minDistance;
            audioSource.maxDistance = maxDistance;
            audioSource.dopplerLevel = 0f; // Disable for comfort
        }

        private void Update()
        {
            if (triggerOnProximity && playerTransform != null)
            {
                CheckProximityTrigger();
            }
        }

        private void FindPlayerTransform()
        {
            // Find main camera or XR Origin
            Camera mainCam = Camera.main;
            if (mainCam != null)
            {
                playerTransform = mainCam.transform;
            }
            else
            {
                // Fallback: look for XR Origin
                GameObject xrOrigin = GameObject.Find("XR Origin");
                if (xrOrigin != null)
                {
                    playerTransform = xrOrigin.transform;
                }
            }
        }

        private void CheckProximityTrigger()
        {
            if (hasPlayedProximity) return;

            float distance = Vector3.Distance(transform.position, playerTransform.position);
            if (distance <= triggerDistance)
            {
                Play();
                hasPlayedProximity = true;

                if (debugMode)
                    Debug.Log($"[VRAudioSource3D] 🔊 Proximity trigger activated at {distance:F2}m");
            }
        }

        #region Public API

        /// <summary>
        /// Plays the audio clip with optional volume and pitch randomization.
        /// </summary>
        public void Play()
        {
            if (audioSource == null || audioClip == null) return;

            // Check cooldown
            if (Time.time - lastPlayTime < cooldownTime)
            {
                if (debugMode)
                    Debug.Log($"[VRAudioSource3D] ⏳ Cooldown active, skipping play");
                return;
            }

            // Apply randomization
            if (volumeRandomization)
            {
                audioSource.volume = volume + Random.Range(-volumeVariation, volumeVariation);
            }

            if (pitchRandomization)
            {
                audioSource.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
            }

            audioSource.Play();
            lastPlayTime = Time.time;

            if (debugMode)
                Debug.Log($"[VRAudioSource3D] ▶️ Playing: {audioClip.name} at {transform.position}");
        }

        /// <summary>
        /// Plays the audio with a specific volume multiplier.
        /// </summary>
        public void Play(float volumeMultiplier)
        {
            if (audioSource == null || audioClip == null) return;

            float originalVolume = audioSource.volume;
            audioSource.volume = volume * volumeMultiplier;
            Play();
            audioSource.volume = originalVolume;
        }

        /// <summary>
        /// Stops the audio playback.
        /// </summary>
        public void Stop()
        {
            if (audioSource == null) return;
            audioSource.Stop();

            if (debugMode)
                Debug.Log($"[VRAudioSource3D] ⏹️ Stopped");
        }

        /// <summary>
        /// Pauses the audio playback.
        /// </summary>
        public void Pause()
        {
            if (audioSource == null) return;
            audioSource.Pause();
        }

        /// <summary>
        /// Resumes the audio playback.
        /// </summary>
        public void Resume()
        {
            if (audioSource == null) return;
            audioSource.UnPause();
        }

        /// <summary>
        /// Sets the audio clip dynamically.
        /// </summary>
        public void SetClip(AudioClip clip)
        {
            audioClip = clip;
            if (audioSource != null)
            {
                audioSource.clip = clip;
            }
        }

        /// <summary>
        /// Sets the volume (0-1).
        /// </summary>
        public void SetVolume(float newVolume)
        {
            volume = Mathf.Clamp01(newVolume);
            if (audioSource != null)
            {
                audioSource.volume = volume;
            }
        }

        /// <summary>
        /// Resets proximity trigger (allows re-triggering).
        /// </summary>
        public void ResetProximityTrigger()
        {
            hasPlayedProximity = false;
        }

        #endregion

        private void OnDrawGizmosSelected()
        {
            // Visualize audio range
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, minDistance);
            
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(transform.position, maxDistance);

            if (triggerOnProximity)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireSphere(transform.position, triggerDistance);
            }
        }
    }
}
