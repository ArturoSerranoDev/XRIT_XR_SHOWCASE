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
    /// <summary>Teleports objects back to their start pose if they fall too far or get lost.</summary>
    public class ResetIfFallen : MonoBehaviour
    {
        public float minY = -3f;
        public float maxDistance = 60f;

        Vector3 m_StartPos;
        Quaternion m_StartRot;
        Rigidbody m_Body;

        void Awake()
        {
            m_StartPos = transform.position;
            m_StartRot = transform.rotation;
            m_Body = GetComponent<Rigidbody>();
        }

        void Update()
        {
            if (transform.position.y < minY || (transform.position - m_StartPos).sqrMagnitude > maxDistance * maxDistance)
                ResetPose();
        }

        public void ResetPose()
        {
            if (m_Body != null && !m_Body.isKinematic)
            {
                m_Body.linearVelocity = Vector3.zero;
                m_Body.angularVelocity = Vector3.zero;
            }

            transform.SetPositionAndRotation(m_StartPos, m_StartRot);
        }
    }
}
