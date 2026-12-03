using TMPro;
using UnityEngine;

namespace XRShowcase
{
    /// <summary>Scene-wide score + optional countdown timer shown on a TMP text.</summary>
    public class ScoreKeeper : MonoBehaviour
    {
        public TMP_Text display;
        public float roundSeconds = 60f;
        public bool startOnFirstHit = true;

        static ScoreKeeper s_Instance;
        int m_Score;
        int m_Best;
        float m_TimeLeft;
        bool m_Running;

        void Awake()
        {
            s_Instance = this;
            m_TimeLeft = roundSeconds;
            m_Best = PlayerPrefs.GetInt($"best_{gameObject.scene.name}", 0);
            Refresh();
        }

        public static void Add(int points)
        {
            if (s_Instance == null)
                return;
            s_Instance.AddPoints(points);
        }

        void AddPoints(int points)
        {
            if (!m_Running && startOnFirstHit && m_TimeLeft > 0f)
                m_Running = true;
            if (m_TimeLeft <= 0f && roundSeconds > 0f)
                return;
            m_Score += points;
            Refresh();
        }

        public void ResetRound()
        {
            m_Score = 0;
            m_TimeLeft = roundSeconds;
            m_Running = !startOnFirstHit;
            Refresh();
        }

        void Update()
        {
            if (!m_Running || roundSeconds <= 0f)
                return;
            m_TimeLeft -= Time.deltaTime;
            if (m_TimeLeft <= 0f)
            {
                m_TimeLeft = 0f;
                m_Running = false;
                if (m_Score > m_Best)
                {
                    m_Best = m_Score;
                    PlayerPrefs.SetInt($"best_{gameObject.scene.name}", m_Best);
                }

                ToneGenerator.PlayAt(transform.position, 330f, 0.8f, ToneGenerator.Wave.Pluck);
            }

            Refresh();
        }

        void Refresh()
        {
            if (display == null)
                return;
            var timer = roundSeconds > 0f ? $"\n<size=60%>Time: {m_TimeLeft:0.0}s   Best: {m_Best}</size>" : string.Empty;
            var hint = roundSeconds > 0f && m_TimeLeft <= 0f ? "\n<size=50%><color=#ffd27a>Round over! Press Reset.</color></size>" : string.Empty;
            display.text = $"SCORE {m_Score}{timer}{hint}";
        }
    }
}
