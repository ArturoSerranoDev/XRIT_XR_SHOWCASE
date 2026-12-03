using System.Collections.Generic;
using TMPro;
using Unity.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR;
using UnityEngine.XR.OpenXR;
using UnityEngine.XR.OpenXR.Features.Meta;

namespace XRShowcase
{
    /// <summary>
    /// Display & performance controls: refresh rate (Meta display utilities), foveated rendering level,
    /// eye texture resolution scale, boundary visibility (Meta boundary visibility, passthrough only) and a frame timer.
    /// </summary>
    public class DisplaySettingsPanel : MonoBehaviour
    {
        public TMP_Text status;
        public RectTransform refreshRateButtons;
        public Slider foveationSlider;
        public Slider resolutionSlider;
        public Toggle boundaryToggle;

        readonly List<XRDisplaySubsystem> m_Displays = new();
        float m_FrameAvg = 1f / 72f;
        string m_Info = string.Empty;

        XRDisplaySubsystem Display
        {
            get
            {
                SubsystemManager.GetSubsystems(m_Displays);
                foreach (var d in m_Displays)
                    if (d.running)
                        return d;
                return null;
            }
        }

        void Start()
        {
            BuildRefreshButtons();
            if (foveationSlider != null)
            {
                foveationSlider.onValueChanged.AddListener(v =>
                {
                    var d = Display;
                    if (d == null)
                        return;
                    d.foveatedRenderingFlags = XRDisplaySubsystem.FoveatedRenderingFlags.GazeAllowed;
                    d.foveatedRenderingLevel = v;
                });
            }

            if (resolutionSlider != null)
                resolutionSlider.onValueChanged.AddListener(v => XRSettings.eyeTextureResolutionScale = v);

            if (boundaryToggle != null)
                boundaryToggle.onValueChanged.AddListener(SetBoundarySuppressed);
        }

        void BuildRefreshButtons()
        {
            if (refreshRateButtons == null)
                return;
            var rates = new List<float>();
            var d = Display;
            if (d != null && OpenXRUtilsEnabled<DisplayUtilitiesFeature>() && d.TryGetSupportedDisplayRefreshRates(Allocator.Temp, out var native))
            {
                foreach (var r in native)
                    rates.Add(r);
                native.Dispose();
            }

            if (rates.Count == 0)
            {
                rates.AddRange(new[] { 72f, 90f, 120f });
                m_Info = "<color=#ffb347>Refresh rates are examples (no XR display running).</color>";
            }

            foreach (var rate in rates)
            {
                var r = rate;
                UIFactory.CreateButton(refreshRateButtons, $"{r:0} Hz", 60f, null, () =>
                {
                    var disp = Display;
                    var ok = disp != null && OpenXRUtilsEnabled<DisplayUtilitiesFeature>() && disp.TryRequestDisplayRefreshRate(r);
                    m_Info = ok ? $"Requested {r:0} Hz" : $"<color=#ff8080>Could not request {r:0} Hz here</color>";
                }, 26f);
            }
        }

        static bool OpenXRUtilsEnabled<T>() where T : UnityEngine.XR.OpenXR.Features.OpenXRFeature
        {
            var settings = OpenXRSettings.Instance;
            if (settings == null)
                return false;
            var f = settings.GetFeature<T>();
            return f != null && f.enabled;
        }

        void SetBoundarySuppressed(bool suppressed)
        {
            var feature = OpenXRSettings.Instance != null ? OpenXRSettings.Instance.GetFeature<BoundaryVisibilityFeature>() : null;
            if (feature == null || !feature.enabled)
            {
                m_Info = "<color=#ff8080>Boundary Visibility feature not enabled.</color>";
                return;
            }

            var result = feature.TryRequestBoundaryVisibility(suppressed ? XrBoundaryVisibility.VisibilitySuppressed : XrBoundaryVisibility.VisibilityNotSuppressed);
            m_Info = $"Boundary visibility request: {result} (only allowed while passthrough is visible)";
        }

        void Update()
        {
            m_FrameAvg = Mathf.Lerp(m_FrameAvg, Time.unscaledDeltaTime, 0.05f);
            if (status == null)
                return;
            var d = Display;
            var hz = d != null && d.TryGetDisplayRefreshRate(out var rate) ? $"{rate:0.#} Hz" : "n/a";
            status.text =
                $"Frame time: <b>{m_FrameAvg * 1000f:0.0} ms</b>  ({1f / m_FrameAvg:0} fps)\n" +
                $"Display refresh: {hz}\n" +
                $"Foveation level: {(d != null ? d.foveatedRenderingLevel.ToString("0.00") : "n/a")}\n" +
                $"Eye texture scale: {XRSettings.eyeTextureResolutionScale:0.00}  ({XRSettings.eyeTextureWidth}×{XRSettings.eyeTextureHeight})\n" +
                $"Render mode: {XRSettings.stereoRenderingMode}\n{m_Info}";
        }
    }
}
