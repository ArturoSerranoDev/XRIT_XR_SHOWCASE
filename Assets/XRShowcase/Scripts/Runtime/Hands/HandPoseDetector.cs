using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Hands;

namespace XRShowcase
{
    [Flags]
    public enum HandGesture
    {
        None = 0,
        Pinch = 1 << 0,
        Fist = 1 << 1,
        Point = 1 << 2,
        OpenPalm = 1 << 3,
        ThumbsUp = 1 << 4,
        PalmUp = 1 << 5,
        PalmForward = 1 << 6,
    }

    /// <summary>
    /// Reads raw joints from the <see cref="XRHandSubsystem"/> and classifies simple gestures per hand.
    /// Complements the XR Hands gesture sample (hand shape / pose assets) with a code-only approach.
    /// </summary>
    public class HandPoseDetector : MonoBehaviour
    {
        public TMP_Text display;
        public float pinchDistance = 0.025f;
        public float curledDistance = 0.075f;
        public float extendedDistance = 0.095f;

        [Serializable]
        public class GestureEvent : UnityEvent<Handedness, HandGesture> { }

        public GestureEvent onGestureStarted = new();
        public GestureEvent onGestureEnded = new();

        public static HandPoseDetector instance { get; private set; }

        readonly List<XRHandSubsystem> m_Subsystems = new();
        readonly StringBuilder m_Sb = new();
        HandGesture m_Left;
        HandGesture m_Right;
        Pose m_LeftPalm;
        Pose m_RightPalm;
        Pose m_LeftIndexTip;
        Pose m_RightIndexTip;
        bool m_LeftTracked;
        bool m_RightTracked;

        public HandGesture Get(Handedness h) => h == Handedness.Left ? m_Left : m_Right;
        public bool IsTracked(Handedness h) => h == Handedness.Left ? m_LeftTracked : m_RightTracked;
        public Pose Palm(Handedness h) => h == Handedness.Left ? m_LeftPalm : m_RightPalm;
        public Pose IndexTip(Handedness h) => h == Handedness.Left ? m_LeftIndexTip : m_RightIndexTip;
        public bool Has(Handedness h, HandGesture g) => (Get(h) & g) == g && g != HandGesture.None;

        void Awake() => instance = this;

        void Update()
        {
            SubsystemManager.GetSubsystems(m_Subsystems);
            XRHandSubsystem subsystem = null;
            foreach (var s in m_Subsystems)
            {
                if (s.running)
                {
                    subsystem = s;
                    break;
                }
            }

            var left = HandGesture.None;
            var right = HandGesture.None;
            m_LeftTracked = m_RightTracked = false;
            if (subsystem != null)
            {
                m_LeftTracked = subsystem.leftHand.isTracked;
                m_RightTracked = subsystem.rightHand.isTracked;
                if (m_LeftTracked)
                    left = Classify(subsystem.leftHand, ref m_LeftPalm, ref m_LeftIndexTip);
                if (m_RightTracked)
                    right = Classify(subsystem.rightHand, ref m_RightPalm, ref m_RightIndexTip);
            }

            Diff(Handedness.Left, m_Left, left);
            Diff(Handedness.Right, m_Right, right);
            m_Left = left;
            m_Right = right;

            if (display != null)
            {
                m_Sb.Clear();
                if (subsystem == null)
                {
                    m_Sb.AppendLine("<color=#ff8080>No running XR Hand Subsystem.</color>");
                    m_Sb.AppendLine("Use a headset with hand tracking (or the XR Interaction Simulator hand mode).");
                }

                Row("LEFT", m_LeftTracked, left);
                Row("RIGHT", m_RightTracked, right);
                display.text = m_Sb.ToString();
            }
        }

        void Row(string label, bool tracked, HandGesture g)
        {
            m_Sb.Append($"<b>{label}</b> ");
            if (!tracked)
            {
                m_Sb.AppendLine("<color=#888>not tracked</color>");
                return;
            }

            foreach (HandGesture value in Enum.GetValues(typeof(HandGesture)))
            {
                if (value == HandGesture.None)
                    continue;
                var on = (g & value) != 0;
                m_Sb.Append(on ? $"<color=#8cff8c>[{value}]</color> " : $"<color=#555>{value}</color> ");
            }

            m_Sb.AppendLine();
        }

        void Diff(Handedness hand, HandGesture before, HandGesture after)
        {
            foreach (HandGesture value in Enum.GetValues(typeof(HandGesture)))
            {
                if (value == HandGesture.None)
                    continue;
                var was = (before & value) != 0;
                var now = (after & value) != 0;
                if (!was && now)
                    onGestureStarted.Invoke(hand, value);
                else if (was && !now)
                    onGestureEnded.Invoke(hand, value);
            }
        }

        HandGesture Classify(XRHand hand, ref Pose palmPose, ref Pose indexTipPose)
        {
            if (!TryJoint(hand, XRHandJointID.Palm, out var palm) ||
                !TryJoint(hand, XRHandJointID.ThumbTip, out var thumb) ||
                !TryJoint(hand, XRHandJointID.IndexTip, out var index) ||
                !TryJoint(hand, XRHandJointID.MiddleTip, out var middle) ||
                !TryJoint(hand, XRHandJointID.RingTip, out var ring) ||
                !TryJoint(hand, XRHandJointID.LittleTip, out var little))
                return HandGesture.None;

            palmPose = palm;
            indexTipPose = index;
            var g = HandGesture.None;
            float D(Pose a, Pose b) => Vector3.Distance(a.position, b.position);

            var indexExt = D(index, palm) > extendedDistance;
            var middleCurl = D(middle, palm) < curledDistance;
            var ringCurl = D(ring, palm) < curledDistance;
            var littleCurl = D(little, palm) < curledDistance;
            var indexCurl = D(index, palm) < curledDistance;
            var allExtended = indexExt && D(middle, palm) > extendedDistance && D(ring, palm) > extendedDistance * 0.95f && D(little, palm) > extendedDistance * 0.8f;
            var thumbOut = D(thumb, index) > 0.06f && D(thumb, palm) > 0.07f;

            if (D(thumb, index) < pinchDistance)
                g |= HandGesture.Pinch;
            if (indexCurl && middleCurl && ringCurl && littleCurl && !thumbOut)
                g |= HandGesture.Fist;
            if (indexExt && middleCurl && ringCurl && littleCurl)
                g |= HandGesture.Point;
            if (allExtended)
                g |= HandGesture.OpenPalm;
            if (indexCurl && middleCurl && ringCurl && littleCurl && thumbOut && thumb.position.y > palm.position.y + 0.04f)
                g |= HandGesture.ThumbsUp;

            // OpenXR palm joint: -Y points out of the palm.
            var palmNormal = palm.rotation * Vector3.down;
            if (Vector3.Dot(palmNormal, Vector3.up) > 0.7f)
                g |= HandGesture.PalmUp;
            var head = ShowcaseRig.Head;
            if (head != null)
            {
                var fwd = head.forward;
                fwd.y = 0f;
                if (Vector3.Dot(palmNormal, fwd.normalized) > 0.7f)
                    g |= HandGesture.PalmForward;
            }

            return g;
        }

        static bool TryJoint(XRHand hand, XRHandJointID id, out Pose pose)
        {
            if (hand.GetJoint(id).TryGetPose(out var p))
            {
                pose = ShowcaseRig.TrackingToWorld(p);
                return true;
            }

            pose = default;
            return false;
        }
    }
}
