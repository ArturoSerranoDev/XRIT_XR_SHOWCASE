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
    /// <summary>Gentle up/down floating motion.</summary>
    public class Floater : MonoBehaviour
    {
        public float amplitude = 0.05f;
        public float frequency = 0.5f;
        Vector3 m_Start;
        float m_Phase;

        void Start()
        {
            m_Start = transform.localPosition;
            m_Phase = Random.value * 10f;
        }

        void Update() => transform.localPosition = m_Start + Vector3.up * (Mathf.Sin((Time.time + m_Phase) * frequency * Mathf.PI * 2f) * amplitude);
    }
}
