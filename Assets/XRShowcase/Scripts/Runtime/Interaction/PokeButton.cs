using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Filtering;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace XRShowcase
{
    /// <summary>
    /// A physical push button: an <see cref="XRSimpleInteractable"/> + <see cref="XRPokeFilter"/>.
    /// The cap follows the poke depth (interaction strength) and <see cref="onPressed"/> fires on poke select.
    /// Also reacts to ray/near select so it works with any interactor.
    /// </summary>
    [RequireComponent(typeof(XRSimpleInteractable))]
    public class PokeButton : MonoBehaviour
    {
        public Transform cap;
        [Tooltip("How far (local units of the cap's parent) the cap travels when fully pressed.")]
        public Vector3 pressedOffset = new(0f, -0.012f, 0f);
        public bool toggle;
        public Color offColor = new(0.85f, 0.85f, 0.9f);
        public Color onColor = new(0.3f, 0.9f, 0.4f);
        public float toneFrequency = 660f;

        public UnityEvent onPressed = new();
        public UnityEvent<bool> onToggled = new();

        XRSimpleInteractable m_Interactable;
        XRPokeFilter m_PokeFilter;
        Vector3 m_CapStart;
        bool m_On;
        Renderer m_CapRenderer;
        MaterialPropertyBlock m_Block;

        public bool isOn => m_On;

        void Awake()
        {
            m_Interactable = GetComponent<XRSimpleInteractable>();
            m_PokeFilter = GetComponent<XRPokeFilter>();
            if (cap != null)
            {
                m_CapStart = cap.localPosition;
                m_CapRenderer = cap.GetComponent<Renderer>();
            }

            m_Block = new MaterialPropertyBlock();
            UpdateColor();
        }

        void OnEnable() => m_Interactable.selectEntered.AddListener(OnSelect);
        void OnDisable() => m_Interactable.selectEntered.RemoveListener(OnSelect);

        void OnSelect(SelectEnterEventArgs args)
        {
            if (toggle)
            {
                m_On = !m_On;
                onToggled.Invoke(m_On);
            }

            onPressed.Invoke();
            Haptics.Send(args.interactorObject, 0.5f, 0.05f);
            ToneGenerator.PlayAt(transform.position, toneFrequency, 0.12f, ToneGenerator.Wave.Blip, 0.35f);
            UpdateColor();
        }

        public void SetOn(bool on)
        {
            m_On = on;
            UpdateColor();
        }

        void Update()
        {
            if (cap == null)
                return;
            var strength = 0f;
            if (m_PokeFilter != null && m_PokeFilter.pokeStateData != null)
                strength = m_PokeFilter.pokeStateData.Value.interactionStrength;
            if (m_Interactable.isSelected)
                strength = 1f;
            cap.localPosition = Vector3.Lerp(cap.localPosition, m_CapStart + pressedOffset * strength, Time.deltaTime * 30f);
        }

        void UpdateColor()
        {
            if (m_CapRenderer == null)
                return;
            m_CapRenderer.GetPropertyBlock(m_Block);
            var c = (!toggle || m_On) && toggle ? onColor : offColor;
            m_Block.SetColor("_BaseColor", c);
            m_CapRenderer.SetPropertyBlock(m_Block);
        }
    }
}
