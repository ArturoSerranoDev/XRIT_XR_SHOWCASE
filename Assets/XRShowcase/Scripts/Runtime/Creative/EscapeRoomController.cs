using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace XRShowcase
{
    /// <summary>
    /// Puzzle state machine: the exit door unlocks once the keypad is solved, the fuse is socketed
    /// and the power lever is on. Shows progress on a sign and celebrates with confetti-like particles.
    /// </summary>
    public class EscapeRoomController : MonoBehaviour
    {
        public XRGrabInteractable door;
        public Rigidbody doorBody;
        public TMP_Text sign;
        public Lamp powerLamp;
        public ParticleSystem celebration;

        bool m_Keypad;
        bool m_Fuse;
        bool m_Lever;
        bool m_Open;
        float m_StartTime;

        void Start()
        {
            m_StartTime = Time.time;
            LockDoor(true);
            Refresh();
        }

        public void KeypadSolved()
        {
            m_Keypad = true;
            Refresh();
        }

        public void SetFuse(bool inserted)
        {
            m_Fuse = inserted;
            if (powerLamp != null)
                powerLamp.SetOn(m_Fuse && m_Lever);
            Refresh();
        }

        public void SetLever(bool on)
        {
            m_Lever = on;
            if (powerLamp != null)
                powerLamp.SetOn(m_Fuse && m_Lever);
            Refresh();
        }

        void LockDoor(bool locked)
        {
            if (door != null)
                door.enabled = !locked;
            if (doorBody != null)
                doorBody.isKinematic = locked;
        }

        void Refresh()
        {
            var ready = m_Keypad && m_Fuse && m_Lever;
            if (ready && !m_Open)
            {
                m_Open = true;
                LockDoor(false);
                if (doorBody != null)
                    doorBody.AddRelativeTorque(Vector3.up * -2f, ForceMode.VelocityChange);
                if (celebration != null)
                    celebration.Play();
                ToneGenerator.PlayAt(transform.position, 523f, 0.3f, ToneGenerator.Wave.Pluck);
                ToneGenerator.PlayAt(transform.position, 784f, 0.6f, ToneGenerator.Wave.Pluck);
            }

            if (sign == null)
                return;
            string Check(bool v) => v ? "<color=#8cff8c>[x]</color>" : "<color=#ff8080>[ ]</color>";
            sign.text = m_Open
                ? $"<color=#8cff8c>DOOR UNLOCKED!</color>\n<size=60%>Escaped in {Time.time - m_StartTime:0}s</size>"
                : $"EXIT LOCKED\n<size=55%>{Check(m_Keypad)} Keypad code   {Check(m_Fuse)} Fuse   {Check(m_Lever)} Power lever</size>";
        }
    }
}
