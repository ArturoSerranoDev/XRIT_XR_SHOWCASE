using UnityEngine;

namespace XRShowcase
{
    /// <summary>
    /// A controllable lamp: a Light plus an emissive bulb. Exposes simple methods that other
    /// interactables (levers, knobs, sliders, sockets, UI) can call via UnityEvents.
    /// </summary>
    public class Lamp : MonoBehaviour
    {
        public Light lightSource;
        public Renderer bulb;
        public bool startOn = true;
        public Color color = new(1f, 0.85f, 0.6f);
        public float maxIntensity = 3f;
        [Range(0f, 1f)] public float intensity01 = 0.8f;
        public Transform heightTarget;
        public float minHeight = 0.5f;
        public float maxHeight = 2.2f;

        bool m_On;
        MaterialPropertyBlock m_Block;

        public bool isOn => m_On;

        void Awake()
        {
            m_Block = new MaterialPropertyBlock();
            m_On = startOn;
            Apply();
        }

        public void SetOn(bool on)
        {
            m_On = on;
            Apply();
        }

        public void TurnOn() => SetOn(true);
        public void TurnOff() => SetOn(false);
        public void Toggle() => SetOn(!m_On);

        public void SetIntensity01(float value)
        {
            intensity01 = Mathf.Clamp01(value);
            Apply();
        }

        public void SetHue(float hue01)
        {
            color = Color.HSVToRGB(Mathf.Repeat(hue01, 1f), 0.75f, 1f);
            Apply();
        }

        public void SetColor(Color c)
        {
            color = c;
            Apply();
        }

        public void SetHeight01(float value)
        {
            var t = heightTarget != null ? heightTarget : transform;
            var p = t.localPosition;
            p.y = Mathf.Lerp(minHeight, maxHeight, Mathf.Clamp01(value));
            t.localPosition = p;
        }

        void Apply()
        {
            if (lightSource != null)
            {
                lightSource.enabled = m_On;
                lightSource.color = color;
                lightSource.intensity = maxIntensity * intensity01;
            }

            if (bulb != null)
            {
                bulb.GetPropertyBlock(m_Block);
                var c = m_On ? color : color * 0.15f;
                m_Block.SetColor("_BaseColor", c);
                m_Block.SetColor("_EmissionColor", m_On ? color * (1f + 3f * intensity01) : Color.black);
                bulb.SetPropertyBlock(m_Block);
            }
        }
    }
}
