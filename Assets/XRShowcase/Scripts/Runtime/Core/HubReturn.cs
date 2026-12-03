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
    /// <summary>
    /// Returns to the hub when the left controller menu button is pressed (or Home/Backspace in the editor).
    /// Every feature scene contains one.
    /// </summary>
    public class HubReturn : MonoBehaviour
    {
        InputAction m_Action;

        void OnEnable()
        {
            m_Action = new InputAction("Return To Hub", InputActionType.Button);
            m_Action.AddBinding("<XRController>{LeftHand}/{MenuButton}");
            m_Action.AddBinding("<Keyboard>/home");
            m_Action.AddBinding("<Keyboard>/backspace");
            m_Action.performed += OnPerformed;
            m_Action.Enable();
        }

        void OnDisable()
        {
            if (m_Action == null)
                return;
            m_Action.performed -= OnPerformed;
            m_Action.Disable();
            m_Action.Dispose();
            m_Action = null;
        }

        void OnPerformed(InputAction.CallbackContext ctx)
        {
            if (SceneManager.GetActiveScene().name != ShowcaseCatalog.HubScene)
                SceneLoader.LoadHub();
        }

        public void GoToHub() => SceneLoader.LoadHub();
        public void Reload() => SceneLoader.ReloadCurrent();
    }
}
