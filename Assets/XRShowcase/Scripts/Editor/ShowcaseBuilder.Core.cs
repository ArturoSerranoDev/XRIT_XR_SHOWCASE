using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.XR.CoreUtils;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Filtering;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;
using UnityEngine.XR.Interaction.Toolkit.UI;
using Object = UnityEngine.Object;

namespace XRShowcase.Editor
{
    /// <summary>
    /// Generates every showcase scene from code so the whole project is reproducible.
    /// Menu: XR Showcase/2. Build All Scenes. Batch: -executeMethod XRShowcase.Editor.ShowcaseBuilder.BuildAllBatch
    /// </summary>
    public static partial class ShowcaseBuilder
    {
        public const string XriSamples = "Assets/Samples/XR Interaction Toolkit/3.7.0";
        public const string RigPath = XriSamples + "/Hands Interaction Demo/Prefabs/XR Origin Hands (XR Rig).prefab";
        public const string StarterPrefabs = XriSamples + "/Starter Assets/DemoAssets/Prefabs";
        public const string HandsDemoPrefabs = XriSamples + "/Hands Interaction Demo/DemoAssets/Prefabs";
        const string k_Generated = "Assets/XRShowcase/Generated";
        const string k_MatFolder = k_Generated + "/Materials";
        const string k_PrefabFolder = k_Generated + "/Prefabs";
        public const int TeleportLayerMask = 1 << 31;

        public enum Env
        {
            Room,
            Outdoor,
            MixedReality,
        }

        public class Ctx
        {
            public ShowcaseEntry entry;
            public Scene scene;
            public GameObject rig;
            public XROrigin origin;
            public Camera camera;
            public HubReturn hub;
            public Transform environment;
            public Transform content;
            public GameObject floor;
        }

        static readonly Dictionary<string, Material> s_Materials = new();

        static readonly (string scene, Env env, Action<Ctx> build)[] k_Builders =
        {
            (ShowcaseCatalog.HubScene, Env.Outdoor, BuildHub),
            ("01_TrackingAndOrigin", Env.Room, BuildTracking),
            ("02_ControllerInputAndHaptics", Env.Room, BuildControllerInput),
            ("03_InteractionEvents", Env.Room, BuildInteractionEvents),
            ("04_DirectGrabAndThrow", Env.Room, BuildDirectGrab),
            ("05_RayAndFarGrab", Env.Outdoor, BuildRayFarGrab),
            ("06_PokeInteraction", Env.Room, BuildPoke),
            ("07_GazeInteraction", Env.Room, BuildGaze),
            ("08_Sockets", Env.Room, BuildSockets),
            ("09_GrabTransformers", Env.Room, BuildGrabTransformers),
            ("10_LayersAndFilters", Env.Room, BuildLayersAndFilters),
            ("11_ConstrainedInteractables", Env.Room, BuildConstrained),
            ("12_WorldSpaceUI", Env.Room, BuildWorldSpaceUI),
            ("13_UIToolkitAndKeyboard", Env.Room, BuildUIToolkit),
            ("14_Teleportation", Env.Outdoor, BuildTeleport),
            ("15_MoveTurnComfort", Env.Outdoor, BuildMoveTurn),
            ("16_Climbing", Env.Outdoor, BuildClimbing),
            ("17_GrabMove", Env.Outdoor, BuildGrabMove),
            ("18_GravityAndJump", Env.Outdoor, BuildGravityJump),
            ("19_HandTracking", Env.Room, BuildHandTracking),
            ("20_HandGestures", Env.Room, BuildHandGestures),
            ("21_Passthrough", Env.MixedReality, BuildPassthrough),
            ("22_PlaneDetection", Env.MixedReality, BuildPlanes),
            ("23_BoundingBoxes", Env.MixedReality, BuildBoundingBoxes),
            ("24_SpatialAnchors", Env.MixedReality, BuildAnchors),
            ("25_SceneMeshing", Env.MixedReality, BuildMeshing),
            ("26_Occlusion", Env.MixedReality, BuildOcclusion),
            ("27_SharedAnchors", Env.MixedReality, BuildSharedAnchors),
            ("28_CompositionLayers", Env.Room, BuildCompositionLayers),
            ("29_DisplayAndPerformance", Env.Room, BuildDisplay),
            ("30_EscapeRoom", Env.Room, BuildEscapeRoom),
            ("31_TargetRange", Env.Outdoor, BuildTargetRange),
            ("32_PaintStudio", Env.Room, BuildPaintStudio),
            ("33_MusicRoom", Env.Room, BuildMusicRoom),
            ("34_ClimbingTower", Env.Outdoor, BuildClimbingTower),
            ("35_MRBallPit", Env.MixedReality, BuildMRBallPit),
            ("36_HandMagic", Env.Room, BuildHandMagic),
        };

        [MenuItem("XR Showcase/2. Build All Scenes", priority = 1)]
        public static void BuildAll() => BuildScenes(null);

        [MenuItem("XR Showcase/3. Rebuild Current Scene Only", priority = 2)]
        public static void BuildCurrent()
        {
            var name = SceneManager.GetActiveScene().name;
            BuildScenes(new[] { name });
        }

        public static void BuildAllBatch()
        {
            var failures = BuildScenes(null);
            if (failures > 0)
                EditorApplication.Exit(1);
        }

        public static int BuildScenes(string[] only)
        {
            ShowcaseProjectSetup.EnsureFolder(ShowcaseCatalog.ScenesFolder);
            ShowcaseProjectSetup.EnsureFolder(k_MatFolder);
            ShowcaseProjectSetup.EnsureFolder(k_PrefabFolder);
            s_Materials.Clear();

            var failures = 0;
            foreach (var (sceneName, env, build) in k_Builders)
            {
                if (only != null && !only.Contains(sceneName))
                    continue;
                if (!ShowcaseCatalog.TryFind(sceneName, out var entry))
                {
                    Debug.LogError($"[XRShowcase] {sceneName} missing from catalog");
                    failures++;
                    continue;
                }

                try
                {
                    var ctx = Begin(entry, env);
                    build(ctx);
                    var path = $"{ShowcaseCatalog.ScenesFolder}/{sceneName}.unity";
                    EditorSceneManager.SaveScene(ctx.scene, path);
                    Debug.Log($"[XRShowcase] Built {path}");
                }
                catch (Exception e)
                {
                    failures++;
                    Debug.LogError($"[XRShowcase] FAILED building {sceneName}: {e}");
                }
            }

            UpdateBuildSettings();
            AssetDatabase.SaveAssets();
            Debug.Log($"[XRShowcase] Scene build finished with {failures} failure(s).");
            return failures;
        }

        static void UpdateBuildSettings()
        {
            var scenes = new List<EditorBuildSettingsScene>();
            foreach (var e in ShowcaseCatalog.Entries)
            {
                var path = $"{ShowcaseCatalog.ScenesFolder}/{e.sceneName}.unity";
                if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) != null)
                    scenes.Add(new EditorBuildSettingsScene(path, true));
            }

            EditorBuildSettings.scenes = scenes.ToArray();
        }

        // ------------------------------------------------------------------ scene scaffolding

        static Ctx Begin(ShowcaseEntry entry, Env env)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var ctx = new Ctx { entry = entry, scene = scene };

            // Lighting
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.55f, 0.6f, 0.7f);
            RenderSettings.ambientEquatorColor = new Color(0.4f, 0.42f, 0.45f);
            RenderSettings.ambientGroundColor = new Color(0.2f, 0.2f, 0.22f);
            RenderSettings.skybox = env == Env.MixedReality ? null : SkyboxMaterial(env);
            var sun = new GameObject("Directional Light").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.1f;
            sun.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            // XRI managers
            new GameObject("XR Interaction Manager").AddComponent<XRInteractionManager>();
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<XRUIInputModule>();

            // Rig
            var rigPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(RigPath);
            if (rigPrefab == null)
                throw new Exception($"Rig prefab not found at {RigPath}. Import the XRI 'Hands Interaction Demo' + 'Starter Assets' samples.");
            ctx.rig = (GameObject)PrefabUtility.InstantiatePrefab(rigPrefab, scene);
            ctx.rig.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            ctx.origin = ctx.rig.GetComponent<XROrigin>();
            ctx.camera = ctx.origin != null ? ctx.origin.Camera : ctx.rig.GetComponentInChildren<Camera>(true);
            if (ctx.camera != null)
            {
                ctx.camera.clearFlags = env == Env.MixedReality ? CameraClearFlags.SolidColor : CameraClearFlags.Skybox;
                ctx.camera.backgroundColor = env == Env.MixedReality ? new Color(0f, 0f, 0f, 0f) : Color.black;
                ctx.camera.nearClipPlane = 0.02f;
            }

            var showcase = new GameObject("Showcase");
            ctx.hub = showcase.AddComponent<HubReturn>();
            ctx.environment = new GameObject("Environment").transform;
            ctx.content = new GameObject("Content").transform;

            BuildEnvironment(ctx, env);
            if (entry.sceneName != ShowcaseCatalog.HubScene)
                InfoPanel(ctx, new Vector3(-1.55f, 1.45f, 1.2f));
            return ctx;
        }

        static Material SkyboxMaterial(Env env)
        {
            var key = $"Skybox_{env}";
            if (s_Materials.TryGetValue(key, out var m) && m != null)
                return m;
            var path = $"{k_MatFolder}/{key}.mat";
            m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                m = new Material(Shader.Find("Skybox/Procedural"));
                AssetDatabase.CreateAsset(m, path);
            }

            m.SetFloat("_SunSize", 0.04f);
            m.SetFloat("_AtmosphereThickness", env == Env.Outdoor ? 1f : 0.6f);
            m.SetColor("_SkyTint", env == Env.Outdoor ? new Color(0.5f, 0.6f, 0.8f) : new Color(0.3f, 0.32f, 0.4f));
            m.SetColor("_GroundColor", new Color(0.25f, 0.25f, 0.28f));
            m.SetFloat("_Exposure", env == Env.Outdoor ? 1.2f : 0.8f);
            EditorUtility.SetDirty(m);
            s_Materials[key] = m;
            return m;
        }

        static void BuildEnvironment(Ctx ctx, Env env)
        {
            switch (env)
            {
                case Env.Room:
                {
                    ctx.floor = Floor(ctx, 16f, Mat("Floor Room", new Color(0.32f, 0.34f, 0.38f)));
                    var wall = Mat("Wall", new Color(0.55f, 0.57f, 0.62f));
                    Prim(PrimitiveType.Cube, "Wall N", ctx.environment, new Vector3(0f, 1.75f, 8f), new Vector3(16f, 3.5f, 0.2f), wall);
                    Prim(PrimitiveType.Cube, "Wall S", ctx.environment, new Vector3(0f, 1.75f, -8f), new Vector3(16f, 3.5f, 0.2f), wall);
                    Prim(PrimitiveType.Cube, "Wall E", ctx.environment, new Vector3(8f, 1.75f, 0f), new Vector3(0.2f, 3.5f, 16f), wall);
                    Prim(PrimitiveType.Cube, "Wall W", ctx.environment, new Vector3(-8f, 1.75f, 0f), new Vector3(0.2f, 3.5f, 16f), wall);
                    var rim = Mat("Floor Accent", new Color(0.2f, 0.5f, 0.9f), emission: new Color(0.1f, 0.3f, 0.6f));
                    Prim(PrimitiveType.Cylinder, "Start Marker", ctx.environment, new Vector3(0f, 0.005f, 0f), new Vector3(0.8f, 0.005f, 0.8f), rim, false);
                    break;
                }
                case Env.Outdoor:
                {
                    ctx.floor = Floor(ctx, 80f, Mat("Floor Outdoor", new Color(0.35f, 0.5f, 0.32f)));
                    var rock = Mat("Rock", new Color(0.45f, 0.43f, 0.4f));
                    var rng = new System.Random(ctx.entry.sceneName.GetHashCode());
                    for (var i = 0; i < 14; i++)
                    {
                        var a = (float)rng.NextDouble() * Mathf.PI * 2f;
                        var d = 18f + (float)rng.NextDouble() * 15f;
                        var s = 1f + (float)rng.NextDouble() * 4f;
                        Prim(PrimitiveType.Sphere, "Hill", ctx.environment, new Vector3(Mathf.Cos(a) * d, 0f, Mathf.Sin(a) * d), new Vector3(s * 2f, s, s * 2f), rock);
                    }

                    var rim = Mat("Floor Accent", new Color(0.2f, 0.5f, 0.9f), emission: new Color(0.1f, 0.3f, 0.6f));
                    Prim(PrimitiveType.Cylinder, "Start Marker", ctx.environment, new Vector3(0f, 0.005f, 0f), new Vector3(0.8f, 0.005f, 0.8f), rim, false);
                    break;
                }
                case Env.MixedReality:
                {
                    // Always-present invisible floor at the tracking-origin floor so objects never fall forever.
                    var invisible = new GameObject("Invisible Floor Collider");
                    invisible.transform.SetParent(ctx.content, false);
                    var box = invisible.AddComponent<BoxCollider>();
                    box.size = new Vector3(40f, 0.1f, 40f);
                    box.center = new Vector3(0f, -0.05f, 0f);
                    // Virtual room shown when passthrough is off.
                    ctx.floor = Floor(ctx, 10f, Mat("Floor MR", new Color(0.25f, 0.27f, 0.3f)));
                    Object.DestroyImmediate(ctx.floor.GetComponent<Collider>());
                    break;
                }
            }
        }

        static GameObject Floor(Ctx ctx, float size, Material mat)
        {
            var floor = Prim(PrimitiveType.Plane, "Floor", ctx.environment, Vector3.zero, new Vector3(size / 10f, 1f, size / 10f), mat);
            var area = floor.AddComponent<TeleportationArea>();
            area.interactionLayers = TeleportLayerMask;
            return floor;
        }

        static void InfoPanel(Ctx ctx, Vector3 position)
        {
            var head = new Vector3(0f, 1.5f, 0f);
            var dir = position - head;
            dir.y = 0f;
            var canvas = UIFactory.CreateWorldCanvas("Info Panel", ctx.content, position, Quaternion.LookRotation(dir), new Vector2(900f, 700f));
            var group = UIFactory.CreateVerticalGroup(canvas.transform, 10f, 28);
            var e = ctx.entry;
            UIFactory.CreateText(group, $"{ShowcaseCatalog.CategoryLabel(e.category).ToUpperInvariant()}  -  SCENE {e.sceneName.Substring(0, 2)}", 24f, UIFactory.AccentColor, TextAlignmentOptions.TopLeft, FontStyles.Bold, 32f);
            UIFactory.CreateText(group, e.title, 48f, UIFactory.TextColor, TextAlignmentOptions.TopLeft, FontStyles.Bold, 64f);
            UIFactory.CreateText(group, e.summary, 28f, UIFactory.MutedTextColor, TextAlignmentOptions.TopLeft, FontStyles.Normal, 150f);
            UIFactory.CreateText(group, "<color=#ffd27a><b>TRY THIS</b></color>\n" + e.tryThis, 28f, UIFactory.TextColor, TextAlignmentOptions.TopLeft, FontStyles.Normal, 200f);
            var row = UIFactory.CreateHorizontalGroup(group, 70f, 16f);
            var hubButton = UIFactory.CreateButton(row, "< Hub (Left Menu)", 70f, new Color(0.25f, 0.35f, 0.6f));
            var reloadButton = UIFactory.CreateButton(row, "Reload Scene", 70f);
            UnityEventTools.AddPersistentListener(hubButton.onClick, ctx.hub.GoToHub);
            UnityEventTools.AddPersistentListener(reloadButton.onClick, ctx.hub.Reload);
        }

        // ------------------------------------------------------------------ primitives & materials

        public static Material Mat(string name, Color color, bool transparent = false, Color? emission = null, string shader = "Universal Render Pipeline/Lit", float smoothness = 0.4f, float metallic = 0f)
        {
            var key = name;
            if (s_Materials.TryGetValue(key, out var cached) && cached != null)
                return cached;
            var path = $"{k_MatFolder}/{name}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            var sh = Shader.Find(shader) ?? Shader.Find("Universal Render Pipeline/Lit");
            if (m == null)
            {
                m = new Material(sh);
                AssetDatabase.CreateAsset(m, path);
            }
            else
            {
                m.shader = sh;
            }

            if (m.HasProperty("_BaseColor"))
                m.SetColor("_BaseColor", color);
            if (m.HasProperty("_Color"))
                m.SetColor("_Color", color);
            if (m.HasProperty("_Smoothness"))
                m.SetFloat("_Smoothness", smoothness);
            if (m.HasProperty("_Metallic"))
                m.SetFloat("_Metallic", metallic);
            if (m.HasProperty("_EmissionColor"))
            {
                m.EnableKeyword("_EMISSION");
                m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
                m.SetColor("_EmissionColor", emission ?? Color.black);
            }

            if (transparent && m.HasProperty("_Surface"))
            {
                m.SetFloat("_Surface", 1f);
                m.SetFloat("_Blend", 0f);
                m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
                m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
                m.SetFloat("_ZWrite", 0f);
                m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                m.SetOverrideTag("RenderType", "Transparent");
                m.renderQueue = (int)RenderQueue.Transparent;
            }

            EditorUtility.SetDirty(m);
            s_Materials[key] = m;
            return m;
        }

        public static Material LineMat() => Mat("Line Vertex Color", Color.white, shader: "Universal Render Pipeline/Particles/Unlit");

        public static GameObject Prim(PrimitiveType type, string name, Transform parent, Vector3 position, Vector3 scale, Material mat = null, bool collider = true)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            if (parent != null)
                go.transform.SetParent(parent, false);
            go.transform.position = position;
            go.transform.localScale = scale;
            if (mat != null)
                go.GetComponent<Renderer>().sharedMaterial = mat;
            if (!collider)
                Object.DestroyImmediate(go.GetComponent<Collider>());
            return go;
        }

        public static GameObject Child(PrimitiveType type, string name, Transform parent, Vector3 localPos, Vector3 localScale, Material mat = null, bool collider = true)
        {
            var go = Prim(type, name, parent, Vector3.zero, Vector3.one, mat, collider);
            go.transform.localPosition = localPos;
            go.transform.localRotation = Quaternion.identity;
            go.transform.localScale = localScale;
            return go;
        }

        public static GameObject Empty(string name, Transform parent, Vector3 position, Quaternion? rotation = null)
        {
            var go = new GameObject(name);
            if (parent != null)
                go.transform.SetParent(parent, false);
            go.transform.SetPositionAndRotation(position, rotation ?? Quaternion.identity);
            return go;
        }

        public static GameObject Table(Transform parent, Vector3 position, Vector3 size, string name = "Table")
        {
            var top = Prim(PrimitiveType.Cube, name, parent, position + Vector3.up * (size.y - 0.025f), new Vector3(size.x, 0.05f, size.z), Mat("Table Wood", new Color(0.55f, 0.38f, 0.25f)));
            var legMat = Mat("Table Leg", new Color(0.2f, 0.2f, 0.22f));
            for (var i = 0; i < 4; i++)
            {
                var x = (i % 2 == 0 ? -1 : 1) * (size.x / 2f - 0.05f);
                var z = (i < 2 ? -1 : 1) * (size.z / 2f - 0.05f);
                Prim(PrimitiveType.Cube, "Leg", top.transform, position + new Vector3(x, (size.y - 0.05f) / 2f, z), new Vector3(0.05f, size.y - 0.05f, 0.05f), legMat);
            }

            return top;
        }

        public static TextMeshPro Label(Transform parent, Vector3 position, string text, float size = 1.2f, bool billboard = true, Color? color = null)
        {
            var label = UIFactory.CreateLabel3D(parent, position, text, size, color, billboard);
            label.rectTransform.sizeDelta = new Vector2(1.6f, 0.5f);
            return label;
        }

        /// <summary>Rigidbody + XRGrabInteractable + feedback + reset.</summary>
        public static XRGrabInteractable Grab(GameObject go, XRBaseInteractable.MovementType movement = XRBaseInteractable.MovementType.VelocityTracking,
            bool feedback = true, bool dynamicAttach = true, float mass = 0.5f)
        {
            var rb = (go.TryGetComponent<Rigidbody>(out var existingRigidbody) ? existingRigidbody : go.AddComponent<Rigidbody>());
            rb.mass = mass;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
            var grab = go.AddComponent<XRGrabInteractable>();
            grab.movementType = movement;
            grab.throwOnDetach = true;
            grab.useDynamicAttach = dynamicAttach;
            if (feedback)
                go.AddComponent<InteractionFeedback>();
            go.AddComponent<ResetIfFallen>();
            return grab;
        }

        public static GameObject GrabPrim(PrimitiveType type, string name, Transform parent, Vector3 position, Vector3 scale, Color color,
            XRBaseInteractable.MovementType movement = XRBaseInteractable.MovementType.VelocityTracking)
        {
            var go = Prim(type, name, parent, position, scale, Mat($"Prop {ColorUtility.ToHtmlStringRGB(color)}", color));
            Grab(go, movement);
            return go;
        }

        /// <summary>A poke button (base + cap) facing local +Y. Poke direction is "down" into the base.</summary>
        public static PokeButton PokeButtonAt(Transform parent, Vector3 position, Quaternion rotation, Color color, string label, float size = 0.08f, bool toggle = false)
        {
            var root = Empty($"Poke Button - {label}", parent, position, rotation);
            Child(PrimitiveType.Cylinder, "Base", root.transform, new Vector3(0f, -0.01f, 0f), new Vector3(size * 1.3f, 0.01f, size * 1.3f), Mat("Button Base", new Color(0.15f, 0.15f, 0.18f)), false);
            var cap = Child(PrimitiveType.Cylinder, "Cap", root.transform, new Vector3(0f, 0.012f, 0f), new Vector3(size, 0.012f, size), Mat("Button Cap", Color.white), false);
            var col = root.AddComponent<BoxCollider>();
            col.size = new Vector3(size, 0.05f, size);
            col.center = new Vector3(0f, 0.01f, 0f);
            var interactable = root.AddComponent<XRSimpleInteractable>();
            var poke = root.AddComponent<XRPokeFilter>();
            poke.pokeInteractable = interactable;
            poke.pokeCollider = col;
            poke.pokeConfiguration.Value.pokeDirection = PokeAxis.NegativeY;
            poke.pokeConfiguration.Value.interactionDepthOffset = 0f;
            var button = root.AddComponent<PokeButton>();
            button.cap = cap.transform;
            button.offColor = color;
            button.onColor = Color.Lerp(color, Color.white, 0.6f);
            button.toggle = toggle;
            if (!string.IsNullOrEmpty(label))
            {
                var l = Label(root.transform, Vector3.zero, label, 0.35f, false);
                l.transform.localPosition = new Vector3(0f, 0.03f, 0f);
                l.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                l.rectTransform.sizeDelta = new Vector2(size * 1.2f, size);
                l.enableAutoSizing = true;
                l.fontSizeMin = 0.05f;
                l.fontSizeMax = 0.5f;
                l.color = Color.black;
            }

            return button;
        }

        public static Lamp LampAt(Transform parent, Vector3 position, string name = "Lamp", bool on = true)
        {
            var root = Empty(name, parent, position);
            Child(PrimitiveType.Cylinder, "Pole", root.transform, new Vector3(0f, 0.6f, 0f), new Vector3(0.05f, 0.6f, 0.05f), Mat("Metal Dark", new Color(0.2f, 0.2f, 0.22f), metallic: 0.8f));
            var head = Empty("Head", root.transform, position + Vector3.up * 1.3f);
            var bulb = Child(PrimitiveType.Sphere, "Bulb", head.transform, Vector3.zero, Vector3.one * 0.22f, Mat("Bulb", new Color(1f, 0.9f, 0.7f), emission: Color.black), false);
            var light = Empty("Light", head.transform, head.transform.position).AddComponent<Light>();
            light.type = LightType.Point;
            light.range = 6f;
            light.shadows = LightShadows.None;
            var lamp = root.AddComponent<Lamp>();
            lamp.lightSource = light;
            lamp.bulb = bulb.GetComponent<Renderer>();
            lamp.startOn = on;
            lamp.heightTarget = head.transform;
            lamp.minHeight = 0.6f;
            lamp.maxHeight = 2f;
            return lamp;
        }

        public static GameObject Pedestal(Transform parent, Vector3 position, string label, float height = 0.9f)
        {
            var p = Prim(PrimitiveType.Cylinder, $"Pedestal - {label}", parent, position + Vector3.up * (height / 2f), new Vector3(0.45f, height / 2f, 0.45f), Mat("Pedestal", new Color(0.85f, 0.85f, 0.88f)));
            Label(parent, position + new Vector3(0f, height + 0.45f, 0f), label, 0.6f);
            return p;
        }

        public static GameObject InstantiatePrefab(string path, Transform parent, Vector3 position, Quaternion? rotation = null)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null)
            {
                Debug.LogWarning($"[XRShowcase] Prefab not found: {path}");
                return null;
            }

            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            go.transform.SetPositionAndRotation(position, rotation ?? Quaternion.identity);
            return go;
        }

        public static Transform FindDeep(GameObject root, string name)
        {
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
                if (t.name == name)
                    return t;
            return null;
        }

        public static Canvas Panel(Ctx ctx, string name, Vector3 position, Vector2 size, out RectTransform group, float spacing = 10f)
        {
            var head = new Vector3(0f, position.y, 0f);
            var dir = position - head;
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.01f)
                dir = Vector3.forward;
            var canvas = UIFactory.CreateWorldCanvas(name, ctx.content, position, Quaternion.LookRotation(dir), size);
            group = UIFactory.CreateVerticalGroup(canvas.transform, spacing, 24);
            return canvas;
        }

        public static GameObject SavePrefab(GameObject go, string name)
        {
            var path = $"{k_PrefabFolder}/{name}.prefab";
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
            return prefab;
        }
    }
}
