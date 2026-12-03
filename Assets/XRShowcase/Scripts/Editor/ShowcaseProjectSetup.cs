using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.XR.OpenXR;
using UnityEngine.XR.OpenXR.Features;

namespace XRShowcase.Editor
{
    /// <summary>
    /// One-click project configuration for Meta Quest + PC VR:
    /// URP, XR Plug-in Management (OpenXR), OpenXR interaction profiles and features (Meta Quest, hands, eye gaze,
    /// passthrough, planes, anchors, meshing, occlusion, bounding boxes, colocation, display utilities, boundary,
    /// foveation, composition layers), Android player settings and XRI project settings.
    /// Safe to run repeatedly.
    /// </summary>
    public static class ShowcaseProjectSetup
    {
        const string k_SettingsFolder = "Assets/XRShowcase/Settings";
        const string k_SimulatorPrefab = "Assets/Samples/XR Interaction Toolkit/3.7.0/XR Interaction Simulator/XR Interaction Simulator.prefab";
        const string k_TmpPackage = "Packages/com.unity.ugui/Package Resources/TMP Essential Resources.unitypackage";

        static readonly string[] k_AndroidFeatures =
        {
            "MetaQuestFeature",
            "OculusTouchControllerProfile",
            "MetaQuestTouchPlusControllerProfile",
            "MetaQuestTouchProControllerProfile",
            "HandInteractionProfile",
            "EyeGazeInteraction",
            "HandTracking",
            "MetaHandTrackingAim",
            "ARSessionFeature",
            "ARCameraFeature",
            "ARPlaneFeature",
            "ARAnchorFeature",
            "ARMeshFeature",
            "AROcclusionFeature",
            "ARBoundingBoxFeature",
            "ARRaycastFeature",
            "DisplayUtilitiesFeature",
            "BoundaryVisibilityFeature",
            "ColocationDiscoveryFeature",
            "FoveatedRenderingFeature",
            "OpenXRCompositionLayersFeature",
        };

        static readonly string[] k_StandaloneFeatures =
        {
            "OculusTouchControllerProfile",
            "MetaQuestTouchPlusControllerProfile",
            "MetaQuestTouchProControllerProfile",
            "ValveIndexControllerProfile",
            "HTCViveControllerProfile",
            "HandInteractionProfile",
            "EyeGazeInteraction",
            "HandTracking",
            "MetaHandTrackingAim",
            "OpenXRCompositionLayersFeature",
        };

        static readonly string[] k_ForceDisabled = { "OculusQuestFeature", "MockRuntime", "ConformanceAutomationFeature" };

        [MenuItem("XR Showcase/1. Configure Project (URP, OpenXR, Meta, XRI)", priority = 0)]
        public static void Run()
        {
            ImportTmpEssentials();
            ConfigurePlayer();
            ConfigureUrp();
            ConfigureXRManagement();
            ConfigureOpenXR(BuildTargetGroup.Android, k_AndroidFeatures);
            ConfigureOpenXR(BuildTargetGroup.Standalone, k_StandaloneFeatures);
            ConfigureXri();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[XRShowcase] Project configured.");
        }

        /// <summary>Entry point for -executeMethod: configure then exit.</summary>
        public static void RunBatch()
        {
            try
            {
                Run();
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                EditorApplication.Exit(1);
            }
        }

        static void ImportTmpEssentials()
        {
            if (AssetDatabase.FindAssets("t:TMP_Settings").Length > 0)
                return;
            if (File.Exists(Path.GetFullPath(k_TmpPackage)))
            {
                AssetDatabase.ImportPackage(k_TmpPackage, false);
                Debug.Log("[XRShowcase] Imported TMP Essential Resources.");
            }
            else
            {
                Debug.LogWarning("[XRShowcase] TMP Essential Resources package not found; import it from Window > TextMeshPro.");
            }
        }

        static void ConfigurePlayer()
        {
            PlayerSettings.companyName = "XR Showcase";
            PlayerSettings.productName = "XRI Showcase";
            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.xrshowcase.xri");
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel32;
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.Vulkan });
            EditorUserBuildSettings.androidBuildSubtarget = MobileTextureSubtarget.ASTC;

            // Input System package only (XRI 3 uses the Input System).
            var playerSettings = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset").FirstOrDefault();
            if (playerSettings != null)
            {
                var so = new SerializedObject(playerSettings);
                var prop = so.FindProperty("activeInputHandler");
                if (prop != null && prop.intValue != 1)
                {
                    prop.intValue = 1;
                    so.ApplyModifiedPropertiesWithoutUndo();
                }
            }
        }

        static void ConfigureUrp()
        {
            EnsureFolder(k_SettingsFolder);
            var assetPath = $"{k_SettingsFolder}/XRShowcase_URP.asset";
            var rendererPath = $"{k_SettingsFolder}/XRShowcase_URP_Renderer.asset";
            var urp = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(assetPath);
            if (urp == null)
            {
                var renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
                AssetDatabase.CreateAsset(renderer, rendererPath);
                urp = UniversalRenderPipelineAsset.Create(renderer);
                AssetDatabase.CreateAsset(urp, assetPath);
            }

            // Quest-friendly defaults.
            urp.msaaSampleCount = 4;
            urp.supportsHDR = false;
            urp.renderScale = 1f;
            urp.supportsCameraDepthTexture = false;
            urp.supportsCameraOpaqueTexture = false;
            urp.shadowDistance = 15f;
            EditorUtility.SetDirty(urp);

            GraphicsSettings.defaultRenderPipeline = urp;
            var current = QualitySettings.GetQualityLevel();
            for (var i = 0; i < QualitySettings.names.Length; i++)
            {
                QualitySettings.SetQualityLevel(i, false);
                QualitySettings.renderPipeline = urp;
            }

            QualitySettings.SetQualityLevel(current, false);
        }

        static void ConfigureXRManagement()
        {
            var getOrCreate = typeof(XRGeneralSettingsPerBuildTarget).GetMethod("GetOrCreate", BindingFlags.NonPublic | BindingFlags.Static);
            var perBuildTarget = getOrCreate?.Invoke(null, null) as XRGeneralSettingsPerBuildTarget;
            if (perBuildTarget == null)
            {
                Debug.LogError("[XRShowcase] Could not create XR General Settings. Open Project Settings > XR Plug-in Management once and re-run.");
                return;
            }

            foreach (var group in new[] { BuildTargetGroup.Android, BuildTargetGroup.Standalone })
            {
                if (!perBuildTarget.HasSettingsForBuildTarget(group))
                    perBuildTarget.CreateDefaultSettingsForBuildTarget(group);
                if (!perBuildTarget.HasManagerSettingsForBuildTarget(group))
                    perBuildTarget.CreateDefaultManagerSettingsForBuildTarget(group);
                var settings = perBuildTarget.SettingsForBuildTarget(group);
                settings.InitManagerOnStart = true;
                XRPackageMetadataStore.AssignLoader(settings.Manager, "UnityEngine.XR.OpenXR.OpenXRLoader", group);
                EditorUtility.SetDirty(settings);
                EditorUtility.SetDirty(settings.Manager);
            }

            EditorUtility.SetDirty(perBuildTarget);
        }

        static void ConfigureOpenXR(BuildTargetGroup group, string[] enable)
        {
            if (!BuildPipeline.IsBuildTargetSupported(group, group == BuildTargetGroup.Android ? BuildTarget.Android : BuildTarget.StandaloneWindows64))
            {
                Debug.LogWarning($"[XRShowcase] {group} build support is not installed for this editor. Install it from Unity Hub and run 'XR Showcase/1. Configure Project' again.");
                return;
            }

            UnityEditor.XR.OpenXR.Features.FeatureHelpers.RefreshFeatures(group);
            var settings = OpenXRSettings.GetSettingsForBuildTargetGroup(group);
            if (settings == null)
            {
                Debug.LogWarning($"[XRShowcase] No OpenXR settings for {group}.");
                return;
            }

            var wanted = new HashSet<string>(enable);
            var enabled = new List<string>();
            foreach (var feature in settings.GetFeatures())
            {
                if (feature == null)
                    continue;
                var name = feature.GetType().Name;
                if (k_ForceDisabled.Contains(name))
                    feature.enabled = false;
                else if (wanted.Contains(name))
                {
                    feature.enabled = true;
                    enabled.Add(name);
                }

                EditorUtility.SetDirty(feature);
            }

            settings.renderMode = OpenXRSettings.RenderMode.SinglePassInstanced;
            settings.depthSubmissionMode = OpenXRSettings.DepthSubmissionMode.Depth16Bit;
            EditorUtility.SetDirty(settings);
            Debug.Log($"[XRShowcase] OpenXR {group}: enabled {string.Join(", ", enabled)}");
        }

        static void ConfigureXri()
        {
            // Interaction layer 31 = "Teleport" (reserved by the XRI samples for teleport interactors).
            var layerSettingsType = Type.GetType("UnityEngine.XR.Interaction.Toolkit.InteractionLayerSettings, Unity.XR.Interaction.Toolkit");
            var layerSettings = GetScriptableSettingsInstance(layerSettingsType);
            if (layerSettings != null)
            {
                var setName = layerSettingsType.GetMethod("SetLayerNameAt", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
                (int index, string name)[] names =
                {
                    (1, "Cube"), (2, "Sphere"), (3, "Cylinder"), (4, "Battery"), (5, "Blue"), (6, "Red"), (7, "Key"), (31, "Teleport"),
                };
                foreach (var (index, name) in names)
                    setName?.Invoke(layerSettings, new object[] { index, name });
                EditorUtility.SetDirty((UnityEngine.Object)layerSettings);
            }

            // Automatically spawn the XR Interaction Simulator in the editor when no headset is connected.
            var simType = Type.GetType("UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation.XRDeviceSimulatorSettings, Unity.XR.Interaction.Toolkit");
            var sim = GetScriptableSettingsInstance(simType) as UnityEngine.Object;
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(k_SimulatorPrefab);
            if (sim != null)
            {
                var so = new SerializedObject(sim);
                so.FindProperty("m_AutomaticallyInstantiateSimulatorPrefab").boolValue = true;
                so.FindProperty("m_AutomaticallyInstantiateInEditorOnly").boolValue = true;
                so.FindProperty("m_UseClassic").boolValue = false;
                if (prefab != null)
                    so.FindProperty("m_SimulatorPrefab").objectReferenceValue = prefab;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        static object GetScriptableSettingsInstance(Type type)
        {
            if (type == null)
                return null;
            var prop = type.GetProperty("Instance", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.FlattenHierarchy);
            return prop?.GetValue(null);
        }

        public static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
                return;
            var parent = Path.GetDirectoryName(path)?.Replace('\\', '/');
            if (!string.IsNullOrEmpty(parent))
                EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }
    }
}
