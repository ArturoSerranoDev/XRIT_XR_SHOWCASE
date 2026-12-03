using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace XRShowcase
{
    /// <summary>
    /// Spatial anchors: create anchors at placement poses, persist them (TrySaveAnchorAsync), reload them in a later
    /// session (TryLoadAnchorAsync) and erase them. Saved GUIDs are kept in PlayerPrefs.
    /// </summary>
    public class AnchorDemo : MonoBehaviour
    {
        const string k_PrefsKey = "xrshowcase_saved_anchors";

        public ARAnchorManager anchorManager;
        public RayPlacer placer;
        public GameObject markerTemplate;
        public TMP_Text status;
        public Button saveButton;
        public Button loadButton;
        public Button eraseButton;
        public Button clearButton;

        readonly List<ARAnchor> m_Anchors = new();

        void Start()
        {
            if (anchorManager == null)
                anchorManager = FindAnyObjectByType<ARAnchorManager>();
            if (placer != null)
                placer.onPlaced.AddListener(p => _ = PlaceAsync(p));
            saveButton?.onClick.AddListener(() => _ = SaveAllAsync());
            loadButton?.onClick.AddListener(() => _ = LoadAllAsync());
            eraseButton?.onClick.AddListener(() => _ = EraseAllAsync());
            clearButton?.onClick.AddListener(ClearScene);
            Status($"Saved anchors on this device: {LoadIds().Count}. Press TRIGGER on a surface to place an anchor.");
        }

        void Status(string msg)
        {
            if (status != null)
                status.text = msg;
            Debug.Log($"[AnchorDemo] {msg}");
        }

        async Awaitable PlaceAsync(Pose pose)
        {
            if (anchorManager == null || anchorManager.subsystem == null)
            {
                Status("No anchor subsystem running (needs a Quest with the OpenXR Meta Anchors feature).");
                return;
            }

            var result = await anchorManager.TryAddAnchorAsync(pose);
            if (!result.status.IsSuccess())
            {
                Status($"Failed to add anchor: {result.status}");
                return;
            }

            Attach(result.value, "new");
            Status($"Anchor created ({m_Anchors.Count} in scene). Press Save to persist.");
        }

        void Attach(ARAnchor anchor, string tag)
        {
            m_Anchors.Add(anchor);
            if (markerTemplate == null)
                return;
            var marker = Instantiate(markerTemplate, anchor.transform);
            marker.transform.localPosition = Vector3.zero;
            marker.transform.localRotation = Quaternion.identity;
            marker.SetActive(true);
            var label = marker.GetComponentInChildren<TextMeshPro>();
            if (label != null)
                label.text = $"{tag}\n<size=50%>{anchor.trackableId.subId1:X8}</size>";
        }

        async Awaitable SaveAllAsync()
        {
            if (anchorManager == null || !anchorManager.descriptor.supportsSaveAnchor)
            {
                Status("Saving anchors is not supported on this platform.");
                return;
            }

            var ids = LoadIds();
            var saved = 0;
            foreach (var anchor in m_Anchors)
            {
                if (anchor == null)
                    continue;
                var result = await anchorManager.TrySaveAnchorAsync(anchor);
                if (result.status.IsSuccess())
                {
                    var id = result.value.guid.ToString();
                    if (!ids.Contains(id))
                        ids.Add(id);
                    saved++;
                }
            }

            StoreIds(ids);
            Status($"Saved {saved} anchors. {ids.Count} stored on device. Quit and come back, then press Load.");
        }

        async Awaitable LoadAllAsync()
        {
            if (anchorManager == null || !anchorManager.descriptor.supportsLoadAnchor)
            {
                Status("Loading anchors is not supported on this platform.");
                return;
            }

            var ids = LoadIds();
            var loaded = 0;
            foreach (var id in ids)
            {
                var result = await anchorManager.TryLoadAnchorAsync(new SerializableGuid(Guid.Parse(id)));
                if (result.status.IsSuccess())
                {
                    Attach(result.value, "loaded");
                    loaded++;
                }
            }

            Status($"Loaded {loaded}/{ids.Count} saved anchors.");
        }

        async Awaitable EraseAllAsync()
        {
            if (anchorManager == null || !anchorManager.descriptor.supportsEraseAnchor)
            {
                Status("Erasing anchors is not supported on this platform.");
                return;
            }

            var ids = LoadIds();
            var erased = 0;
            foreach (var id in ids)
            {
                var status = await anchorManager.TryEraseAnchorAsync(new SerializableGuid(Guid.Parse(id)));
                if (status.IsSuccess())
                    erased++;
            }

            StoreIds(new List<string>());
            Status($"Erased {erased} saved anchors from the device.");
        }

        void ClearScene()
        {
            foreach (var a in m_Anchors)
            {
                if (a != null)
                    anchorManager.TryRemoveAnchor(a);
            }

            m_Anchors.Clear();
            Status("Removed anchors from this session (saved data untouched).");
        }

        static List<string> LoadIds()
        {
            var raw = PlayerPrefs.GetString(k_PrefsKey, string.Empty);
            return new List<string>(raw.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries));
        }

        static void StoreIds(List<string> ids)
        {
            PlayerPrefs.SetString(k_PrefsKey, string.Join(";", ids));
            PlayerPrefs.Save();
        }
    }
}
