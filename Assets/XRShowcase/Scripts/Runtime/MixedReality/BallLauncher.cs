using UnityEngine;
using UnityEngine.InputSystem;

namespace XRShowcase
{
    /// <summary>Press the right primary button (A) to launch bouncy balls from the right controller.</summary>
    public class BallLauncher : MonoBehaviour
    {
        public Material ballMaterial;
        public PhysicsMaterial bouncy;
        public float speed = 6f;
        public float radius = 0.06f;
        public int maxBalls = 40;

        InputAction m_Fire;
        readonly System.Collections.Generic.Queue<GameObject> m_Balls = new();

        void OnEnable()
        {
            m_Fire = new InputAction("Launch Ball", InputActionType.Button);
            m_Fire.AddBinding("<XRController>{RightHand}/{PrimaryButton}");
            m_Fire.AddBinding("<Keyboard>/b");
            m_Fire.performed += _ => Launch();
            m_Fire.Enable();
        }

        void OnDisable() => m_Fire?.Dispose();

        public void Launch()
        {
            var t = ShowcaseRig.RightController;
            if (t == null || !t.gameObject.activeInHierarchy)
                t = ShowcaseRig.Head;
            if (t == null)
                return;
            var ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            ball.name = "Ball";
            ball.transform.position = t.position + t.forward * 0.1f;
            ball.transform.localScale = Vector3.one * radius * 2f;
            var r = ball.GetComponent<Renderer>();
            if (ballMaterial != null)
                r.sharedMaterial = ballMaterial;
            var block = new MaterialPropertyBlock();
            block.SetColor("_BaseColor", Color.HSVToRGB(Random.value, 0.75f, 1f));
            r.SetPropertyBlock(block);
            if (bouncy != null)
                ball.GetComponent<Collider>().sharedMaterial = bouncy;
            var rb = ball.AddComponent<Rigidbody>();
            rb.mass = 0.2f;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            rb.linearVelocity = t.forward * speed;
            ball.AddComponent<BounceSound>();
            m_Balls.Enqueue(ball);
            while (m_Balls.Count > maxBalls)
                Destroy(m_Balls.Dequeue());
            Haptics.SendToHand(UnityEngine.XR.Interaction.Toolkit.Interactors.InteractorHandedness.Right, 0.3f, 0.04f);
        }
    }
}
