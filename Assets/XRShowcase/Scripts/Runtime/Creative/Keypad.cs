using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace XRShowcase
{
    /// <summary>A code keypad made of <see cref="PokeButton"/>s. Digits are wired by the builder (Press(string)).</summary>
    public class Keypad : MonoBehaviour
    {
        public string code = "4721";
        public TMP_Text display;
        public UnityEvent onCorrect = new();
        public UnityEvent onWrong = new();

        string m_Entry = string.Empty;
        bool m_Solved;

        public bool solved => m_Solved;

        void Start() => Refresh();

        public void Press(string key)
        {
            if (m_Solved)
                return;
            if (key == "C")
            {
                m_Entry = string.Empty;
            }
            else if (key == "OK")
            {
                if (m_Entry == code)
                {
                    m_Solved = true;
                    ToneGenerator.PlayAt(transform.position, 784f, 0.4f, ToneGenerator.Wave.Pluck);
                    onCorrect.Invoke();
                }
                else
                {
                    ToneGenerator.PlayAt(transform.position, 160f, 0.4f, ToneGenerator.Wave.Blip);
                    m_Entry = string.Empty;
                    onWrong.Invoke();
                }
            }
            else if (m_Entry.Length < code.Length)
            {
                m_Entry += key;
            }

            Refresh();
        }

        void Refresh()
        {
            if (display == null)
                return;
            display.text = m_Solved ? "<color=#8cff8c>OPEN</color>" : m_Entry.PadRight(code.Length, '_');
        }
    }
}
