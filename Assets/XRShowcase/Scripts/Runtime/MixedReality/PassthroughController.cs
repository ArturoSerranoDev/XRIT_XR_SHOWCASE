using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;

namespace XRShowcase
{
    /// <summary>
    /// Switches between full VR and passthrough MR. On Meta Quest (OpenXR Meta "Camera (Passthrough)" feature)
    /// passthrough shows wherever the camera clears to a transparent colour while the AR Camera Manager is enabled.
    /// Press the right secondary button (B) or use the UI toggle.
    /// </summary>
    public class PassthroughController : MonoBehaviour
    {
        public bool startInPassthrough = true;
        [Tooltip("Virtual environment hidden while passthrough is on.")]
        public GameObject virtualEnvironment;
        public Toggle passthroughToggle;
        public Toggle environmentToggle;
        public Color vrBackground = new(0.12f, 0.14f, 0.2f, 1f);

        Camera m_Camera;
        ARCameraManager m_CameraManager;
        InputAction m_Toggle;
        bool m_Passthrough;

        public bool isPassthrough => m_Passthrough;

        void Start()
        {
            m_Camera = Camera.main;
            if (m_Camera != null)
                m_CameraManager = m_Camera.GetComponent<ARCameraManager>();
            SetPassthrough(startInPassthrough);

            if (passthroughToggle != null)
            {
                passthroughToggle.SetIsOnWithoutNotify(startInPassthrough);
                passthroughToggle.onValueChanged.AddListener(SetPassthrough);
            }

            if (environmentToggle != null && virtualEnvironment != null)
            {
                environmentToggle.SetIsOnWithoutNotify(virtualEnvironment.activeSelf);
                environmentToggle.onValueChanged.AddListener(virtualEnvironment.SetActive);
            }
        }

        void OnEnable()
        {
            m_Toggle = new InputAction("Toggle Passthrough", InputActionType.Button, "<XRController>{RightHand}/{SecondaryButton}");
            m_Toggle.AddBinding("<Keyboard>/p");
            m_Toggle.performed += _ =>
            {
                SetPassthrough(!m_Passthrough);
                if (passthroughToggle != null)
                    passthroughToggle.SetIsOnWithoutNotify(m_Passthrough);
            };
            m_Toggle.Enable();
        }

        void OnDisable() => m_Toggle?.Dispose();

        public void SetPassthrough(bool on)
        {
            m_Passthrough = on;
            if (m_Camera != null)
            {
                m_Camera.clearFlags = CameraClearFlags.SolidColor;
                m_Camera.backgroundColor = on ? new Color(0f, 0f, 0f, 0f) : vrBackground;
            }

            if (m_CameraManager != null)
                m_CameraManager.enabled = on;
            if (virtualEnvironment != null)
            {
                virtualEnvironment.SetActive(!on);
                if (environmentToggle != null)
                    environmentToggle.SetIsOnWithoutNotify(!on);
            }
        }
    }
}
