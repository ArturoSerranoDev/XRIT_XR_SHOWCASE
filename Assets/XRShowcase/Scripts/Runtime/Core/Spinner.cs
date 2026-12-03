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
    /// <summary>Simple constant rotation, used for decoration and to show UI-driven values.</summary>
    public class Spinner : MonoBehaviour
    {
        public Vector3 axis = Vector3.up;
        public float degreesPerSecond = 30f;

        void Update() => transform.Rotate(axis, degreesPerSecond * Time.deltaTime, Space.Self);

        public void SetSpeed(float value) => degreesPerSecond = value;
    }
}
