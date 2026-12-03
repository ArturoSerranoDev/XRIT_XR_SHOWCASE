using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace XRShowcase
{
    /// <summary>
    /// Sends a haptic impulse with a configurable amplitude/duration to whatever interactor hovers,
    /// selects or activates this interactable. Also plays a matching tone so the difference is audible.
    /// </summary>
    [RequireComponent(typeof(XRBaseInteractable))]
    public class HapticPad : MonoBehaviour
    {
        [Range(0f, 1f)] public float amplitude = 0.5f;
        public float duration = 0.1f;
        public bool onHover = true;
        public bool onSelect = true;
        public bool onActivate = true;
        public bool playTone = true;

        XRBaseInteractable m_Interactable;

        void Awake() => m_Interactable = GetComponent<XRBaseInteractable>();

        void OnEnable()
        {
            m_Interactable.hoverEntered.AddListener(OnHover);
            m_Interactable.selectEntered.AddListener(OnSelect);
            m_Interactable.activated.AddListener(OnActivate);
        }

        void OnDisable()
        {
            m_Interactable.hoverEntered.RemoveListener(OnHover);
            m_Interactable.selectEntered.RemoveListener(OnSelect);
            m_Interactable.activated.RemoveListener(OnActivate);
        }

        void OnHover(HoverEnterEventArgs args)
        {
            if (onHover)
                Pulse(args);
        }

        void OnSelect(SelectEnterEventArgs args)
        {
            if (onSelect)
                Pulse(args);
        }

        void OnActivate(ActivateEventArgs args)
        {
            if (onActivate)
                Pulse(args);
        }

        void Pulse(BaseInteractionEventArgs args)
        {
            Haptics.Send(args.interactorObject, amplitude, duration);
            if (playTone)
                ToneGenerator.PlayAt(transform.position, 200f + amplitude * 600f, Mathf.Max(0.08f, duration), ToneGenerator.Wave.Pluck, 0.4f);
        }
    }
}
