using UnityEngine;
using UnityEngine.XR.Hands;

namespace XRShowcase
{
    /// <summary>
    /// Gesture-driven spells built on <see cref="HandPoseDetector"/>:
    /// open palm up = summon an orb above the palm, then turn the palm forward = launch it;
    /// fist = raise a shield in front of that hand; pinch = pull the closest "Magnetic" rigidbody.
    /// </summary>
    public class HandMagic : MonoBehaviour
    {
        public Material orbMaterial;
        public Material shieldMaterial;
        public float launchSpeed = 9f;
        public float pullForce = 6f;

        class HandState
        {
            public GameObject orb;
            public GameObject shield;
            public float orbGrow;
        }

        readonly HandState m_Left = new();
        readonly HandState m_Right = new();

        void Update()
        {
            var d = HandPoseDetector.instance;
            if (d == null)
                return;
            Process(d, Handedness.Left, m_Left);
            Process(d, Handedness.Right, m_Right);
        }

        void Process(HandPoseDetector d, Handedness hand, HandState s)
        {
            if (!d.IsTracked(hand))
            {
                if (s.orb != null)
                    Destroy(s.orb);
                if (s.shield != null)
                    s.shield.SetActive(false);
                return;
            }

            var palm = d.Palm(hand);
            var palmNormal = palm.rotation * Vector3.down;

            // Summon / hold orb.
            if (d.Has(hand, HandGesture.OpenPalm) && d.Has(hand, HandGesture.PalmUp))
            {
                if (s.orb == null)
                {
                    s.orb = CreateOrb();
                    s.orbGrow = 0f;
                    ToneGenerator.PlayAt(palm.position, 300f, 0.6f, ToneGenerator.Wave.Sine, 0.5f);
                }

                s.orbGrow = Mathf.Min(1f, s.orbGrow + Time.deltaTime * 1.5f);
                s.orb.transform.position = palm.position + palmNormal * 0.12f;
                s.orb.transform.localScale = Vector3.one * Mathf.Lerp(0.02f, 0.14f, s.orbGrow);
                Haptics.SendToHand(hand == Handedness.Left ? UnityEngine.XR.Interaction.Toolkit.Interactors.InteractorHandedness.Left : UnityEngine.XR.Interaction.Toolkit.Interactors.InteractorHandedness.Right, 0.05f, 0.02f);
            }
            else if (s.orb != null)
            {
                // Launch when the palm turns forward, otherwise fizzle.
                if (d.Has(hand, HandGesture.PalmForward) && s.orbGrow > 0.5f)
                    Launch(s.orb, palmNormal);
                else
                    Destroy(s.orb);
                s.orb = null;
            }

            // Shield.
            var fist = d.Has(hand, HandGesture.Fist);
            if (fist && s.shield == null)
                s.shield = CreateShield();
            if (s.shield != null)
            {
                s.shield.SetActive(fist);
                if (fist)
                {
                    var head = ShowcaseRig.Head;
                    var fwd = head != null ? head.forward : Vector3.forward;
                    s.shield.transform.SetPositionAndRotation(palm.position + fwd * 0.15f, Quaternion.LookRotation(fwd));
                }
            }

            // Telekinesis pull.
            if (d.Has(hand, HandGesture.Pinch) && d.Has(hand, HandGesture.PalmForward) == false)
            {
                var tip = d.IndexTip(hand);
                var head = ShowcaseRig.Head;
                var dir = head != null ? (tip.position - head.position).normalized : Vector3.forward;
                if (Physics.SphereCast(tip.position, 0.15f, dir, out var hit, 10f) && hit.rigidbody != null && hit.collider.name.StartsWith("Magnetic"))
                    hit.rigidbody.AddForce((tip.position - hit.rigidbody.position).normalized * pullForce, ForceMode.Acceleration);
            }
        }

        GameObject CreateOrb()
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = "Fire Orb";
            Destroy(go.GetComponent<Collider>());
            if (orbMaterial != null)
                go.GetComponent<Renderer>().sharedMaterial = orbMaterial;
            var light = go.AddComponent<Light>();
            light.color = new Color(1f, 0.5f, 0.15f);
            light.range = 2f;
            light.intensity = 2f;
            return go;
        }

        void Launch(GameObject orb, Vector3 direction)
        {
            orb.AddComponent<SphereCollider>();
            var rb = orb.AddComponent<Rigidbody>();
            rb.useGravity = false;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            rb.linearVelocity = direction.normalized * launchSpeed;
            orb.AddComponent<Projectile>();
            ToneGenerator.PlayAt(orb.transform.position, 180f, 0.5f, ToneGenerator.Wave.Noise, 0.6f);
        }

        GameObject CreateShield()
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = "Shield";
            go.transform.localScale = new Vector3(0.45f, 0.005f, 0.45f);
            var child = go.transform;
            child.rotation = Quaternion.Euler(90f, 0f, 0f);
            if (shieldMaterial != null)
                go.GetComponent<Renderer>().sharedMaterial = shieldMaterial;
            var holder = new GameObject("Shield Holder");
            go.transform.SetParent(holder.transform, false);
            go.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            return holder;
        }
    }
}
