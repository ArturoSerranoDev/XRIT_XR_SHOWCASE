using TMPro;
using UnityEngine;

namespace XRShowcase
{
    /// <summary>Global instrument settings driven by knobs (transpose and master volume).</summary>
    public class MusicSettings : MonoBehaviour
    {
        public static int transpose;
        public static float volume = 0.8f;

        public TMP_Text display;

        void Awake()
        {
            transpose = 0;
            volume = 0.8f;
            Refresh();
        }

        /// <summary>Maps 0..1 to -12..+12 semitones.</summary>
        public void SetTranspose01(float v)
        {
            transpose = Mathf.RoundToInt(Mathf.Lerp(-12f, 12f, v));
            Refresh();
        }

        public void SetVolume01(float v)
        {
            volume = Mathf.Clamp01(v);
            Refresh();
        }

        void Refresh()
        {
            if (display != null)
                display.text = $"Transpose {transpose:+0;-0;0}   Volume {volume * 100f:0}%";
        }
    }
}
