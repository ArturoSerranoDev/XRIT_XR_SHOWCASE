using TMPro;
using UnityEngine;

namespace XRShowcase
{
    /// <summary>
    /// Starts timing when the player's head leaves the start radius and stops when it reaches the goal.
    /// Uses head distance (no colliders needed on the rig). Keeps a best time per scene.
    /// </summary>
    public class CourseTimer : MonoBehaviour
    {
        public Transform start;
        public Transform goal;
        public float startRadius = 1.2f;
        public float goalRadius = 1.5f;
        public TMP_Text display;

        float m_Time;
        bool m_Running;
        bool m_Finished;
        float m_Best;

        void Awake() => m_Best = PlayerPrefs.GetFloat($"besttime_{gameObject.scene.name}", 0f);

        void Update()
        {
            var head = ShowcaseRig.Head;
            if (head == null || start == null || goal == null)
                return;

            if (!m_Running && !m_Finished && Flat(head.position - start.position) > startRadius)
                m_Running = true;

            if (m_Running)
            {
                m_Time += Time.deltaTime;
                if (Vector3.Distance(head.position, goal.position) < goalRadius)
                {
                    m_Running = false;
                    m_Finished = true;
                    if (m_Best <= 0f || m_Time < m_Best)
                    {
                        m_Best = m_Time;
                        PlayerPrefs.SetFloat($"besttime_{gameObject.scene.name}", m_Best);
                    }

                    ToneGenerator.PlayAt(goal.position, 523f, 0.3f, ToneGenerator.Wave.Pluck);
                    ToneGenerator.PlayAt(goal.position, 659f, 0.5f, ToneGenerator.Wave.Pluck);
                }
            }

            if (display != null)
            {
                var best = m_Best > 0f ? $"   Best {m_Best:0.0}s" : string.Empty;
                display.text = m_Finished ? $"<color=#8cff8c>FINISHED {m_Time:0.0}s!</color>{best}" : $"Time {m_Time:0.0}s{best}";
            }
        }

        static float Flat(Vector3 v)
        {
            v.y = 0f;
            return v.magnitude;
        }

        public void ResetTimer()
        {
            m_Time = 0f;
            m_Running = false;
            m_Finished = false;
        }
    }
}
