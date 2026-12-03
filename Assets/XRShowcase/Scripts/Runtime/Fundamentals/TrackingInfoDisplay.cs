using System.Collections.Generic;
using System.Text;
using TMPro;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.XR;
using UnityEngine.XR.Hands;

namespace XRShowcase
{
    /// <summary>
    /// Shows live tracking data for head, controllers and hands and lets the user change the
    /// XR Origin tracking origin mode or recenter the origin on a marker.
    /// </summary>
    public class TrackingInfoDisplay : MonoBehaviour
    {
        public TMP_Text output;
        public Button floorButton;
        public Button deviceButton;
        public Button recenterButton;
        public Transform recenterTarget;

        InputAction m_LeftTracked;
        InputAction m_RightTracked;
        readonly StringBuilder m_Sb = new();
        readonly List<XRHandSubsystem> m_HandSubsystems = new();
        Transform m_Left;
        Transform m_Right;

        void OnEnable()
        {
            m_LeftTracked = new InputAction("LeftTracked", InputActionType.Button, "<XRController>{LeftHand}/isTracked");
            m_RightTracked = new InputAction("RightTracked", InputActionType.Button, "<XRController>{RightHand}/isTracked");
            m_LeftTracked.Enable();
            m_RightTracked.Enable();

            if (floorButton != null)
                floorButton.onClick.AddListener(() => SetMode(XROrigin.TrackingOriginMode.Floor));
            if (deviceButton != null)
                deviceButton.onClick.AddListener(() => SetMode(XROrigin.TrackingOriginMode.Device));
            if (recenterButton != null)
                recenterButton.onClick.AddListener(Recenter);
        }

        void OnDisable()
        {
            m_LeftTracked?.Dispose();
            m_RightTracked?.Dispose();
        }

        static void SetMode(XROrigin.TrackingOriginMode mode)
        {
            var origin = ShowcaseRig.Origin;
            if (origin != null)
                origin.RequestedTrackingOriginMode = mode;
        }

        void Recenter()
        {
            var origin = ShowcaseRig.Origin;
            if (origin == null || recenterTarget == null)
                return;
            var camHeight = origin.Camera.transform.position.y - origin.Origin.transform.position.y;
            origin.MoveCameraToWorldLocation(recenterTarget.position + Vector3.up * camHeight);
            origin.MatchOriginUpCameraForward(Vector3.up, recenterTarget.forward);
        }

        void Update()
        {
            if (output == null)
                return;
            var origin = ShowcaseRig.Origin;
            if (m_Left == null)
                m_Left = ShowcaseRig.LeftController;
            if (m_Right == null)
                m_Right = ShowcaseRig.RightController;

            m_Sb.Clear();
            m_Sb.AppendLine("<b>XR ORIGIN</b>");
            if (origin != null)
            {
                m_Sb.AppendLine($"Requested origin mode: <color=#7fd3ff>{origin.RequestedTrackingOriginMode}</color>   Current: <color=#7fd3ff>{origin.CurrentTrackingOriginMode}</color>");
                m_Sb.AppendLine($"Camera Y offset: {origin.CameraYOffset:0.00} m   Camera in origin space: {origin.CameraInOriginSpacePos.ToString("F2")}");
            }

            var display = XRGeneralSettingsHelper.ActiveDisplay();
            m_Sb.AppendLine($"Display subsystem running: {(display != null && display.running ? "<color=#8cff8c>yes</color>" : "<color=#ff8080>no (simulator / desktop)</color>")}");
            m_Sb.AppendLine();
            m_Sb.AppendLine("<b>POSES (world space)</b>");
            var head = ShowcaseRig.Head;
            if (head != null)
                m_Sb.AppendLine($"Head   pos {head.position.ToString("F2")}  rot {head.eulerAngles.ToString("F0")}");
            if (m_Left != null)
                m_Sb.AppendLine($"Left   pos {m_Left.position.ToString("F2")}  tracked: {Bool(m_LeftTracked.IsPressed())}");
            if (m_Right != null)
                m_Sb.AppendLine($"Right  pos {m_Right.position.ToString("F2")}  tracked: {Bool(m_RightTracked.IsPressed())}");

            m_Sb.AppendLine();
            m_Sb.AppendLine("<b>HANDS (XR Hands subsystem)</b>");
            SubsystemManager.GetSubsystems(m_HandSubsystems);
            if (m_HandSubsystems.Count == 0)
            {
                m_Sb.AppendLine("No hand subsystem (enable OpenXR Hand Tracking feature / use a headset)");
            }
            else
            {
                var hs = m_HandSubsystems[0];
                m_Sb.AppendLine($"Running: {Bool(hs.running)}   Left tracked: {Bool(hs.leftHand.isTracked)}   Right tracked: {Bool(hs.rightHand.isTracked)}");
                if (hs.rightHand.isTracked && hs.rightHand.GetJoint(XRHandJointID.IndexTip).TryGetPose(out var tip))
                    m_Sb.AppendLine($"Right index tip: {ShowcaseRig.TrackingToWorld(tip).position.ToString("F2")}");
            }

            output.text = m_Sb.ToString();
        }

        static string Bool(bool v) => v ? "<color=#8cff8c>yes</color>" : "<color=#ff8080>no</color>";
    }

    static class XRGeneralSettingsHelper
    {
        static readonly List<XRDisplaySubsystem> s_Displays = new();

        public static XRDisplaySubsystem ActiveDisplay()
        {
            SubsystemManager.GetSubsystems(s_Displays);
            foreach (var d in s_Displays)
            {
                if (d.running)
                    return d;
            }

            return s_Displays.Count > 0 ? s_Displays[0] : null;
        }
    }
}
