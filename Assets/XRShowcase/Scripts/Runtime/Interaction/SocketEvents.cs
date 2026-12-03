using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace XRShowcase
{
    /// <summary>
    /// Turns socket select enter/exit into simple UnityEvents, optionally only for objects with a given name prefix
    /// ("the right key in the right lock"). Also colours a ring renderer to show the socket state.
    /// </summary>
    [RequireComponent(typeof(XRSocketInteractor))]
    public class SocketEvents : MonoBehaviour
    {
        [Tooltip("If set, only objects whose name starts with this are considered correct.")]
        public string acceptedNamePrefix;
        public Renderer indicator;
        public Color emptyColor = new(1f, 0.35f, 0.3f);
        public Color filledColor = new(0.3f, 1f, 0.45f);

        public UnityEvent onFilled = new();
        public UnityEvent onEmptied = new();
        public UnityEvent<bool> onStateChanged = new();

        XRSocketInteractor m_Socket;
        MaterialPropertyBlock m_Block;
        bool m_Filled;

        public bool isFilled => m_Filled;

        void Awake()
        {
            m_Socket = GetComponent<XRSocketInteractor>();
            m_Block = new MaterialPropertyBlock();
            SetIndicator(false);
        }

        void OnEnable()
        {
            m_Socket.selectEntered.AddListener(OnEnter);
            m_Socket.selectExited.AddListener(OnExit);
        }

        void OnDisable()
        {
            m_Socket.selectEntered.RemoveListener(OnEnter);
            m_Socket.selectExited.RemoveListener(OnExit);
        }

        void OnEnter(SelectEnterEventArgs args)
        {
            var correct = string.IsNullOrEmpty(acceptedNamePrefix) || args.interactableObject.transform.name.StartsWith(acceptedNamePrefix);
            if (!correct)
                return;
            m_Filled = true;
            SetIndicator(true);
            ToneGenerator.PlayAt(transform.position, 880f, 0.2f, ToneGenerator.Wave.Pluck, 0.5f);
            onFilled.Invoke();
            onStateChanged.Invoke(true);
        }

        void OnExit(SelectExitEventArgs args)
        {
            if (!m_Filled)
                return;
            m_Filled = false;
            SetIndicator(false);
            onEmptied.Invoke();
            onStateChanged.Invoke(false);
        }

        void SetIndicator(bool filled)
        {
            if (indicator == null)
                return;
            indicator.GetPropertyBlock(m_Block);
            var c = filled ? filledColor : emptyColor;
            m_Block.SetColor("_BaseColor", c);
            m_Block.SetColor("_EmissionColor", c * 0.8f);
            indicator.SetPropertyBlock(m_Block);
        }
    }
}
