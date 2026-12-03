using TMPro;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

namespace XRShowcase
{
    /// <summary>Lives on the AR bounding box prefab: scales a visual + collider to the box size and labels it.</summary>
    [RequireComponent(typeof(ARBoundingBox))]
    public class BoundingBoxLabel : MonoBehaviour
    {
        public Transform visual;
        public TextMeshPro label;

        ARBoundingBox m_Box;

        void Awake() => m_Box = GetComponent<ARBoundingBox>();

        void Update()
        {
            var size = m_Box.size;
            if (visual != null)
                visual.localScale = size;
            if (label == null)
                return;
            label.transform.localPosition = Vector3.up * (size.y * 0.5f + 0.08f);
            label.text = $"{m_Box.classifications}\n<size=60%>{size.x:0.00} × {size.y:0.00} × {size.z:0.00} m</size>";
        }
    }
}
