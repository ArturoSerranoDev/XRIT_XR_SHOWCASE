using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Filtering;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace XRShowcase
{
    /// <summary>
    /// Hover + select filter that only lets interactors of a given handedness interact with this object.
    /// Shows how to implement <see cref="IXRSelectFilter"/> / <see cref="IXRHoverFilter"/>.
    /// </summary>
    [RequireComponent(typeof(XRBaseInteractable))]
    public class HandednessFilter : MonoBehaviour, IXRSelectFilter, IXRHoverFilter
    {
        public InteractorHandedness allowedHand = InteractorHandedness.Right;
        [Tooltip("Gaze/head interactors report 'None'. Allow them?")]
        public bool allowNoHandedness;

        XRBaseInteractable m_Interactable;

        public bool canProcess => isActiveAndEnabled;

        void Awake() => m_Interactable = GetComponent<XRBaseInteractable>();

        void OnEnable()
        {
            m_Interactable.selectFilters.Add(this);
            m_Interactable.hoverFilters.Add(this);
        }

        void OnDisable()
        {
            m_Interactable.selectFilters.Remove(this);
            m_Interactable.hoverFilters.Remove(this);
        }

        bool Allowed(IXRInteractor interactor) =>
            interactor.handedness == allowedHand || (allowNoHandedness && interactor.handedness == InteractorHandedness.None);

        public bool Process(IXRSelectInteractor interactor, IXRSelectInteractable interactable) => Allowed(interactor);
        public bool Process(IXRHoverInteractor interactor, IXRHoverInteractable interactable) => Allowed(interactor);
    }
}
