using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace XRShowcase
{
    /// <summary>
    /// Generic status + toggles for the AR managers present in the scene (planes, boxes, meshes, occlusion).
    /// Shows counts of tracked trackables and lets the user hide/show visualisations or disable occlusion.
    /// </summary>
    public class SceneUnderstandingPanel : MonoBehaviour
    {
        public TMP_Text status;
        public Toggle visualsToggle;
        public Toggle occlusionToggle;

        ARSession m_Session;
        ARPlaneManager m_Planes;
        ARBoundingBoxManager m_Boxes;
        ARMeshManager m_Meshes;
        AROcclusionManager m_Occlusion;
        ARAnchorManager m_Anchors;
        bool m_Visuals = true;

        void Start()
        {
            m_Session = FindAnyObjectByType<ARSession>();
            m_Planes = FindAnyObjectByType<ARPlaneManager>();
            m_Boxes = FindAnyObjectByType<ARBoundingBoxManager>();
            m_Meshes = FindAnyObjectByType<ARMeshManager>();
            m_Occlusion = FindAnyObjectByType<AROcclusionManager>();
            m_Anchors = FindAnyObjectByType<ARAnchorManager>();
            visualsToggle?.onValueChanged.AddListener(SetVisuals);
            occlusionToggle?.onValueChanged.AddListener(SetOcclusion);
        }

        public void SetVisuals(bool on)
        {
            m_Visuals = on;
            ApplyVisuals();
        }

        void ApplyVisuals()
        {
            if (m_Planes != null)
                foreach (var p in m_Planes.trackables)
                    SetRenderers(p.gameObject, m_Visuals);
            if (m_Boxes != null)
                foreach (var b in m_Boxes.trackables)
                    SetRenderers(b.gameObject, m_Visuals);
            if (m_Meshes != null)
                foreach (var m in m_Meshes.meshes)
                    if (m != null && m.TryGetComponent<MeshRenderer>(out var r))
                        r.enabled = m_Visuals;
        }

        static void SetRenderers(GameObject go, bool on)
        {
            foreach (var r in go.GetComponentsInChildren<Renderer>())
                r.enabled = on;
        }

        public void SetOcclusion(bool on)
        {
            if (m_Occlusion == null)
                return;
            m_Occlusion.requestedEnvironmentDepthMode = on ? EnvironmentDepthMode.Fastest : EnvironmentDepthMode.Disabled;
            var shaderOcclusion = m_Occlusion.GetComponent<ARShaderOcclusion>();
            if (shaderOcclusion != null)
                shaderOcclusion.enabled = on;
        }

        void Update()
        {
            if (!m_Visuals)
                ApplyVisuals();
            if (status == null)
                return;
            var s = $"AR Session state: <color=#7fd3ff>{ARSession.state}</color>\n";
            if (ARSession.state == ARSessionState.Unsupported || ARSession.state == ARSessionState.None)
                s += "<color=#ff8080>AR not available here. Build to a Meta Quest 3/3S/Pro with the OpenXR Meta features enabled.</color>\n";
            if (m_Planes != null)
                s += $"Planes: {m_Planes.trackables.count}\n";
            if (m_Boxes != null)
                s += $"Bounding boxes: {m_Boxes.trackables.count}\n";
            if (m_Meshes != null)
                s += $"Meshes: {(m_Meshes.meshes != null ? m_Meshes.meshes.Count : 0)}\n";
            if (m_Anchors != null)
                s += $"Anchors: {m_Anchors.trackables.count}\n";
            if (m_Occlusion != null)
                s += $"Environment depth: {m_Occlusion.currentEnvironmentDepthMode}\n";
            status.text = s;
        }
    }
}
