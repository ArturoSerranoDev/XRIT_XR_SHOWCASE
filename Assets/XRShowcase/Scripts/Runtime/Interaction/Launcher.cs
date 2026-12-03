using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace XRShowcase
{
    /// <summary>
    /// Fires a projectile when the held grab interactable is activated (trigger).
    /// Demonstrates the activate event + haptics + audio feedback.
    /// </summary>
    [RequireComponent(typeof(XRGrabInteractable))]
    public class Launcher : MonoBehaviour
    {
        public Transform muzzle;
        public float speed = 18f;
        public float projectileScale = 0.05f;
        public Color projectileColor = new(1f, 0.5f, 0.1f);
        public Material projectileMaterial;
        public float cooldown = 0.15f;
        public bool automatic;

        XRGrabInteractable m_Grab;
        float m_Next;
        bool m_Held;
        UnityEngine.XR.Interaction.Toolkit.Interactors.IXRInteractor m_Interactor;

        void Awake() => m_Grab = GetComponent<XRGrabInteractable>();

        void OnEnable()
        {
            m_Grab.activated.AddListener(OnActivated);
            m_Grab.deactivated.AddListener(OnDeactivated);
        }

        void OnDisable()
        {
            m_Grab.activated.RemoveListener(OnActivated);
            m_Grab.deactivated.RemoveListener(OnDeactivated);
        }

        void OnActivated(ActivateEventArgs args)
        {
            m_Held = true;
            m_Interactor = args.interactorObject;
            Fire();
        }

        void OnDeactivated(DeactivateEventArgs args) => m_Held = false;

        void Update()
        {
            if (automatic && m_Held && m_Grab.isSelected)
                Fire();
        }

        public void Fire()
        {
            if (Time.time < m_Next)
                return;
            m_Next = Time.time + cooldown;
            var origin = muzzle != null ? muzzle : transform;
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = "Projectile";
            go.transform.SetPositionAndRotation(origin.position, origin.rotation);
            go.transform.localScale = Vector3.one * projectileScale;
            var r = go.GetComponent<Renderer>();
            if (projectileMaterial != null)
                r.sharedMaterial = projectileMaterial;
            var block = new MaterialPropertyBlock();
            block.SetColor("_BaseColor", projectileColor);
            block.SetColor("_EmissionColor", projectileColor * 2f);
            r.SetPropertyBlock(block);
            var rb = go.AddComponent<Rigidbody>();
            rb.useGravity = false;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            rb.linearVelocity = origin.forward * speed;
            go.AddComponent<Projectile>();
            var trail = go.AddComponent<TrailRenderer>();
            trail.time = 0.12f;
            trail.startWidth = projectileScale * 0.8f;
            trail.endWidth = 0f;
            if (projectileMaterial != null)
                trail.sharedMaterial = projectileMaterial;

            if (m_Interactor != null)
                Haptics.Send(m_Interactor, 0.7f, 0.06f);
            ToneGenerator.PlayAt(origin.position, 520f, 0.15f, ToneGenerator.Wave.Blip, 0.4f);
        }
    }
}
