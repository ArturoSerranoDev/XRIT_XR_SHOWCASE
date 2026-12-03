using System.Collections.Generic;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics;

namespace XRShowcase
{
    /// <summary>Rotates the object so it always faces the main camera (yaw only by default).</summary>
    public class FaceCamera : MonoBehaviour
    {
        public bool yawOnly = true;
        public bool flip = true;

        void LateUpdate()
        {
            var cam = Camera.main;
            if (cam == null)
                return;
            var dir = transform.position - cam.transform.position;
            if (yawOnly)
                dir.y = 0f;
            if (dir.sqrMagnitude < 1e-6f)
                return;
            transform.rotation = Quaternion.LookRotation(flip ? dir : -dir, Vector3.up);
        }
    }
}
