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
    /// <summary>Loads showcase scenes by name.</summary>
    public static class SceneLoader
    {
        public static void Load(string sceneName)
        {
            if (string.IsNullOrEmpty(sceneName))
                return;
            SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
        }

        public static void LoadHub() => Load(ShowcaseCatalog.HubScene);

        public static void ReloadCurrent() => Load(SceneManager.GetActiveScene().name);
    }

    /// <summary>Helpers to find parts of the XR rig at runtime without hard references.</summary>
    public static class ShowcaseRig
    {
        static XROrigin s_Origin;

        public static XROrigin Origin
        {
            get
            {
                if (s_Origin == null)
                    s_Origin = Object.FindAnyObjectByType<XROrigin>();
                return s_Origin;
            }
        }

        public static Transform Head => Origin != null && Origin.Camera != null ? Origin.Camera.transform : Camera.main != null ? Camera.main.transform : null;

        public static Transform FindInRig(string childName)
        {
            if (Origin == null)
                return null;
            foreach (var t in Origin.GetComponentsInChildren<Transform>(true))
            {
                if (t.name == childName)
                    return t;
            }

            return null;
        }

        public static Transform LeftController => FindInRig("Left Controller");
        public static Transform RightController => FindInRig("Right Controller");

        /// <summary>Converts a pose reported in tracking (session) space to world space.</summary>
        public static Pose TrackingToWorld(Pose pose)
        {
            var origin = Origin;
            if (origin == null)
                return pose;
            var t = origin.Origin.transform;
            return new Pose(t.TransformPoint(pose.position), t.rotation * pose.rotation);
        }
    }

    /// <summary>Haptics helper that works with any interactor type (input interactors, poke, hands, raw devices).</summary>
    public static class Haptics
    {
        public static bool Send(IXRInteractor interactor, float amplitude, float duration)
        {
            if (interactor == null)
                return false;

            if (interactor is XRBaseInputInteractor inputInteractor && inputInteractor.SendHapticImpulse(amplitude, duration))
                return true;

            var player = interactor.transform.GetComponentInParent<HapticImpulsePlayer>();
            if (player != null && player.SendHapticImpulse(amplitude, duration))
                return true;

            return SendToHand(interactor.handedness, amplitude, duration);
        }

        public static bool SendToHand(InteractorHandedness handedness, float amplitude, float duration)
        {
            var usage = handedness == InteractorHandedness.Left ? CommonUsages.LeftHand : CommonUsages.RightHand;
            if (handedness == InteractorHandedness.None)
                return false;
            foreach (var device in InputSystem.devices)
            {
                if (device is XRControllerWithRumble rumble && System.Linq.Enumerable.Contains(device.usages, usage))
                {
                    rumble.SendImpulse(amplitude, duration);
                    return true;
                }
            }

            return false;
        }
    }

    /// <summary>Colours renderers depending on the interaction state of the interactable on the same object.</summary>

    /// <summary>Procedural audio so the showcase needs no audio assets.</summary>
    public static class ToneGenerator
    {
        static readonly Dictionary<int, AudioClip> s_Cache = new();

        public enum Wave
        {
            Sine,
            Pluck,
            Drum,
            Noise,
            Blip,
        }

        public static AudioClip Get(float frequency, float duration, Wave wave)
        {
            var key = (Mathf.RoundToInt(frequency * 10f) * 31 + Mathf.RoundToInt(duration * 1000f)) * 7 + (int)wave;
            if (s_Cache.TryGetValue(key, out var clip) && clip != null)
                return clip;

            const int sampleRate = 44100;
            var samples = Mathf.CeilToInt(sampleRate * duration);
            var data = new float[samples];
            var rng = new System.Random(key);
            for (var i = 0; i < samples; i++)
            {
                var t = i / (float)sampleRate;
                var env = Mathf.Exp(-t * (wave == Wave.Drum ? 18f : wave == Wave.Pluck ? 6f : wave == Wave.Blip ? 25f : 3f));
                var attack = Mathf.Clamp01(t * 400f);
                float s;
                switch (wave)
                {
                    case Wave.Pluck:
                        s = Mathf.Sin(2f * Mathf.PI * frequency * t) * 0.7f + Mathf.Sin(4f * Mathf.PI * frequency * t) * 0.2f + Mathf.Sin(6f * Mathf.PI * frequency * t) * 0.1f;
                        break;
                    case Wave.Drum:
                        var f = frequency * (1f + 2f * Mathf.Exp(-t * 30f));
                        s = Mathf.Sin(2f * Mathf.PI * f * t) * 0.8f + ((float)rng.NextDouble() * 2f - 1f) * 0.25f * Mathf.Exp(-t * 40f);
                        break;
                    case Wave.Noise:
                        s = (float)rng.NextDouble() * 2f - 1f;
                        break;
                    case Wave.Blip:
                        s = Mathf.Sign(Mathf.Sin(2f * Mathf.PI * frequency * (1f + t * 3f) * t)) * 0.35f;
                        break;
                    default:
                        s = Mathf.Sin(2f * Mathf.PI * frequency * t);
                        break;
                }

                data[i] = s * env * attack * 0.6f;
            }

            clip = AudioClip.Create($"Tone_{wave}_{frequency:0}", samples, 1, sampleRate, false);
            clip.SetData(data, 0);
            s_Cache[key] = clip;
            return clip;
        }

        public static void PlayAt(Vector3 position, float frequency, float duration = 0.4f, Wave wave = Wave.Sine, float volume = 0.8f)
        {
            var clip = Get(frequency, duration, wave);
            var go = new GameObject("One Shot Audio");
            go.transform.position = position;
            var src = go.AddComponent<AudioSource>();
            src.clip = clip;
            src.volume = volume;
            src.spatialBlend = 1f;
            src.minDistance = 0.5f;
            src.maxDistance = 20f;
            src.Play();
            Object.Destroy(go, duration + 0.1f);
        }

        /// <summary>Frequency of the given MIDI note number.</summary>
        public static float Midi(int note) => 440f * Mathf.Pow(2f, (note - 69) / 12f);
    }
}
