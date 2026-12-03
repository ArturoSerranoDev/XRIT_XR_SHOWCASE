using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace XRShowcase
{
    /// <summary>
    /// A target that scores when hit by a <see cref="Projectile"/> or by any fast-moving rigidbody (thrown objects),
    /// then pops, moves (optionally) and respawns.
    /// </summary>
    public class ShootingTarget : MonoBehaviour
    {
        public int points = 10;
        public float respawnDelay = 1.5f;
        public float minImpactSpeed = 2f;
        public bool moveSideways;
        public float moveAmplitude = 1.5f;
        public float moveSpeed = 0.6f;

        public UnityEvent<int> onHit = new();

        Vector3 m_Start;
        bool m_Down;
        float m_Phase;

        void Start()
        {
            m_Start = transform.position;
            m_Phase = Random.value * 10f;
        }

        void Update()
        {
            if (moveSideways && !m_Down)
                transform.position = m_Start + transform.right * (Mathf.Sin((Time.time + m_Phase) * moveSpeed) * moveAmplitude);
        }

        void OnCollisionEnter(Collision collision)
        {
            if (m_Down)
                return;
            var isProjectile = collision.collider.GetComponentInParent<Projectile>() != null;
            if (!isProjectile && collision.relativeVelocity.magnitude < minImpactSpeed)
                return;
            if (isProjectile)
                Destroy(collision.collider.gameObject);
            Hit();
        }

        public void Hit()
        {
            ScoreKeeper.Add(points);
            onHit.Invoke(points);
            ToneGenerator.PlayAt(transform.position, 990f, 0.25f, ToneGenerator.Wave.Pluck, 0.7f);
            StartCoroutine(PopAndRespawn());
        }

        IEnumerator PopAndRespawn()
        {
            m_Down = true;
            var scale = transform.localScale;
            for (var t = 0f; t < 0.15f; t += Time.deltaTime)
            {
                transform.localScale = scale * (1f - t / 0.15f);
                yield return null;
            }

            transform.localScale = Vector3.zero;
            yield return new WaitForSeconds(respawnDelay);
            for (var t = 0f; t < 0.2f; t += Time.deltaTime)
            {
                transform.localScale = scale * (t / 0.2f);
                yield return null;
            }

            transform.localScale = scale;
            m_Down = false;
        }
    }
}
