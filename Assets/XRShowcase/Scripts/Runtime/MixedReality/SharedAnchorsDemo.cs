using System;
using System.Collections.Generic;
using TMPro;
using Unity.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.XR.OpenXR;
using UnityEngine.XR.OpenXR.Features.Meta;

namespace XRShowcase
{
    /// <summary>
    /// Colocation with no networking stack: the host creates a group id, shares an anchor to that group and
    /// advertises the group id over Meta colocation discovery (Bluetooth/Wi-Fi). A client discovers the
    /// advertisement, joins the group and loads the shared anchors. Both then see the same object in the same place.
    /// </summary>
    public class SharedAnchorsDemo : MonoBehaviour
    {
        public ARAnchorManager anchorManager;
        public RayPlacer placer;
        public GameObject sharedObjectTemplate;
        public TMP_Text status;
        public Button hostButton;
        public Button joinButton;
        public Button stopButton;

        ColocationDiscoveryFeature m_Colocation;
        bool m_IsHost;
        SerializableGuid m_GroupId;

        void Start()
        {
            if (anchorManager == null)
                anchorManager = FindAnyObjectByType<ARAnchorManager>();
            m_Colocation = OpenXRSettings.Instance != null ? OpenXRSettings.Instance.GetFeature<ColocationDiscoveryFeature>() : null;
            hostButton?.onClick.AddListener(() => _ = HostAsync());
            joinButton?.onClick.AddListener(() => _ = JoinAsync());
            stopButton?.onClick.AddListener(() => _ = StopAsync());
            if (placer != null)
                placer.onPlaced.AddListener(p => _ = PlaceAndShareAsync(p));
            if (m_Colocation != null)
                m_Colocation.messageDiscovered += OnMessageDiscovered;
            Status(m_Colocation == null || !m_Colocation.enabled
                ? "Colocation Discovery feature not enabled/available (Quest only)."
                : "Headset A: press Host, then TRIGGER to place the shared object.\nHeadset B: press Join.");
        }

        void OnDestroy()
        {
            if (m_Colocation != null)
                m_Colocation.messageDiscovered -= OnMessageDiscovered;
        }

        void Status(string msg)
        {
            if (status != null)
                status.text = msg;
            Debug.Log($"[SharedAnchors] {msg}");
        }

        MetaOpenXRAnchorSubsystem MetaAnchors => anchorManager != null ? anchorManager.subsystem as MetaOpenXRAnchorSubsystem : null;

        async Awaitable HostAsync()
        {
            if (m_Colocation == null || MetaAnchors == null)
            {
                Status("Shared anchors need a Quest with the Meta Anchors + Colocation Discovery features.");
                return;
            }

            m_IsHost = true;
            m_GroupId = new SerializableGuid(Guid.NewGuid());
            MetaAnchors.sharedAnchorsGroupId = m_GroupId;

            var bytes = m_GroupId.guid.ToByteArray();
            var result = await m_Colocation.TryStartAdvertisementAsync(bytes.AsSpan());
            Status(result.status.IsSuccess()
                ? $"Hosting group {m_GroupId.guid.ToString().Substring(0, 8)}... Press TRIGGER on a surface to place & share."
                : $"Advertisement failed: {result.status}");
        }

        async Awaitable PlaceAndShareAsync(Pose pose)
        {
            if (!m_IsHost || anchorManager == null)
                return;
            var add = await anchorManager.TryAddAnchorAsync(pose);
            if (!add.status.IsSuccess())
            {
                Status($"Anchor creation failed: {add.status}");
                return;
            }

            Spawn(add.value, "HOST");
            var share = await anchorManager.TryShareAnchorAsync(add.value);
            Status(share.IsSuccess() ? "Anchor shared with the group. Ask headset B to Join." : $"Share failed: {share}");
        }

        async Awaitable JoinAsync()
        {
            if (m_Colocation == null)
            {
                Status("Colocation Discovery not available.");
                return;
            }

            m_IsHost = false;
            var result = await m_Colocation.TryStartDiscoveryAsync();
            Status(result.IsSuccess() ? "Looking for a host nearby..." : $"Discovery failed: {result}");
        }

        void OnMessageDiscovered(object sender, ColocationDiscoveryMessage message)
        {
            if (m_IsHost || message.data.Length < 16)
                return;
            var bytes = new byte[16];
            NativeArray<byte>.Copy(message.data, bytes, 16);
            m_GroupId = new SerializableGuid(new Guid(bytes));
            _ = LoadSharedAsync();
        }

        async Awaitable LoadSharedAsync()
        {
            if (MetaAnchors == null)
                return;
            MetaAnchors.sharedAnchorsGroupId = m_GroupId;
            Status($"Found host group {m_GroupId.guid.ToString().Substring(0, 8)}... loading shared anchors.");
            var loaded = new List<XRAnchor>();
            var status = await anchorManager.TryLoadAllSharedAnchorsAsync(loaded, _ => { });
            if (!status.IsSuccess())
            {
                Status($"Loading shared anchors failed: {status}");
                return;
            }

            foreach (var xrAnchor in loaded)
            {
                var anchor = anchorManager.GetAnchor(xrAnchor.trackableId);
                if (anchor != null)
                    Spawn(anchor, "SHARED");
            }

            Status($"Loaded {loaded.Count} shared anchors. You are colocated!");
            await m_Colocation.TryStopDiscoveryAsync();
        }

        async Awaitable StopAsync()
        {
            if (m_Colocation == null)
                return;
            await m_Colocation.TryStopAdvertisementAsync();
            await m_Colocation.TryStopDiscoveryAsync();
            Status("Stopped advertising/discovery.");
        }

        void Spawn(ARAnchor anchor, string tag)
        {
            if (sharedObjectTemplate == null || anchor == null)
                return;
            var go = Instantiate(sharedObjectTemplate, anchor.transform);
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.identity;
            go.SetActive(true);
            var label = go.GetComponentInChildren<TextMeshPro>();
            if (label != null)
                label.text = tag;
        }
    }
}
