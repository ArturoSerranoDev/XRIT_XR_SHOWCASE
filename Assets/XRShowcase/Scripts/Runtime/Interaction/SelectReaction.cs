using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace XRShowcase
{
    /// <summary>Plays a little "pop" (scale punch + tone + haptic) when the interactable is selected.</summary>
    [RequireComponent(typeof(XRBaseInteractable))]
    public class SelectReaction : MonoBehaviour
    {
        public float punch = 0.25f;
        public float frequency = 740f;
        public bool randomizeColorOnSelect;

        XRBaseInteractable m_Interactable;
        Vector3 m_Scale;

        void Awake()
        {
            m_Interactable = GetComponent<XRBaseInteractable>();
            m_Scale = transform.localScale;
        }

        void OnEnable() => m_Interactable.selectEntered.AddListener(OnSelect);
        void OnDisable() => m_Interactable.selectEntered.RemoveListener(OnSelect);

        void OnSelect(SelectEnterEventArgs args)
        {
            Haptics.Send(args.interactorObject, 0.4f, 0.05f);
            ToneGenerator.PlayAt(transform.position, frequency, 0.2f, ToneGenerator.Wave.Pluck, 0.5f);
            if (randomizeColorOnSelect)
            {
                var feedback = GetComponent<InteractionFeedback>();
                if (feedback != null)
                    feedback.idleColor = Color.HSVToRGB(Random.value, 0.7f, 1f);
            }

            StopAllCoroutines();
            StartCoroutine(Punch());
        }

        IEnumerator Punch()
        {
            for (var t = 0f; t < 0.25f; t += Time.deltaTime)
            {
                var k = 1f + Mathf.Sin(t / 0.25f * Mathf.PI) * punch;
                transform.localScale = m_Scale * k;
                yield return null;
            }

            transform.localScale = m_Scale;
        }
    }
}
