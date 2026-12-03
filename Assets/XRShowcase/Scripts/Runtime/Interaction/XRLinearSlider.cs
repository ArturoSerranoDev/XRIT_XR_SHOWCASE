using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace XRShowcase
{
    /// <summary>
    /// A handle constrained to move along this object's local Z axis (a physical slider or a drawer).
    /// </summary>
    public class XRLinearSlider : XRBaseInteractable
    {
        public Transform handle;
        public float minPosition = -0.15f;
        public float maxPosition = 0.15f;
        [Range(0f, 1f)] public float startValue;

        public UnityEvent<float> onValueChanged = new();
        public UnityEvent onReachedMax = new();

        IXRSelectInteractor m_Interactor;
        Vector3 m_GrabOffset;
        float m_Value;
        bool m_AtMax;

        public float value => m_Value;

        protected override void Awake()
        {
            base.Awake();
            SetValue(startValue, false);
        }

        void Start() => onValueChanged.Invoke(m_Value);

        protected override void OnSelectEntered(SelectEnterEventArgs args)
        {
            base.OnSelectEntered(args);
            m_Interactor = args.interactorObject;
            var attachLocal = transform.InverseTransformPoint(m_Interactor.GetAttachTransform(this).position);
            m_GrabOffset = handle != null ? handle.localPosition - attachLocal : Vector3.zero;
        }

        protected override void OnSelectExited(SelectExitEventArgs args)
        {
            base.OnSelectExited(args);
            m_Interactor = null;
        }

        public override void ProcessInteractable(XRInteractionUpdateOrder.UpdatePhase updatePhase)
        {
            base.ProcessInteractable(updatePhase);
            if (updatePhase != XRInteractionUpdateOrder.UpdatePhase.Dynamic || m_Interactor == null)
                return;
            var local = transform.InverseTransformPoint(m_Interactor.GetAttachTransform(this).position) + m_GrabOffset;
            SetValue(Mathf.InverseLerp(minPosition, maxPosition, local.z), true);
        }

        public void SetValue(float normalized, bool notify = true)
        {
            m_Value = Mathf.Clamp01(normalized);
            if (handle != null)
            {
                var p = handle.localPosition;
                p.z = Mathf.Lerp(minPosition, maxPosition, m_Value);
                handle.localPosition = p;
            }

            if (!notify)
                return;
            onValueChanged.Invoke(m_Value);
            if (!m_AtMax && m_Value > 0.97f)
            {
                m_AtMax = true;
                onReachedMax.Invoke();
                if (m_Interactor != null)
                    Haptics.Send(m_Interactor, 0.5f, 0.05f);
            }
            else if (m_Value < 0.9f)
            {
                m_AtMax = false;
            }
        }
    }
}
