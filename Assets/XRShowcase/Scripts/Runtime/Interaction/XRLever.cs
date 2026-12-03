using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace XRShowcase
{
    /// <summary>
    /// A lever that rotates its handle around the local X axis following the interactor.
    /// Demonstrates writing a custom interactable by overriding <see cref="XRBaseInteractable.ProcessInteractable"/>.
    /// </summary>
    public class XRLever : XRBaseInteractable
    {
        [Tooltip("The handle that rotates around this object's local X axis.")]
        public Transform handle;
        public float minAngle = -50f;
        public float maxAngle = 50f;
        [Tooltip("Snap to the closest end when released.")]
        public bool lockToEnds = true;
        public bool startOn;

        public UnityEvent onLeverOn = new();
        public UnityEvent onLeverOff = new();
        public UnityEvent<float> onValueChanged = new();

        IXRSelectInteractor m_Interactor;
        bool m_On;

        public bool isOn => m_On;
        public float normalizedValue { get; private set; }

        protected override void Awake()
        {
            base.Awake();
            m_On = startOn;
            SetAngle(startOn ? maxAngle : minAngle, false);
        }

        protected override void OnSelectEntered(SelectEnterEventArgs args)
        {
            base.OnSelectEntered(args);
            m_Interactor = args.interactorObject;
        }

        protected override void OnSelectExited(SelectExitEventArgs args)
        {
            base.OnSelectExited(args);
            m_Interactor = null;
            if (lockToEnds)
                SetAngle(m_On ? maxAngle : minAngle, true);
        }

        public override void ProcessInteractable(XRInteractionUpdateOrder.UpdatePhase updatePhase)
        {
            base.ProcessInteractable(updatePhase);
            if (updatePhase != XRInteractionUpdateOrder.UpdatePhase.Dynamic || m_Interactor == null)
                return;

            var attach = m_Interactor.GetAttachTransform(this);
            var local = transform.InverseTransformPoint(attach.position);
            local.x = 0f;
            if (local.sqrMagnitude < 1e-6f)
                return;
            var angle = Mathf.Atan2(local.z, local.y) * Mathf.Rad2Deg;
            SetAngle(angle, true);
        }

        public void SetOn(bool on) => SetAngle(on ? maxAngle : minAngle, true);

        void SetAngle(float angle, bool notify)
        {
            angle = Mathf.Clamp(angle, minAngle, maxAngle);
            if (handle != null)
                handle.localRotation = Quaternion.Euler(angle, 0f, 0f);

            normalizedValue = Mathf.InverseLerp(minAngle, maxAngle, angle);
            if (!notify)
                return;
            onValueChanged.Invoke(normalizedValue);

            var range = maxAngle - minAngle;
            if (!m_On && angle >= maxAngle - range * 0.1f)
            {
                m_On = true;
                onLeverOn.Invoke();
                if (m_Interactor != null)
                    Haptics.Send(m_Interactor, 0.6f, 0.08f);
            }
            else if (m_On && angle <= minAngle + range * 0.1f)
            {
                m_On = false;
                onLeverOff.Invoke();
                if (m_Interactor != null)
                    Haptics.Send(m_Interactor, 0.6f, 0.08f);
            }
        }
    }
}
