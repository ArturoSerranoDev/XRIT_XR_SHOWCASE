using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace XRShowcase
{
    /// <summary>
    /// Subscribes to every XRI event of the listed interactables (or all interactables in the scene)
    /// and prints a rolling log so users can see the exact order of hover/select/activate/focus events.
    /// </summary>
    public class InteractionEventLog : MonoBehaviour
    {
        public TMP_Text output;
        public List<XRBaseInteractable> interactables = new();
        public bool autoFindAll = true;
        public int maxLines = 16;

        readonly Queue<string> m_Lines = new();
        readonly StringBuilder m_Builder = new();

        void Start()
        {
            if (autoFindAll && interactables.Count == 0)
                interactables.AddRange(FindObjectsByType<XRBaseInteractable>(FindObjectsSortMode.None));

            foreach (var i in interactables)
            {
                if (i == null)
                    continue;
                i.firstHoverEntered.AddListener(a => Log("<color=#7fd3ff>first hover entered</color>", a.interactorObject, a.interactableObject));
                i.hoverEntered.AddListener(a => Log("<color=#7fd3ff>hover entered</color>", a.interactorObject, a.interactableObject));
                i.hoverExited.AddListener(a => Log("<color=#6a9fc0>hover exited</color>", a.interactorObject, a.interactableObject));
                i.lastHoverExited.AddListener(a => Log("<color=#6a9fc0>last hover exited</color>", a.interactorObject, a.interactableObject));
                i.firstSelectEntered.AddListener(a => Log("<color=#8cff8c>first select entered</color>", a.interactorObject, a.interactableObject));
                i.selectEntered.AddListener(a => Log("<color=#8cff8c>select entered</color>", a.interactorObject, a.interactableObject));
                i.selectExited.AddListener(a => Log("<color=#5fb55f>select exited</color>" + (a.isCanceled ? " (canceled)" : string.Empty), a.interactorObject, a.interactableObject));
                i.lastSelectExited.AddListener(a => Log("<color=#5fb55f>last select exited</color>", a.interactorObject, a.interactableObject));
                i.activated.AddListener(a => Log("<color=#ffb347>activated</color>", a.interactorObject, a.interactableObject));
                i.deactivated.AddListener(a => Log("<color=#c98a3a>deactivated</color>", a.interactorObject, a.interactableObject));
                i.focusEntered.AddListener(a => Log("<color=#e08cff>focus entered</color>", a.interactorObject, a.interactableObject));
                i.focusExited.AddListener(a => Log("<color=#a86ac0>focus exited</color>", a.interactorObject, a.interactableObject));
            }

            Log("Waiting for interactions...", null, null);
        }

        void Log(string evt, IXRInteractor interactor, IXRInteractable interactable)
        {
            var who = interactor != null ? $"{interactor.handedness} {interactor.GetType().Name}" : string.Empty;
            var what = interactable != null ? interactable.transform.name : string.Empty;
            var line = interactor == null ? evt : $"<color=#888>{Time.time:0.00}s</color>  <b>{what}</b>  {evt}  <size=80%><color=#aaa>by {who}</color></size>";
            m_Lines.Enqueue(line);
            while (m_Lines.Count > maxLines)
                m_Lines.Dequeue();

            if (output == null)
                return;
            m_Builder.Clear();
            foreach (var l in m_Lines)
                m_Builder.AppendLine(l);
            output.text = m_Builder.ToString();
        }

        public void Clear()
        {
            m_Lines.Clear();
            if (output != null)
                output.text = string.Empty;
        }
    }
}
