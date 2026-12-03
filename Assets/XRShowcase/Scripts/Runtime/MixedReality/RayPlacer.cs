using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace XRShowcase
{
    /// <summary>
    /// Raycasts from the right controller (or right hand aim) against physics colliders (AR planes, meshes,
    /// bounding boxes, virtual floor) when the right trigger is pressed and reports the hit pose.
    /// Optionally spawns a copy of a template object there.
    /// </summary>
    public class RayPlacer : MonoBehaviour
    {
        public GameObject template;
        public float maxDistance = 10f;
        public LayerMask layers = ~0;
        public bool alignToSurface = true;
        public int maxSpawned = 30;

        [System.Serializable]
        public class PoseEvent : UnityEvent<Pose> { }

        public PoseEvent onPlaced = new();

        InputAction m_Trigger;
        InputAction m_AimPos;
        InputAction m_AimRot;
        readonly System.Collections.Generic.Queue<GameObject> m_Spawned = new();

        void OnEnable()
        {
            m_Trigger = new InputAction("Place", InputActionType.Button);
            m_Trigger.AddBinding("<XRController>{RightHand}/{TriggerButton}");
            m_Trigger.AddBinding("<MetaAimHand>{RightHand}/indexPressed");
            m_Trigger.AddBinding("<Keyboard>/space");
            m_Trigger.performed += OnPlace;
            m_Trigger.Enable();
        }

        void OnDisable()
        {
            m_Trigger?.Dispose();
        }

        bool TryGetRay(out Ray ray)
        {
            var right = ShowcaseRig.RightController;
            if (right != null && right.gameObject.activeInHierarchy)
            {
                ray = new Ray(right.position, right.forward);
                return true;
            }

            var head = ShowcaseRig.Head;
            if (head != null)
            {
                ray = new Ray(head.position, head.forward);
                return true;
            }

            ray = default;
            return false;
        }

        void OnPlace(InputAction.CallbackContext ctx)
        {
            if (!TryGetRay(out var ray))
                return;
            if (!Physics.Raycast(ray, out var hit, maxDistance, layers, QueryTriggerInteraction.Ignore))
                return;
            if (hit.collider.GetComponentInParent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable>() != null)
                return;

            var forward = Vector3.ProjectOnPlane(ray.direction, hit.normal);
            if (forward.sqrMagnitude < 1e-4f)
                forward = Vector3.Cross(hit.normal, Vector3.right);
            var rot = alignToSurface ? Quaternion.LookRotation(-forward.normalized, hit.normal) : Quaternion.LookRotation(Vector3.ProjectOnPlane(-ray.direction, Vector3.up));
            var pose = new Pose(hit.point, rot);

            if (template != null)
            {
                var go = Instantiate(template, pose.position, pose.rotation);
                go.SetActive(true);
                m_Spawned.Enqueue(go);
                while (m_Spawned.Count > maxSpawned)
                    Destroy(m_Spawned.Dequeue());
            }

            ToneGenerator.PlayAt(hit.point, 700f, 0.15f, ToneGenerator.Wave.Pluck, 0.5f);
            Haptics.SendToHand(UnityEngine.XR.Interaction.Toolkit.Interactors.InteractorHandedness.Right, 0.4f, 0.05f);
            onPlaced.Invoke(pose);
        }
    }
}
