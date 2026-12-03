using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace XRShowcase
{
    /// <summary>
    /// Grab the brush, hold the trigger (activate) to paint 3D strokes from the tip. Strokes are parented to
    /// <see cref="artwork"/> so the whole painting can be grabbed and scaled with two hands.
    /// </summary>
    [RequireComponent(typeof(XRGrabInteractable))]
    public class PaintBrush : MonoBehaviour
    {
        public static Color currentColor = new(1f, 0.3f, 0.3f);
        public static float currentWidth = 0.012f;
        static readonly List<GameObject> s_Strokes = new();

        public Transform tip;
        public Transform artwork;
        public Material strokeMaterial;
        public Renderer tipRenderer;
        public float minPointDistance = 0.004f;

        XRGrabInteractable m_Grab;
        LineRenderer m_Current;
        readonly List<Vector3> m_Points = new();
        IXRInteractor m_Interactor;
        MaterialPropertyBlock m_Block;

        void Awake()
        {
            m_Grab = GetComponent<XRGrabInteractable>();
            m_Block = new MaterialPropertyBlock();
        }

        void OnEnable()
        {
            m_Grab.activated.AddListener(OnActivate);
            m_Grab.deactivated.AddListener(OnDeactivate);
            m_Grab.selectExited.AddListener(_ => EndStroke());
        }

        void OnDisable()
        {
            m_Grab.activated.RemoveListener(OnActivate);
            m_Grab.deactivated.RemoveListener(OnDeactivate);
        }

        void OnActivate(ActivateEventArgs args)
        {
            m_Interactor = args.interactorObject;
            BeginStroke();
        }

        void OnDeactivate(DeactivateEventArgs args) => EndStroke();

        void BeginStroke()
        {
            var go = new GameObject("Stroke");
            go.transform.SetParent(artwork, false);
            m_Current = go.AddComponent<LineRenderer>();
            m_Current.useWorldSpace = false;
            m_Current.sharedMaterial = strokeMaterial;
            m_Current.widthMultiplier = currentWidth / Mathf.Max(0.001f, artwork != null ? artwork.lossyScale.x : 1f);
            m_Current.numCapVertices = 4;
            m_Current.numCornerVertices = 2;
            m_Current.startColor = m_Current.endColor = currentColor;
            m_Current.positionCount = 0;
            m_Points.Clear();
            s_Strokes.Add(go);
        }

        void EndStroke() => m_Current = null;

        void Update()
        {
            if (tipRenderer != null)
            {
                tipRenderer.GetPropertyBlock(m_Block);
                m_Block.SetColor("_BaseColor", currentColor);
                m_Block.SetColor("_EmissionColor", currentColor * 0.5f);
                tipRenderer.SetPropertyBlock(m_Block);
            }

            if (m_Current == null || tip == null)
                return;
            var local = m_Current.transform.InverseTransformPoint(tip.position);
            if (m_Points.Count > 0 && Vector3.Distance(m_Points[^1], local) < minPointDistance / Mathf.Max(0.001f, m_Current.transform.lossyScale.x))
                return;
            m_Points.Add(local);
            m_Current.positionCount = m_Points.Count;
            m_Current.SetPosition(m_Points.Count - 1, local);
            if (m_Interactor != null && m_Points.Count % 4 == 0)
                Haptics.Send(m_Interactor, 0.08f, 0.01f);
        }

        public static void SetColor(Color c) => currentColor = c;
        public static void SetWidth01(float v) => currentWidth = Mathf.Lerp(0.003f, 0.04f, v);

        public static void Undo()
        {
            if (s_Strokes.Count == 0)
                return;
            var last = s_Strokes[^1];
            s_Strokes.RemoveAt(s_Strokes.Count - 1);
            if (last != null)
                Destroy(last);
        }

        public static void ClearAll()
        {
            foreach (var s in s_Strokes)
                if (s != null)
                    Destroy(s);
            s_Strokes.Clear();
        }
    }
}
