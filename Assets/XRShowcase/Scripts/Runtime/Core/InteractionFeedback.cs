using System.Collections.Generic;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics;

namespace XRShowcase
{
    [RequireComponent(typeof(XRBaseInteractable))]
    public class InteractionFeedback : MonoBehaviour
    {
        static readonly int k_BaseColor = Shader.PropertyToID("_BaseColor");
        static readonly int k_EmissionColor = Shader.PropertyToID("_EmissionColor");

        public Color idleColor = new(0.8f, 0.8f, 0.85f);
        public Color hoverColor = new(0.4f, 0.75f, 1f);
        public Color selectColor = new(0.3f, 1f, 0.45f);
        public Color activateColor = new(1f, 0.55f, 0.15f);
        public bool useInitialColorAsIdle = true;
        public float hoverHapticAmplitude = 0.1f;

        XRBaseInteractable m_Interactable;
        Renderer[] m_Renderers;
        MaterialPropertyBlock m_Block;
        bool m_Activated;

        void Awake()
        {
            m_Interactable = GetComponent<XRBaseInteractable>();
            m_Renderers = GetComponentsInChildren<Renderer>();
            m_Block = new MaterialPropertyBlock();
            if (useInitialColorAsIdle && m_Renderers.Length > 0 && m_Renderers[0].sharedMaterial != null && m_Renderers[0].sharedMaterial.HasProperty(k_BaseColor))
                idleColor = m_Renderers[0].sharedMaterial.GetColor(k_BaseColor);
        }

        void OnEnable()
        {
            m_Interactable.hoverEntered.AddListener(OnHoverEnter);
            m_Interactable.hoverExited.AddListener(OnChanged);
            m_Interactable.selectEntered.AddListener(OnChanged);
            m_Interactable.selectExited.AddListener(OnChanged);
            m_Interactable.activated.AddListener(OnActivated);
            m_Interactable.deactivated.AddListener(OnDeactivated);
            Refresh();
        }

        void OnDisable()
        {
            m_Interactable.hoverEntered.RemoveListener(OnHoverEnter);
            m_Interactable.hoverExited.RemoveListener(OnChanged);
            m_Interactable.selectEntered.RemoveListener(OnChanged);
            m_Interactable.selectExited.RemoveListener(OnChanged);
            m_Interactable.activated.RemoveListener(OnActivated);
            m_Interactable.deactivated.RemoveListener(OnDeactivated);
        }

        void OnHoverEnter(HoverEnterEventArgs args)
        {
            if (hoverHapticAmplitude > 0f)
                Haptics.Send(args.interactorObject, hoverHapticAmplitude, 0.03f);
            Refresh();
        }

        void OnChanged(BaseInteractionEventArgs _) => Refresh();

        void OnActivated(ActivateEventArgs _)
        {
            m_Activated = true;
            Refresh();
        }

        void OnDeactivated(DeactivateEventArgs _)
        {
            m_Activated = false;
            Refresh();
        }

        void Refresh()
        {
            var c = idleColor;
            if (m_Interactable.isHovered)
                c = hoverColor;
            if (m_Interactable.isSelected)
                c = selectColor;
            if (m_Activated && m_Interactable.isSelected)
                c = activateColor;
            foreach (var r in m_Renderers)
            {
                r.GetPropertyBlock(m_Block);
                m_Block.SetColor(k_BaseColor, c);
                m_Block.SetColor(k_EmissionColor, m_Interactable.isSelected ? c * 0.3f : Color.black);
                r.SetPropertyBlock(m_Block);
            }
        }
    }
}
