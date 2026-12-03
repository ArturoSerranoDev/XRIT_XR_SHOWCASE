using UnityEngine;
using UnityEngine.XR.Hands;

namespace XRShowcase
{
    /// <summary>Lights up a renderer while a given gesture is held by the given hand (or either hand).</summary>
    public class GestureIndicator : MonoBehaviour
    {
        public HandGesture gesture = HandGesture.Pinch;
        public bool eitherHand = true;
        public Handedness hand = Handedness.Right;
        public Renderer target;
        public Color offColor = new(0.25f, 0.25f, 0.3f);
        public Color onColor = new(0.3f, 1f, 0.5f);

        MaterialPropertyBlock m_Block;
        bool m_Last;
        Vector3 m_BaseScale;

        void Awake()
        {
            m_Block = new MaterialPropertyBlock();
            m_BaseScale = transform.localScale;
            if (target == null)
                target = GetComponent<Renderer>();
            Apply(false);
        }

        void Update()
        {
            var d = HandPoseDetector.instance;
            if (d == null)
                return;
            var on = eitherHand ? d.Has(Handedness.Left, gesture) || d.Has(Handedness.Right, gesture) : d.Has(hand, gesture);
            if (on == m_Last)
                return;
            m_Last = on;
            Apply(on);
            if (on)
                ToneGenerator.PlayAt(transform.position, 600f + (int)gesture % 7 * 80f, 0.15f, ToneGenerator.Wave.Pluck, 0.4f);
        }

        void Apply(bool on)
        {
            if (target == null)
                return;
            target.GetPropertyBlock(m_Block);
            m_Block.SetColor("_BaseColor", on ? onColor : offColor);
            m_Block.SetColor("_EmissionColor", on ? onColor : Color.black);
            target.SetPropertyBlock(m_Block);
            transform.localScale = m_BaseScale * (on ? 1.15f : 1f);
        }
    }
}
