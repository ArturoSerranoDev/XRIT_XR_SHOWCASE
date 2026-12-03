using TMPro;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace XRShowcase
{
    /// <summary>Lives on the AR plane prefab: tints the plane and shows its semantic classification(s).</summary>
    [RequireComponent(typeof(ARPlane))]
    public class PlaneClassificationLabel : MonoBehaviour
    {
        public TextMeshPro label;
        public Renderer planeRenderer;

        ARPlane m_Plane;
        MaterialPropertyBlock m_Block;
        PlaneClassifications m_Last;
        bool m_First = true;

        void Awake()
        {
            m_Plane = GetComponent<ARPlane>();
            m_Block = new MaterialPropertyBlock();
            if (planeRenderer == null)
                planeRenderer = GetComponent<Renderer>();
        }

        void Update()
        {
            var c = m_Plane.classifications;
            if (label != null)
            {
                label.transform.position = m_Plane.center + Vector3.up * 0.05f;
                var size = m_Plane.size;
                label.text = $"{(c == PlaneClassifications.None ? "Unclassified" : c.ToString())}\n<size=60%>{size.x:0.0} × {size.y:0.0} m | {m_Plane.alignment}</size>";
            }

            if ((!m_First && c == m_Last) || planeRenderer == null)
                return;
            m_Last = c;
            m_First = false;
            planeRenderer.GetPropertyBlock(m_Block);
            m_Block.SetColor("_BaseColor", ColorFor(c));
            planeRenderer.SetPropertyBlock(m_Block);
        }

        public static Color ColorFor(PlaneClassifications c)
        {
            if ((c & PlaneClassifications.Floor) != 0) return new Color(0.2f, 0.8f, 0.4f, 0.35f);
            if ((c & PlaneClassifications.WallFace) != 0) return new Color(0.3f, 0.5f, 1f, 0.3f);
            if ((c & PlaneClassifications.Ceiling) != 0) return new Color(0.7f, 0.7f, 0.7f, 0.25f);
            if ((c & PlaneClassifications.Table) != 0) return new Color(1f, 0.7f, 0.2f, 0.4f);
            if ((c & PlaneClassifications.Seat) != 0) return new Color(1f, 0.4f, 0.6f, 0.4f);
            if ((c & PlaneClassifications.DoorFrame) != 0 || (c & PlaneClassifications.WindowFrame) != 0) return new Color(0.6f, 0.3f, 1f, 0.4f);
            return new Color(1f, 1f, 1f, 0.25f);
        }
    }
}
