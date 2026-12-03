using UnityEngine;

namespace XRShowcase
{
    /// <summary>Self-destroying projectile. Targets detect it by component.</summary>
    public class Projectile : MonoBehaviour
    {
        public float lifetime = 4f;

        void Start() => Destroy(gameObject, lifetime);

        void OnCollisionEnter(Collision collision)
        {
            if (collision.collider.GetComponentInParent<ShootingTarget>() == null)
                Destroy(gameObject, 0.05f);
        }
    }
}
