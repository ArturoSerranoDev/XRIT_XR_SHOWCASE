using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Locomotion;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Comfort;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Gravity;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Jump;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Movement;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Turning;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

namespace XRShowcase
{
    /// <summary>
    /// Runtime locomotion settings for the Starter Assets rig. Any UI reference may be null; only the
    /// assigned controls are wired. Also applies initial values so each scene can choose its own defaults.
    /// </summary>
    public class LocomotionPanel : MonoBehaviour
    {
        [Header("UI (optional)")]
        public Toggle smoothMoveToggle;
        public Toggle smoothTurnToggle;
        public Toggle vignetteToggle;
        public Toggle grabMoveToggle;
        public Toggle grabScaleToggle;
        public Toggle gravityToggle;
        public Slider moveSpeedSlider;
        public Slider turnSpeedSlider;
        public Slider jumpHeightSlider;

        [Header("Initial state")]
        public bool smoothMove = true;
        public bool smoothTurn;
        public bool vignette;
        public bool grabMove;
        public bool grabScale;
        public bool teleport = true;
        public bool useGravity = true;
        public bool jump = true;
        public float moveSpeed = 2.5f;

        ControllerInputActionManager[] m_Managers;
        TunnelingVignetteController m_Vignette;
        GameObject m_GrabMoveRoot;
        GameObject m_TeleportRoot;
        GameObject m_JumpRoot;

        void Start()
        {
            m_Managers = FindObjectsByType<ControllerInputActionManager>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            m_Vignette = FindAnyObjectByType<TunnelingVignetteController>(FindObjectsInactive.Include);
            m_GrabMoveRoot = ShowcaseRig.FindInRig("Grab Move")?.gameObject;
            m_TeleportRoot = ShowcaseRig.FindInRig("Teleportation")?.gameObject;
            m_JumpRoot = ShowcaseRig.FindInRig("Jump")?.gameObject;

            SetSmoothMove(smoothMove);
            SetSmoothTurn(smoothTurn);
            SetVignette(vignette);
            SetGrabMove(grabMove);
            SetGrabScale(grabScale);
            SetGravity(useGravity);
            SetMoveSpeed(moveSpeed);
            if (m_TeleportRoot != null)
                m_TeleportRoot.SetActive(teleport);
            if (m_JumpRoot != null)
                m_JumpRoot.SetActive(jump);

            Bind(smoothMoveToggle, smoothMove, SetSmoothMove);
            Bind(smoothTurnToggle, smoothTurn, SetSmoothTurn);
            Bind(vignetteToggle, vignette, SetVignette);
            Bind(grabMoveToggle, grabMove, SetGrabMove);
            Bind(grabScaleToggle, grabScale, SetGrabScale);
            Bind(gravityToggle, useGravity, SetGravity);
            if (moveSpeedSlider != null)
            {
                moveSpeedSlider.SetValueWithoutNotify(moveSpeed);
                moveSpeedSlider.onValueChanged.AddListener(SetMoveSpeed);
            }

            if (turnSpeedSlider != null)
                turnSpeedSlider.onValueChanged.AddListener(SetTurnSpeed);
            if (jumpHeightSlider != null)
                jumpHeightSlider.onValueChanged.AddListener(SetJumpHeight);
        }

        static void Bind(Toggle t, bool value, UnityEngine.Events.UnityAction<bool> action)
        {
            if (t == null)
                return;
            t.SetIsOnWithoutNotify(value);
            t.onValueChanged.AddListener(action);
        }

        public void SetSmoothMove(bool on)
        {
            foreach (var m in m_Managers)
                m.smoothMotionEnabled = on;
        }

        public void SetSmoothTurn(bool on)
        {
            foreach (var m in m_Managers)
                m.smoothTurnEnabled = on;
        }

        public void SetVignette(bool on)
        {
            if (m_Vignette == null)
                return;
            m_Vignette.gameObject.SetActive(on);
            if (on)
                VignetteAutoSetup.RegisterAll(m_Vignette);
        }

        public void SetGrabMove(bool on)
        {
            if (m_GrabMoveRoot != null)
                m_GrabMoveRoot.SetActive(on);
        }

        public void SetGrabScale(bool on)
        {
            foreach (var p in FindObjectsByType<TwoHandedGrabMoveProvider>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                p.enableScaling = on;
        }

        public void SetGravity(bool on)
        {
            foreach (var g in FindObjectsByType<GravityProvider>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                g.useGravity = on;
        }

        public void SetMoveSpeed(float speed)
        {
            foreach (var p in FindObjectsByType<ContinuousMoveProvider>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                p.moveSpeed = speed;
        }

        public void SetTurnSpeed(float speed)
        {
            foreach (var p in FindObjectsByType<ContinuousTurnProvider>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                p.turnSpeed = speed;
        }

        public void SetJumpHeight(float height)
        {
            foreach (var p in FindObjectsByType<JumpProvider>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                p.jumpHeight = height;
        }
    }
}
