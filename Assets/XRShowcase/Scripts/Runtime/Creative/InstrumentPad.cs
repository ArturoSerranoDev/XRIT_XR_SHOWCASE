using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace XRShowcase
{
    /// <summary>
    /// A drum pad / xylophone key. Plays when poked or selected (hands, controllers, rays) and when hit by a
    /// rigidbody (mallets), with volume from impact speed. Global pitch/volume come from <see cref="MusicSettings"/>.
    /// </summary>
    [RequireComponent(typeof(XRBaseInteractable))]
    public class InstrumentPad : MonoBehaviour
    {
        public int midiNote = 60;
        public ToneGenerator.Wave wave = ToneGenerator.Wave.Pluck;
        public float duration = 0.8f;
        public Renderer visual;
        public Color flashColor = Color.white;

        XRBaseInteractable m_Interactable;
        MaterialPropertyBlock m_Block;
        Color m_Base;
        float m_Next;

        void Awake()
        {
            m_Interactable = GetComponent<XRBaseInteractable>();
            m_Block = new MaterialPropertyBlock();
            if (visual == null)
                visual = GetComponentInChildren<Renderer>();
            if (visual != null && visual.sharedMaterial != null && visual.sharedMaterial.HasProperty("_BaseColor"))
                m_Base = visual.sharedMaterial.GetColor("_BaseColor");
        }

        void OnEnable() => m_Interactable.selectEntered.AddListener(OnSelect);
        void OnDisable() => m_Interactable.selectEntered.RemoveListener(OnSelect);

        void OnSelect(SelectEnterEventArgs args)
        {
            Play(0.8f);
            Haptics.Send(args.interactorObject, 0.6f, 0.05f);
        }

        void OnCollisionEnter(Collision c)
        {
            var speed = c.relativeVelocity.magnitude;
            if (speed > 0.4f)
                Play(Mathf.Clamp01(speed / 3f));
        }

        public void Play(float velocity)
        {
            if (Time.time < m_Next)
                return;
            m_Next = Time.time + 0.06f;
            var freq = ToneGenerator.Midi(midiNote + MusicSettings.transpose);
            ToneGenerator.PlayAt(transform.position, freq, duration, wave, velocity * MusicSettings.volume);
            StopAllCoroutines();
            StartCoroutine(Flash());
        }

        IEnumerator Flash()
        {
            if (visual == null)
                yield break;
            for (var t = 0f; t < 0.25f; t += Time.deltaTime)
            {
                visual.GetPropertyBlock(m_Block);
                var c = Color.Lerp(flashColor, m_Base, t / 0.25f);
                m_Block.SetColor("_BaseColor", c);
                m_Block.SetColor("_EmissionColor", c * (1f - t / 0.25f));
                visual.SetPropertyBlock(m_Block);
                yield return null;
            }

            visual.GetPropertyBlock(m_Block);
            m_Block.SetColor("_BaseColor", m_Base);
            m_Block.SetColor("_EmissionColor", Color.black);
            visual.SetPropertyBlock(m_Block);
        }
    }
}
