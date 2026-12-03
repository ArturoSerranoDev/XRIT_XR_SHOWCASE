using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace XRShowcase
{
    /// <summary>
    /// A two-axis joystick: the handle tilts towards the interactor and springs back to centre on release.
    /// Outputs a Vector2 in [-1, 1].
    /// </summary>
    public class XRJoystick : XRBaseInteractable
    {
        public Transform handle;
        public float maxAngle = 30f;
        public float returnSpeed = 10f;

        public UnityEvent<Vector2> onValueChanged = new();

        IXRSelectInteractor m_Interactor;
        Vector2 m_Value;

        public Vector2 value => m_Value;

        protected override void OnSelectEntered(SelectEnterEventArgs args)
        {
            base.OnSelectEntered(args);
            m_Interactor = args.interactorObject;
        }

        protected override void OnSelectExited(SelectExitEventArgs args)
        {
            base.OnSelectExited(args);
            m_Interactor = null;
        }

        public override void ProcessInteractable(XRInteractionUpdateOrder.UpdatePhase updatePhase)
        {
            base.ProcessInteractable(updatePhase);
            if (updatePhase != XRInteractionUpdateOrder.UpdatePhase.Dynamic)
                return;

            if (m_Interactor != null)
            {
                var local = transform.InverseTransformPoint(m_Interactor.GetAttachTransform(this).position);
                if (local.y < 0.01f)
                    local.y = 0.01f;
                var ax = Mathf.Atan2(local.x, local.y) * Mathf.Rad2Deg;
                var az = Mathf.Atan2(local.z, local.y) * Mathf.Rad2Deg;
                m_Value = new Vector2(Mathf.Clamp(ax / maxAngle, -1f, 1f), Mathf.Clamp(az / maxAngle, -1f, 1f));
            }
            else
            {
                m_Value = Vector2.Lerp(m_Value, Vector2.zero, Time.deltaTime * returnSpeed);
            }

            if (handle != null)
                handle.localRotation = Quaternion.Euler(m_Value.y * maxAngle, 0f, -m_Value.x * maxAngle);
            onValueChanged.Invoke(m_Value);
        }
    }
}
