using System;
using TMPro;
using Unity.XR.CompositionLayers;
using Unity.XR.CompositionLayers.Extensions;
using Unity.XR.CompositionLayers.Layers;
using UnityEditor;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using Object = UnityEngine.Object;

namespace XRShowcase.Editor
{
    public static partial class ShowcaseBuilder
    {
        // ------------------------------------------------------------------ Hands

        static void BuildHandTracking(Ctx ctx)
        {
            var table = Table(ctx.content, new Vector3(0f, 0f, 0.9f), new Vector3(1.6f, 0.8f, 0.7f));
            var top = table.transform.position + Vector3.up * 0.03f;
            InstantiatePrefab($"{HandsDemoPrefabs}/PokeButton.prefab", ctx.content, top + new Vector3(-0.55f, 0f, 0f));
            InstantiatePrefab($"{HandsDemoPrefabs}/Cube.prefab", ctx.content, top + new Vector3(-0.2f, 0.06f, 0f));
            InstantiatePrefab($"{HandsDemoPrefabs}/Cylinder.prefab", ctx.content, top + new Vector3(0.05f, 0.06f, 0f));
            InstantiatePrefab($"{HandsDemoPrefabs}/SimpleSocket.prefab", ctx.content, top + new Vector3(0.35f, 0f, 0.15f));
            InstantiatePrefab($"{HandsDemoPrefabs}/SimpleSocketShape.prefab", ctx.content, top + new Vector3(0.6f, 0.06f, -0.1f));
            Label(ctx.content, top + new Vector3(0f, 0.55f, 0.2f), "Hands Interaction Demo props: pinch to grab, poke to press", 0.5f);

            // Our own interactables work with hands too.
            for (var i = 0; i < 3; i++)
                PokeButtonAt(ctx.content, top + new Vector3(-0.4f + i * 0.4f, 0.02f, -0.25f), Quaternion.identity, Color.HSVToRGB(i / 3f, 0.6f, 1f), $"{i + 1}", 0.09f, true);

            var canvas = Panel(ctx, "Hand Info", new Vector3(1.5f, 1.45f, 1.6f), new Vector2(1000f, 720f), out var g);
            var text = UIFactory.CreateText(g, "...", 24f, UIFactory.TextColor, TextAlignmentOptions.TopLeft, FontStyles.Normal, 420f);
            canvas.gameObject.AddComponent<TrackingInfoDisplay>().output = text;
            var gestures = UIFactory.CreateText(g, "...", 24f, UIFactory.TextColor, TextAlignmentOptions.TopLeft, FontStyles.Normal, 200f);
            canvas.gameObject.AddComponent<HandPoseDetector>().display = gestures;
        }

        static void BuildHandGestures(Ctx ctx)
        {
            var gesturePrefab = "Assets/Samples/XR Hands/1.10.0/Gestures/Examples/Prefabs/Gesture Detection.prefab";
            var gd = InstantiatePrefab(gesturePrefab, ctx.content, new Vector3(0f, 1.3f, 1.6f));
            Label(ctx.content, new Vector3(0f, 2.3f, 1.6f), "XR Hands sample: hand shapes & poses (thumbs up, shaka, fist...)", 0.55f);

            var canvas = Panel(ctx, "Pose Detector", new Vector3(1.6f, 1.4f, 1.4f), new Vector2(900f, 380f), out var g);
            UIFactory.CreateText(g, "Custom joint-based detector (HandPoseDetector)", 28f, UIFactory.AccentColor, TextAlignmentOptions.TopLeft, FontStyles.Bold, 40f);
            var text = UIFactory.CreateText(g, "...", 24f, UIFactory.TextColor, TextAlignmentOptions.TopLeft, FontStyles.Normal, 250f);
            canvas.gameObject.AddComponent<HandPoseDetector>().display = text;

            var gestures = new[] { HandGesture.Pinch, HandGesture.Fist, HandGesture.Point, HandGesture.OpenPalm, HandGesture.ThumbsUp, HandGesture.PalmUp };
            for (var i = 0; i < gestures.Length; i++)
            {
                var pos = new Vector3(-1.25f + i * 0.5f, 0.9f, 2.6f);
                Pedestal(ctx.content, pos + Vector3.down * 0.9f, gestures[i].ToString(), 0.75f);
                var orb = Prim(PrimitiveType.Sphere, $"Indicator {gestures[i]}", ctx.content, pos + Vector3.up * 0.0f, Vector3.one * 0.22f, Mat("Indicator", new Color(0.25f, 0.25f, 0.3f)), false);
                orb.AddComponent<GestureIndicator>().gesture = gestures[i];
            }
        }

        // ------------------------------------------------------------------ Mixed reality

        [Flags]
        enum ARFeatures
        {
            None = 0,
            Planes = 1,
            Anchors = 2,
            BoundingBoxes = 4,
            Meshing = 8,
            Occlusion = 16,
            Raycasts = 32,
        }

        static void MRSetup(Ctx ctx, ARFeatures features, bool startPassthrough = true)
        {
            new GameObject("AR Session").AddComponent<ARSession>();
            var originGo = ctx.rig;
            if (ctx.camera != null)
            {
                ctx.camera.gameObject.AddComponent<ARCameraManager>();
                if ((features & ARFeatures.Occlusion) != 0)
                {
                    var occ = ctx.camera.gameObject.AddComponent<AROcclusionManager>();
                    occ.requestedEnvironmentDepthMode = UnityEngine.XR.ARSubsystems.EnvironmentDepthMode.Fastest;
                    ctx.camera.gameObject.AddComponent<ARShaderOcclusion>();
                }
            }

            if ((features & ARFeatures.Planes) != 0)
                originGo.AddComponent<ARPlaneManager>().planePrefab = PlanePrefab();
            if ((features & ARFeatures.Anchors) != 0)
                originGo.AddComponent<ARAnchorManager>();
            if ((features & ARFeatures.BoundingBoxes) != 0)
                originGo.AddComponent<ARBoundingBoxManager>().boundingBoxPrefab = BoxPrefab();
            if ((features & ARFeatures.Raycasts) != 0)
                originGo.AddComponent<ARRaycastManager>();
            if ((features & ARFeatures.Meshing) != 0)
            {
                var meshing = new GameObject("Meshing");
                meshing.transform.SetParent(originGo.transform, false);
                var mm = meshing.AddComponent<ARMeshManager>();
                mm.meshPrefab = MeshPrefab().GetComponent<MeshFilter>();
            }

            // Virtual environment shown when passthrough is off.
            var pc = new GameObject("Passthrough Controller").AddComponent<PassthroughController>();
            pc.transform.SetParent(ctx.content, false);
            pc.virtualEnvironment = ctx.environment.gameObject;
            pc.startInPassthrough = startPassthrough;

            // Status panel.
            var canvas = Panel(ctx, "MR Status", new Vector3(1.55f, 1.45f, 1.2f), new Vector2(760f, 640f), out var g, 8f);
            UIFactory.CreateText(g, "MIXED REALITY STATUS", 30f, UIFactory.AccentColor, TextAlignmentOptions.Center, FontStyles.Bold, 44f);
            var status = UIFactory.CreateText(g, "...", 24f, UIFactory.TextColor, TextAlignmentOptions.TopLeft, FontStyles.Normal, 260f);
            var panel = canvas.gameObject.AddComponent<SceneUnderstandingPanel>();
            panel.status = status;
            pc.passthroughToggle = UIFactory.CreateToggle(g, "Passthrough (or press B)", startPassthrough);
            pc.environmentToggle = UIFactory.CreateToggle(g, "Virtual room", !startPassthrough);
            if ((features & (ARFeatures.Planes | ARFeatures.BoundingBoxes | ARFeatures.Meshing)) != 0)
                panel.visualsToggle = UIFactory.CreateToggle(g, "Show scene visualisation", true);
            if ((features & ARFeatures.Occlusion) != 0)
                panel.occlusionToggle = UIFactory.CreateToggle(g, "Depth occlusion", true);
            UIFactory.CreateText(g, "<size=80%><color=#aaa>Requires Quest 3/3S/Pro, a completed Space Setup and the scene/spatial data permission.</color></size>", 22f, UIFactory.MutedTextColor, TextAlignmentOptions.TopLeft, FontStyles.Normal, 70f);
            InstantiatePrefab(XriSamples + "/Starter Assets/Prefabs/Permissions Manager.prefab", ctx.content, Vector3.zero);
        }

        static GameObject s_PlanePrefab;
        static GameObject s_BoxPrefab;
        static GameObject s_MeshPrefab;

        static GameObject PlanePrefab()
        {
            if (s_PlanePrefab != null)
                return s_PlanePrefab;
            var go = new GameObject("AR Plane (Labelled)");
            go.AddComponent<ARPlane>();
            go.AddComponent<MeshFilter>();
            go.AddComponent<MeshRenderer>().sharedMaterial = Mat("AR Plane", new Color(1f, 1f, 1f, 0.3f), true);
            go.AddComponent<MeshCollider>();
            go.AddComponent<ARPlaneMeshVisualizer>();
            var label = UIFactory.CreateLabel3D(go.transform, Vector3.zero, "Plane", 0.5f, null, true);
            var l = go.AddComponent<PlaneClassificationLabel>();
            l.label = label;
            l.planeRenderer = go.GetComponent<MeshRenderer>();
            s_PlanePrefab = SavePrefab(go, "AR Plane Labelled");
            return s_PlanePrefab;
        }

        static GameObject BoxPrefab()
        {
            if (s_BoxPrefab != null)
                return s_BoxPrefab;
            var go = new GameObject("AR Bounding Box (Labelled)");
            go.AddComponent<ARBoundingBox>();
            var visual = Child(PrimitiveType.Cube, "Visual", go.transform, Vector3.zero, Vector3.one, Mat("AR Box", new Color(1f, 0.6f, 0.2f, 0.25f), true));
            var label = UIFactory.CreateLabel3D(go.transform, Vector3.zero, "Box", 0.6f, null, true);
            var l = go.AddComponent<BoundingBoxLabel>();
            l.visual = visual.transform;
            l.label = label;
            s_BoxPrefab = SavePrefab(go, "AR Bounding Box Labelled");
            return s_BoxPrefab;
        }

        static GameObject MeshPrefab()
        {
            if (s_MeshPrefab != null)
                return s_MeshPrefab;
            var go = new GameObject("AR Mesh Chunk");
            go.AddComponent<MeshFilter>();
            go.AddComponent<MeshRenderer>().sharedMaterial = Mat("AR Mesh", new Color(0.3f, 0.8f, 1f, 0.25f), true);
            var col = go.AddComponent<MeshCollider>();
            col.sharedMaterial = Bouncy();
            s_MeshPrefab = SavePrefab(go, "AR Mesh Chunk");
            return s_MeshPrefab;
        }

        static PhysicsMaterial Bouncy()
        {
            var path = $"{k_MatFolder}/Bouncy.physicMaterial";
            var pm = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(path);
            if (pm != null)
                return pm;
            pm = new PhysicsMaterial("Bouncy") { bounciness = 0.75f, bounceCombine = PhysicsMaterialCombine.Maximum, dynamicFriction = 0.3f, staticFriction = 0.3f };
            AssetDatabase.CreateAsset(pm, path);
            return pm;
        }

        static GameObject MarkerTemplate(Ctx ctx, string name, Color color)
        {
            var root = Empty(name, ctx.content, new Vector3(0f, -10f, 0f));
            Child(PrimitiveType.Cylinder, "Base", root.transform, new Vector3(0f, 0.005f, 0f), new Vector3(0.2f, 0.005f, 0.2f), Mat($"Marker {name}", color, emission: color * 0.4f), false);
            Child(PrimitiveType.Cube, "Pin", root.transform, new Vector3(0f, 0.15f, 0f), new Vector3(0.03f, 0.3f, 0.03f), Mat($"Marker {name}", color), false);
            Child(PrimitiveType.Sphere, "Head", root.transform, new Vector3(0f, 0.32f, 0f), Vector3.one * 0.08f, Mat($"Marker {name}", color), false);
            var l = UIFactory.CreateLabel3D(root.transform, Vector3.zero, "anchor", 0.35f, null, true);
            l.transform.localPosition = new Vector3(0f, 0.45f, 0f);
            root.SetActive(false);
            return root;
        }

        static void BuildPassthrough(Ctx ctx)
        {
            MRSetup(ctx, ARFeatures.None);
            var table = Table(ctx.content, new Vector3(0f, 0f, 0.8f), new Vector3(1f, 0.75f, 0.5f));
            for (var i = 0; i < 4; i++)
                GrabPrim(i % 2 == 0 ? PrimitiveType.Cube : PrimitiveType.Sphere, "MR Toy", ctx.content, table.transform.position + new Vector3(-0.3f + i * 0.2f, 0.1f, 0f), Vector3.one * 0.1f, Color.HSVToRGB(i / 4f, 0.7f, 1f));
            var portal = Prim(PrimitiveType.Cube, "Floating Sculpture", ctx.content, new Vector3(0f, 1.6f, 2f), Vector3.one * 0.4f, Mat("Sculpture", new Color(0.6f, 0.3f, 1f), emission: new Color(0.2f, 0.1f, 0.4f), metallic: 0.5f), false);
            portal.AddComponent<Spinner>().axis = new Vector3(0.3f, 1f, 0.2f);
            portal.AddComponent<Floater>();
        }

        static void BuildPlanes(Ctx ctx)
        {
            MRSetup(ctx, ARFeatures.Planes | ARFeatures.Raycasts);
            var placer = new GameObject("Ray Placer").AddComponent<RayPlacer>();
            placer.transform.SetParent(ctx.content, false);
            var template = Prim(PrimitiveType.Cube, "Dropped Block", ctx.content, new Vector3(0f, -10f, 0f), Vector3.one * 0.12f, Mat("Dropped", new Color(1f, 0.6f, 0.2f)));
            template.transform.localScale = Vector3.one * 0.12f;
            Grab(template);
            template.SetActive(false);
            placer.template = template;
            placer.alignToSurface = true;
        }

        static void BuildBoundingBoxes(Ctx ctx)
        {
            MRSetup(ctx, ARFeatures.BoundingBoxes | ARFeatures.Planes);
            var launcher = new GameObject("Ball Launcher").AddComponent<BallLauncher>();
            launcher.transform.SetParent(ctx.content, false);
            launcher.ballMaterial = Mat("Ball", Color.white);
            launcher.bouncy = Bouncy();
            Label(ctx.content, new Vector3(0f, 2f, 1.5f), "Press A to throw balls at your furniture", 0.5f);
        }

        static void BuildAnchors(Ctx ctx)
        {
            MRSetup(ctx, ARFeatures.Anchors | ARFeatures.Planes | ARFeatures.Raycasts);
            var placer = new GameObject("Ray Placer").AddComponent<RayPlacer>();
            placer.transform.SetParent(ctx.content, false);
            var canvas = Panel(ctx, "Anchors Panel", new Vector3(0f, 1.3f, 1.6f), new Vector2(900f, 520f), out var g, 10f);
            UIFactory.CreateText(g, "SPATIAL ANCHORS", 34f, UIFactory.AccentColor, TextAlignmentOptions.Center, FontStyles.Bold, 48f);
            var status = UIFactory.CreateText(g, "...", 26f, UIFactory.TextColor, TextAlignmentOptions.TopLeft, FontStyles.Normal, 150f);
            var row1 = UIFactory.CreateHorizontalGroup(g, 80f, 14f);
            var demo = canvas.gameObject.AddComponent<AnchorDemo>();
            demo.saveButton = UIFactory.CreateButton(row1, "Save all", 80f, new Color(0.2f, 0.45f, 0.3f));
            demo.loadButton = UIFactory.CreateButton(row1, "Load saved", 80f, new Color(0.2f, 0.35f, 0.6f));
            var row2 = UIFactory.CreateHorizontalGroup(g, 80f, 14f);
            demo.eraseButton = UIFactory.CreateButton(row2, "Erase saved", 80f, new Color(0.55f, 0.2f, 0.2f));
            demo.clearButton = UIFactory.CreateButton(row2, "Clear scene", 80f);
            demo.status = status;
            demo.placer = placer;
            demo.markerTemplate = MarkerTemplate(ctx, "Anchor Marker", new Color(0.3f, 1f, 0.5f));
        }

        static void BuildMeshing(Ctx ctx)
        {
            MRSetup(ctx, ARFeatures.Meshing);
            var launcher = new GameObject("Ball Launcher").AddComponent<BallLauncher>();
            launcher.transform.SetParent(ctx.content, false);
            launcher.ballMaterial = Mat("Ball", Color.white);
            launcher.bouncy = Bouncy();
            Label(ctx.content, new Vector3(0f, 2f, 1.5f), "Press A to throw bouncy balls at the room mesh", 0.5f);
        }

        static void BuildOcclusion(Ctx ctx)
        {
            MRSetup(ctx, ARFeatures.Occlusion);
            var occMat = Mat("Occlusion Lit", new Color(0.3f, 0.7f, 1f), shader: "XRShowcase/OcclusionLit");
            var occMat2 = Mat("Occlusion Lit Orange", new Color(1f, 0.55f, 0.2f), shader: "XRShowcase/OcclusionLit");
            for (var i = 0; i < 6; i++)
            {
                var a = i / 6f * Mathf.PI * 2f;
                Prim(PrimitiveType.Cylinder, "Occludable Pillar", ctx.content, new Vector3(Mathf.Cos(a) * 1.8f, 1f, Mathf.Sin(a) * 1.8f + 1f), new Vector3(0.2f, 1f, 0.2f), i % 2 == 0 ? occMat : occMat2, false);
            }

            var cube = Prim(PrimitiveType.Cube, "Floating Cube (hand occludes it)", ctx.content, new Vector3(0f, 1.2f, 0.6f), Vector3.one * 0.2f, occMat2, false);
            cube.AddComponent<Spinner>();
            Label(ctx.content, new Vector3(0f, 1.6f, 0.6f), "Put your hand in front of the cube", 0.4f);
        }

        static void BuildSharedAnchors(Ctx ctx)
        {
            MRSetup(ctx, ARFeatures.Anchors | ARFeatures.Planes);
            var placer = new GameObject("Ray Placer").AddComponent<RayPlacer>();
            placer.transform.SetParent(ctx.content, false);
            var canvas = Panel(ctx, "Colocation Panel", new Vector3(0f, 1.3f, 1.6f), new Vector2(900f, 480f), out var g, 10f);
            UIFactory.CreateText(g, "COLOCATION & SHARED ANCHORS", 32f, UIFactory.AccentColor, TextAlignmentOptions.Center, FontStyles.Bold, 46f);
            var status = UIFactory.CreateText(g, "...", 26f, UIFactory.TextColor, TextAlignmentOptions.TopLeft, FontStyles.Normal, 170f);
            var row = UIFactory.CreateHorizontalGroup(g, 80f, 14f);
            var demo = canvas.gameObject.AddComponent<SharedAnchorsDemo>();
            demo.hostButton = UIFactory.CreateButton(row, "Host", 80f, new Color(0.2f, 0.45f, 0.3f));
            demo.joinButton = UIFactory.CreateButton(row, "Join", 80f, new Color(0.2f, 0.35f, 0.6f));
            demo.stopButton = UIFactory.CreateButton(row, "Stop", 80f, new Color(0.5f, 0.2f, 0.2f));
            demo.status = status;
            demo.placer = placer;
            demo.sharedObjectTemplate = MarkerTemplate(ctx, "Shared Marker", new Color(1f, 0.4f, 0.9f));
        }

        // ------------------------------------------------------------------ Platform & rendering

        static void BuildCompositionLayers(Ctx ctx)
        {
            const int contentLayer = 31;
            var rtPath = $"{k_Generated}/CompositionLayerContent.renderTexture";
            var rt = AssetDatabase.LoadAssetAtPath<RenderTexture>(rtPath);
            if (rt == null)
            {
                rt = new RenderTexture(1024, 1024, 16, RenderTextureFormat.ARGB32) { name = "CompositionLayerContent", antiAliasing = 4 };
                AssetDatabase.CreateAsset(rt, rtPath);
            }

            // Off-screen content rendered into the render texture.
            var studio = Empty("Layer Content Studio", ctx.content, new Vector3(0f, -50f, 0f));
            var cam = Empty("Layer Content Camera", studio.transform, new Vector3(0f, -50f, -1f)).AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 0.5f;
            cam.cullingMask = 1 << contentLayer;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.05f, 0.06f, 0.1f, 1f);
            cam.targetTexture = rt;
            var canvas = UIFactory.CreateWorldCanvas("Layer Content Canvas", studio.transform, new Vector3(0f, -50f, 0f), Quaternion.identity, new Vector2(1000f, 1000f), false);
            SetLayer(canvas.gameObject, contentLayer);
            var g = UIFactory.CreateVerticalGroup(canvas.transform, 6f, 30);
            SetLayer(g.gameObject, contentLayer);
            UIFactory.CreateText(g, "Composition Layers", 64f, UIFactory.AccentColor, TextAlignmentOptions.Center, FontStyles.Bold, 80f);
            var body = "";
            for (var i = 0; i < 14; i++)
                body += $"Line {i + 1:00}: small text is where compositor layers shine - sampled once by the runtime, no double resampling.\n";
            UIFactory.CreateText(g, body, 22f, UIFactory.TextColor, TextAlignmentOptions.TopLeft, FontStyles.Normal, 820f);
            SetLayer(canvas.gameObject, contentLayer);
            if (ctx.camera != null)
                ctx.camera.cullingMask &= ~(1 << contentLayer);

            // 1) Regular mesh quad showing the same texture (for comparison).
            var quad = Prim(PrimitiveType.Quad, "Regular Mesh Quad", ctx.content, new Vector3(-1.1f, 1.5f, 2f), Vector3.one * 0.9f, null, false);
            var unlit = Mat("RT Unlit", Color.white, shader: "Universal Render Pipeline/Unlit");
            unlit.SetTexture("_BaseMap", rt);
            quad.GetComponent<Renderer>().sharedMaterial = unlit;
            Label(ctx.content, new Vector3(-1.1f, 2.1f, 2f), "Regular mesh (eye buffer)", 0.45f);

            // 2) Quad composition layer and 3) cylinder composition layer.
            TryCompositionLayer(ctx, "Quad Composition Layer", new Vector3(0f, 1.5f, 2f), typeof(QuadLayerData), rt, 1);
            Label(ctx.content, new Vector3(0f, 2.1f, 2f), "Quad layer (compositor)", 0.45f);
            TryCompositionLayer(ctx, "Cylinder Composition Layer", new Vector3(1.2f, 1.5f, 1.8f), typeof(CylinderLayerData), rt, 2);
            Label(ctx.content, new Vector3(1.2f, 2.1f, 1.8f), "Cylinder layer (compositor)", 0.45f);
        }

        static void TryCompositionLayer(Ctx ctx, string name, Vector3 position, Type dataType, Texture texture, int order)
        {
            try
            {
                var go = Empty(name, ctx.content, position);
                go.transform.localScale = Vector3.one * 0.9f;
                var layer = go.AddComponent<CompositionLayer>();
                layer.ChangeLayerDataType(dataType.FullName);
                layer.Order = order;
                var tex = go.AddComponent<TexturesExtension>();
                tex.sourceTexture = TexturesExtension.SourceTextureEnum.LocalTexture;
                tex.LeftTexture = texture;
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[XRShowcase] Could not create {name}: {e.Message}");
            }
        }

        static void SetLayer(GameObject go, int layer)
        {
            go.layer = layer;
            foreach (Transform t in go.transform)
                SetLayer(t.gameObject, layer);
        }

        static void BuildDisplay(Ctx ctx)
        {
            var canvas = Panel(ctx, "Display Panel", new Vector3(0.4f, 1.4f, 1.6f), new Vector2(1000f, 900f), out var g, 10f);
            UIFactory.CreateText(g, "DISPLAY & PERFORMANCE", 36f, UIFactory.AccentColor, TextAlignmentOptions.Center, FontStyles.Bold, 50f);
            var panel = canvas.gameObject.AddComponent<DisplaySettingsPanel>();
            panel.status = UIFactory.CreateText(g, "...", 26f, UIFactory.TextColor, TextAlignmentOptions.TopLeft, FontStyles.Normal, 230f);
            UIFactory.CreateText(g, "Refresh rate", 24f, UIFactory.MutedTextColor, TextAlignmentOptions.TopLeft, FontStyles.Normal, 30f);
            panel.refreshRateButtons = UIFactory.CreateHorizontalGroup(g, 70f, 10f);
            panel.foveationSlider = UIFactory.CreateSlider(g, "Foveated rendering level (0 = off, 1 = high)", 0f, 1f, 0f);
            panel.resolutionSlider = UIFactory.CreateSlider(g, "Eye texture resolution scale", 0.5f, 1.5f, 1f);
            panel.boundaryToggle = UIFactory.CreateToggle(g, "Suppress boundary (passthrough apps only)", false);

            // Stress content so changes are visible in frame time.
            var mat = Mat("Stress", new Color(0.8f, 0.8f, 0.9f), metallic: 0.5f, smoothness: 0.8f);
            var root = Empty("Stress Content", ctx.content, Vector3.zero);
            for (var i = 0; i < 400; i++)
            {
                var a = i * 0.39f;
                var r = 3f + (i % 20) * 0.15f;
                var s = Prim(PrimitiveType.Sphere, "Stress Sphere", root.transform, new Vector3(Mathf.Cos(a) * r, 0.3f + (i % 13) * 0.25f, Mathf.Sin(a) * r), Vector3.one * 0.15f, mat, false);
            }

            root.AddComponent<Spinner>().degreesPerSecond = 5f;
        }
    }
}
