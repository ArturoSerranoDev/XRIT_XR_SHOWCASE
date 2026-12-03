using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Filtering;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace XRShowcase
{
    /// <summary>
    /// Select filter that only allows selecting this interactable while a socket is empty (or full).
    /// Used for "remove the padlock before you can open the vault".
    /// </summary>
    [RequireComponent(typeof(XRBaseInteractable))]
    public class SocketConditionFilter : MonoBehaviour, IXRSelectFilter
    {
        public XRSocketInteractor socket;
        public bool requireSocketEmpty = true;

        XRBaseInteractable m_Interactable;

        public bool canProcess => isActiveAndEnabled && socket != null;

        void Awake() => m_Interactable = GetComponent<XRBaseInteractable>();
        void OnEnable() => m_Interactable.selectFilters.Add(this);
        void OnDisable() => m_Interactable.selectFilters.Remove(this);

        public bool Process(IXRSelectInteractor interactor, IXRSelectInteractable interactable)
        {
            // Keep an existing selection, only gate new ones.
            if (interactor.IsSelecting(interactable))
                return true;
            return requireSocketEmpty ? !socket.hasSelection : socket.hasSelection;
        }
    }
}
