using UnityEngine;
using UnityEngine.XR.Hands;
using System.Collections.Generic;

namespace VRCUIDA.Interaction.HandTracking
{
    /// <summary>
    /// Detects and processes hand gestures using OpenXR Hand Tracking.
    /// Supports common VR gestures: pinch, grab, point, thumbs up, peace sign.
    /// Compatible with Meta Quest 2/3 hand tracking without controllers.
    /// </summary>
    public class HandGestureDetector : MonoBehaviour
    {
        [Header("Hand Configuration")]
        [Tooltip("Which hand this detector tracks")]
        [SerializeField] private Handedness _handedness = Handedness.Left;

        [Header("Gesture Thresholds")]
        [Tooltip("Distance threshold for pinch gesture (meters)")]
        [SerializeField] private float _pinchThreshold = 0.03f;

        [Tooltip("Curl threshold for grab gesture (0-1)")]
        [SerializeField][Range(0f, 1f)] private float _grabCurlThreshold = 0.7f;

        [Tooltip("Extension threshold for point gesture (0-1)")]
        [SerializeField][Range(0f, 1f)] private float _pointExtensionThreshold = 0.8f;

        [Header("Gesture Filtering")]
        [Tooltip("Minimum duration to confirm gesture (seconds)")]
        [SerializeField] private float _gestureConfirmationTime = 0.1f;

        [Tooltip("Enable gesture smoothing")]
        [SerializeField] private bool _enableSmoothing = true;

        [Header("Debug")]
        [SerializeField] private bool _debugMode = false;
        [SerializeField] private bool _drawGizmos = true;

        // Current gesture state
        private GestureType _currentGesture = GestureType.None;
        private GestureType _previousGesture = GestureType.None;
        private float _gestureHoldTime = 0f;

        // Hand tracking data
        private XRHand _trackedHand;
        private bool _isHandTracked = false;

        // Finger positions
        private Vector3 _thumbTipPos;
        private Vector3 _indexTipPos;
        private Vector3 _middleTipPos;
        private Vector3 _ringTipPos;
        private Vector3 _pinkyTipPos;

        // Events
        public delegate void GestureEventHandler(GestureType gesture);
        public event GestureEventHandler OnGestureDetected;
        public event GestureEventHandler OnGestureReleased;
        public event GestureEventHandler OnGestureHeld;

        /// <summary>
        /// Supported hand gestures
        /// </summary>
        public enum GestureType
        {
            None,           // No gesture
            Pinch,          // Thumb + Index finger touching
            Grab,           // Closed fist
            Point,          // Index finger extended, others curled
            ThumbsUp,       // Thumb up, others curled
            PeaceSign,      // Index + Middle extended, others curled
            OpenPalm        // All fingers extended
        }

        /// <summary>
        /// Hand side
        /// </summary>
        public enum Handedness
        {
            Left,
            Right
        }

        // Properties
        public GestureType CurrentGesture => _currentGesture;
        public bool IsHandTracked => _isHandTracked;
        public Handedness Hand => _handedness;

        private void Awake()
        {
            if (_debugMode)
            {
                Debug.Log($"[HandGestureDetector] 👋 Initialized for {_handedness} hand");
            }
        }

        private void Update()
        {
            UpdateHandTracking();

            if (_isHandTracked)
            {
                DetectGestures();
                UpdateGestureState();
            }
        }

        /// <summary>
        /// Updates hand tracking data from OpenXR
        /// </summary>
        private void UpdateHandTracking()
        {
            // Get active XR Hands subsystems
            var subsystems = new List<XRHandSubsystem>();
            UnityEngine.SubsystemManager.GetSubsystems(subsystems);
            
            if (subsystems.Count == 0)
            {
                _isHandTracked = false;
                return;
            }

            // Get tracked hand from first active subsystem
            var subsystem = subsystems[0];
            _trackedHand = _handedness == Handedness.Left ? 
                subsystem.leftHand : subsystem.rightHand;

            _isHandTracked = _trackedHand.isTracked;

            if (!_isHandTracked)
            {
                _currentGesture = GestureType.None;
                return;
            }

            // Update finger tip positions
            UpdateFingerPositions();

            // Detect current gesture
            DetectGestures();

            if (_debugMode)
            {
                Debug.Log($"[HandGestureDetector] ✋ {_handedness} hand tracked: {_isHandTracked}, Gesture: {_currentGesture}");
            }
        }

        /// <summary>
        /// Updates finger tip positions from hand tracking data
        /// </summary>
        private void UpdateFingerPositions()
        {
            // Thumb
            if (_trackedHand.GetJoint(XRHandJointID.ThumbTip).TryGetPose(out var thumbPose))
            {
                _thumbTipPos = thumbPose.position;
            }

            // Index
            if (_trackedHand.GetJoint(XRHandJointID.IndexTip).TryGetPose(out var indexPose))
            {
                _indexTipPos = indexPose.position;
            }

            // Middle
            if (_trackedHand.GetJoint(XRHandJointID.MiddleTip).TryGetPose(out var middlePose))
            {
                _middleTipPos = middlePose.position;
            }

            // Ring
            if (_trackedHand.GetJoint(XRHandJointID.RingTip).TryGetPose(out var ringPose))
            {
                _ringTipPos = ringPose.position;
            }

            // Pinky
            if (_trackedHand.GetJoint(XRHandJointID.LittleTip).TryGetPose(out var pinkyPose))
            {
                _pinkyTipPos = pinkyPose.position;
            }
        }

        /// <summary>
        /// Detects current hand gesture
        /// </summary>
        private void DetectGestures()
        {
            GestureType detectedGesture = GestureType.None;

            // Check gestures in order of priority
            if (IsPinching())
            {
                detectedGesture = GestureType.Pinch;
            }
            else if (IsGrabbing())
            {
                detectedGesture = GestureType.Grab;
            }
            else if (IsPointing())
            {
                detectedGesture = GestureType.Point;
            }
            else if (IsThumbsUp())
            {
                detectedGesture = GestureType.ThumbsUp;
            }
            else if (IsPeaceSign())
            {
                detectedGesture = GestureType.PeaceSign;
            }
            else if (IsOpenPalm())
            {
                detectedGesture = GestureType.OpenPalm;
            }

            _previousGesture = _currentGesture;
            _currentGesture = detectedGesture;
        }

        /// <summary>
        /// Updates gesture state and fires events
        /// </summary>
        private void UpdateGestureState()
        {
            // Gesture changed
            if (_currentGesture != _previousGesture)
            {
                _gestureHoldTime = 0f;

                // Released previous gesture
                if (_previousGesture != GestureType.None)
                {
                    OnGestureReleased?.Invoke(_previousGesture);

                    if (_debugMode)
                    {
                        Debug.Log($"[HandGestureDetector] ✋ {_handedness} hand released: {_previousGesture}");
                    }
                }

                // Detected new gesture
                if (_currentGesture != GestureType.None)
                {
                    if (_debugMode)
                    {
                        Debug.Log($"[HandGestureDetector] 👆 {_handedness} hand detected: {_currentGesture}");
                    }
                }
            }
            // Gesture held
            else if (_currentGesture != GestureType.None)
            {
                _gestureHoldTime += Time.deltaTime;

                // Confirm gesture after threshold time
                if (_gestureHoldTime >= _gestureConfirmationTime)
                {
                    OnGestureDetected?.Invoke(_currentGesture);
                    OnGestureHeld?.Invoke(_currentGesture);
                }
            }
        }

        #region Gesture Detection Methods

        /// <summary>
        /// Checks if hand is pinching (thumb + index together)
        /// </summary>
        private bool IsPinching()
        {
            float distance = Vector3.Distance(_thumbTipPos, _indexTipPos);
            return distance < _pinchThreshold;
        }

        /// <summary>
        /// Checks if hand is grabbing (all fingers curled)
        /// </summary>
        private bool IsGrabbing()
        {
            // Calculate finger curl for all fingers except thumb
            float indexCurl = GetFingerCurl(XRHandJointID.IndexProximal, XRHandJointID.IndexTip);
            float middleCurl = GetFingerCurl(XRHandJointID.MiddleProximal, XRHandJointID.MiddleTip);
            float ringCurl = GetFingerCurl(XRHandJointID.RingProximal, XRHandJointID.RingTip);
            float pinkyCurl = GetFingerCurl(XRHandJointID.LittleProximal, XRHandJointID.LittleTip);

            float averageCurl = (indexCurl + middleCurl + ringCurl + pinkyCurl) / 4f;

            return averageCurl > _grabCurlThreshold;
        }

        /// <summary>
        /// Checks if hand is pointing (index extended, others curled)
        /// </summary>
        private bool IsPointing()
        {
            float indexExtension = GetFingerExtension(XRHandJointID.IndexProximal, XRHandJointID.IndexTip);
            float middleCurl = GetFingerCurl(XRHandJointID.MiddleProximal, XRHandJointID.MiddleTip);
            float ringCurl = GetFingerCurl(XRHandJointID.RingProximal, XRHandJointID.RingTip);
            float pinkyCurl = GetFingerCurl(XRHandJointID.LittleProximal, XRHandJointID.LittleTip);

            return indexExtension > _pointExtensionThreshold &&
                   middleCurl > 0.5f && ringCurl > 0.5f && pinkyCurl > 0.5f;
        }

        /// <summary>
        /// Checks if hand is showing thumbs up
        /// </summary>
        private bool IsThumbsUp()
        {
            // Get thumb direction
            if (!_trackedHand.GetJoint(XRHandJointID.ThumbProximal).TryGetPose(out var thumbProxPose))
                return false;

            if (!_trackedHand.GetJoint(XRHandJointID.ThumbTip).TryGetPose(out var thumbTipPose))
                return false;

            Vector3 thumbDir = (thumbTipPose.position - thumbProxPose.position).normalized;

            // Check if thumb points up
            bool thumbUp = Vector3.Dot(thumbDir, Vector3.up) > 0.7f;

            // Check if other fingers curled
            float indexCurl = GetFingerCurl(XRHandJointID.IndexProximal, XRHandJointID.IndexTip);
            float middleCurl = GetFingerCurl(XRHandJointID.MiddleProximal, XRHandJointID.MiddleTip);
            float ringCurl = GetFingerCurl(XRHandJointID.RingProximal, XRHandJointID.RingTip);
            float pinkyCurl = GetFingerCurl(XRHandJointID.LittleProximal, XRHandJointID.LittleTip);

            float averageCurl = (indexCurl + middleCurl + ringCurl + pinkyCurl) / 4f;

            return thumbUp && averageCurl > 0.6f;
        }

        /// <summary>
        /// Checks if hand is showing peace sign (index + middle extended)
        /// </summary>
        private bool IsPeaceSign()
        {
            float indexExt = GetFingerExtension(XRHandJointID.IndexProximal, XRHandJointID.IndexTip);
            float middleExt = GetFingerExtension(XRHandJointID.MiddleProximal, XRHandJointID.MiddleTip);
            float ringCurl = GetFingerCurl(XRHandJointID.RingProximal, XRHandJointID.RingTip);
            float pinkyCurl = GetFingerCurl(XRHandJointID.LittleProximal, XRHandJointID.LittleTip);

            return indexExt > 0.7f && middleExt > 0.7f &&
                   ringCurl > 0.5f && pinkyCurl > 0.5f;
        }

        /// <summary>
        /// Checks if hand is showing open palm (all fingers extended)
        /// </summary>
        private bool IsOpenPalm()
        {
            float indexExt = GetFingerExtension(XRHandJointID.IndexProximal, XRHandJointID.IndexTip);
            float middleExt = GetFingerExtension(XRHandJointID.MiddleProximal, XRHandJointID.MiddleTip);
            float ringExt = GetFingerExtension(XRHandJointID.RingProximal, XRHandJointID.RingTip);
            float pinkyExt = GetFingerExtension(XRHandJointID.LittleProximal, XRHandJointID.LittleTip);

            float averageExtension = (indexExt + middleExt + ringExt + pinkyExt) / 4f;

            return averageExtension > 0.7f;
        }

        #endregion

        #region Helper Methods

        /// <summary>
        /// Calculates finger curl (0 = extended, 1 = fully curled)
        /// </summary>
        private float GetFingerCurl(XRHandJointID proximalJoint, XRHandJointID tipJoint)
        {
            if (!_trackedHand.GetJoint(proximalJoint).TryGetPose(out var proxPose))
                return 0f;

            if (!_trackedHand.GetJoint(tipJoint).TryGetPose(out var tipPose))
                return 0f;

            Vector3 fingerDir = (tipPose.position - proxPose.position).normalized;
            Vector3 palmDir = GetPalmForward();

            // Dot product: 1 = aligned with palm (curled), -1 = opposite (extended)
            float curl = (1f - Vector3.Dot(fingerDir, palmDir)) * 0.5f;

            return Mathf.Clamp01(curl);
        }

        /// <summary>
        /// Calculates finger extension (0 = curled, 1 = fully extended)
        /// </summary>
        private float GetFingerExtension(XRHandJointID proximalJoint, XRHandJointID tipJoint)
        {
            return 1f - GetFingerCurl(proximalJoint, tipJoint);
        }

        /// <summary>
        /// Gets palm forward direction
        /// </summary>
        private Vector3 GetPalmForward()
        {
            if (_trackedHand.GetJoint(XRHandJointID.Palm).TryGetPose(out var palmPose))
            {
                return palmPose.rotation * Vector3.forward;
            }
            return Vector3.forward;
        }

        #endregion

        #region Debug Visualization

        private void OnDrawGizmos()
        {
            if (!_drawGizmos || !_isHandTracked) return;

            // Draw finger tips
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(_thumbTipPos, 0.01f);
            Gizmos.DrawWireSphere(_indexTipPos, 0.01f);
            Gizmos.DrawWireSphere(_middleTipPos, 0.01f);
            Gizmos.DrawWireSphere(_ringTipPos, 0.01f);
            Gizmos.DrawWireSphere(_pinkyTipPos, 0.01f);

            // Draw pinch line
            if (_currentGesture == GestureType.Pinch)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawLine(_thumbTipPos, _indexTipPos);
            }
        }

        #endregion

        private void OnValidate()
        {
            _pinchThreshold = Mathf.Max(0.01f, _pinchThreshold);
            _grabCurlThreshold = Mathf.Clamp01(_grabCurlThreshold);
            _pointExtensionThreshold = Mathf.Clamp01(_pointExtensionThreshold);
            _gestureConfirmationTime = Mathf.Max(0.05f, _gestureConfirmationTime);
        }
    }
}
