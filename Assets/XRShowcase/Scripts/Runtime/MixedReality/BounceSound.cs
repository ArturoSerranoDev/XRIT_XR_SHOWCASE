using UnityEngine;

namespace XRShowcase
{
    /// <summary>Plays a short tone on impacts, pitched by impact speed.</summary>
    public class BounceSound : MonoBehaviour
    {
        public float minSpeed = 0.6f;
        float m_Next;

        void OnCollisionEnter(Collision c)
        {
            var v = c.relativeVelocity.magnitude;
            if (v < minSpeed || Time.time < m_Next)
                return;
            m_Next = Time.time + 0.08f;
            ToneGenerator.PlayAt(transform.position, 200f + v * 60f, 0.12f, ToneGenerator.Wave.Drum, Mathf.Clamp01(v / 6f));
        }
    }
}
