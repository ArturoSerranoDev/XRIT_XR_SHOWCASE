using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace XRShowcase
{
    /// <summary>
    /// A rotary knob around the local Y axis. Turned by twisting the wrist (attach rotation) and/or
    /// by moving the hand around the knob. Outputs a normalized value and optional detents.
    /// </summary>
    public class XRKnob : XRBaseInteractable
    {
        public Transform handle;
        public float minAngle = -135f;
        public float maxAngle = 135f;
        [Range(0f, 1f)] public float startValue = 0.5f;
        [Tooltip("0 = continuous, otherwise number of detent steps (haptic ticks).")]
        public int detents = 0;

        public UnityEvent<float> onValueChanged = new();
        public UnityEvent<int> onDetentChanged = new();

        IXRSelectInteractor m_Interactor;
        float m_Angle;
        float m_LastTwist;
        int m_LastDetent = -1;

        public float value => Mathf.InverseLerp(minAngle, maxAngle, m_Angle);

        protected override void Awake()
        {
            base.Awake();
            m_Angle = Mathf.Lerp(minAngle, maxAngle, startValue);
            Apply(false);
        }

        void Start() => onValueChanged.Invoke(value);

        protected override void OnSelectEntered(SelectEnterEventArgs args)
        {
            base.OnSelectEntered(args);
            m_Interactor = args.interactorObject;
            m_LastTwist = Twist(m_Interactor.GetAttachTransform(this));
        }

        protected override void OnSelectExited(SelectExitEventArgs args)
        {
            base.OnSelectExited(args);
            m_Interactor = null;
        }

        float Twist(Transform attach)
        {
            // Project the attach "right" vector onto the knob plane and measure its angle.
            var right = transform.InverseTransformDirection(attach.right);
            right.y = 0f;
            if (right.sqrMagnitude < 1e-4f)
            {
                right = transform.InverseTransformDirection(attach.forward);
                right.y = 0f;
            }

            return Mathf.Atan2(right.x, right.z) * Mathf.Rad2Deg;
        }

        public override void ProcessInteractable(XRInteractionUpdateOrder.UpdatePhase updatePhase)
        {
            base.ProcessInteractable(updatePhase);
            if (updatePhase != XRInteractionUpdateOrder.UpdatePhase.Dynamic || m_Interactor == null)
                return;
            var twist = Twist(m_Interactor.GetAttachTransform(this));
            var delta = Mathf.DeltaAngle(m_LastTwist, twist);
            m_LastTwist = twist;
            // Wrist twist feels natural at 1.5x gain.
            m_Angle = Mathf.Clamp(m_Angle + delta * 1.5f, minAngle, maxAngle);
            Apply(true);
        }

        public void SetValue(float normalized)
        {
            m_Angle = Mathf.Lerp(minAngle, maxAngle, Mathf.Clamp01(normalized));
            Apply(true);
        }

        void Apply(bool notify)
        {
            var angle = m_Angle;
            if (detents > 1)
            {
                var step = (maxAngle - minAngle) / (detents - 1);
                var index = Mathf.RoundToInt((m_Angle - minAngle) / step);
                angle = minAngle + index * step;
                if (notify && index != m_LastDetent)
                {
                    m_LastDetent = index;
                    onDetentChanged.Invoke(index);
                    if (m_Interactor != null)
                        Haptics.Send(m_Interactor, 0.3f, 0.02f);
                }
            }

            if (handle != null)
                handle.localRotation = Quaternion.Euler(0f, angle, 0f);
            if (notify)
                onValueChanged.Invoke(Mathf.InverseLerp(minAngle, maxAngle, angle));
        }
    }
}
