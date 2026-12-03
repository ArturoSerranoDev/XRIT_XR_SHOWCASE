using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Climbing;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Comfort;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;

namespace XRShowcase.Editor
{
    public static partial class ShowcaseBuilder
    {
        static void BuildWorldSpaceUI(Ctx ctx)
        {
            var canvas = Panel(ctx, "uGUI Demo Panel", new Vector3(0.3f, 1.4f, 1.6f), new Vector2(900f, 1000f), out var g, 12f);
            UIFactory.CreateText(g, "World-space uGUI", 42f, UIFactory.AccentColor, TextAlignmentOptions.Center, FontStyles.Bold, 56f);
            var ctrl = canvas.gameObject.AddComponent<UIDemoController>();
            ctrl.lightToggle = UIFactory.CreateToggle(g, "Spot light on", true);
            ctrl.hueSlider = UIFactory.CreateSlider(g, "Colour (hue)", 0f, 1f, 0.1f);
            ctrl.speedSlider = UIFactory.CreateSlider(g, "Rotation speed", 0f, 360f, 30f);
            UIFactory.CreateText(g, "Shape to spawn", 24f, UIFactory.MutedTextColor, TextAlignmentOptions.TopLeft, FontStyles.Normal, 30f);
            ctrl.shapeDropdown = UIFactory.CreateDropdown(g, new[] { "Cube", "Sphere", "Capsule", "Cylinder" });
            ctrl.nameField = UIFactory.CreateInputField(g, "Optional name (system keyboard)");
            var row = UIFactory.CreateHorizontalGroup(g, 80f, 16f);
            ctrl.spawnButton = UIFactory.CreateButton(row, "Spawn", 80f, new Color(0.2f, 0.5f, 0.3f));
            ctrl.clearButton = UIFactory.CreateButton(row, "Clear", 80f, new Color(0.5f, 0.2f, 0.2f));
            ctrl.status = UIFactory.CreateText(g, string.Empty, 26f, UIFactory.TextColor, TextAlignmentOptions.Center, FontStyles.Italic, 40f);

            var spot = Empty("Spot Light", ctx.content, new Vector3(1.6f, 2.8f, 1.8f), Quaternion.Euler(90f, 0f, 0f)).AddComponent<Light>();
            spot.type = LightType.Spot;
            spot.range = 6f;
            spot.spotAngle = 50f;
            spot.intensity = 4f;
            var pedestal = Pedestal(ctx.content, new Vector3(1.6f, 0f, 1.8f), "Controlled by UI");
            var spinnerGo = Prim(PrimitiveType.Cube, "UI Spinner", ctx.content, new Vector3(1.6f, 1.25f, 1.8f), Vector3.one * 0.3f, Mat("Spinner", Color.white));
            ctrl.spinner = spinnerGo.AddComponent<Spinner>();
            ctrl.spinnerRenderer = spinnerGo.GetComponent<Renderer>();
            ctrl.targetLight = spot;
            ctrl.spawnPoint = Empty("Spawn Point", ctx.content, new Vector3(0.9f, 1.3f, 1.2f)).transform;
            ctrl.spawnMaterial = Mat("Spawned", Color.white);
            Table(ctx.content, new Vector3(0.9f, 0f, 1.2f), new Vector3(0.8f, 0.8f, 0.6f));

            InstantiatePrefab($"{StarterPrefabs}/UI Sample.prefab", ctx.content, new Vector3(-2.4f, 0f, 2f), Quaternion.Euler(0f, -45f, 0f));
            Label(ctx.content, new Vector3(-2.4f, 2.3f, 2f), "XRI Starter: UI Sample\n(scroll views, dropdowns, toggles)", 0.5f);
        }

        static void BuildUIToolkit(Ctx ctx)
        {
            var ws = XriSamples + "/World Space UI/Prefabs";
            InstantiatePrefab($"{ws}/UI Toolkit Grab UI.prefab", ctx.content, new Vector3(-0.6f, 1.4f, 1.4f), Quaternion.Euler(0f, -15f, 0f));
            InstantiatePrefab($"{ws}/UGUI Grab UI.prefab", ctx.content, new Vector3(0.6f, 1.4f, 1.4f), Quaternion.Euler(0f, 15f, 0f));
            InstantiatePrefab($"{ws}/UI Toolkit Button With Event.prefab", ctx.content, new Vector3(-1.6f, 1.3f, 1.8f), Quaternion.Euler(0f, -40f, 0f));
            InstantiatePrefab($"{ws}/UI Toolkit Scrollview.prefab", ctx.content, new Vector3(1.7f, 1.4f, 1.8f), Quaternion.Euler(0f, 40f, 0f));
            InstantiatePrefab($"{ws}/UI Toolkit Input Field.prefab", ctx.content, new Vector3(0f, 0.95f, 1.2f), Quaternion.Euler(20f, 0f, 0f));
            Label(ctx.content, new Vector3(0f, 2.2f, 1.6f), "Grab the windows by their handles. Select an input field to type.", 0.55f);

            var kb = XriSamples + "/Spatial Keyboard/Prefabs";
            InstantiatePrefab($"{kb}/XRI Global Keyboard Manager.prefab", ctx.content, Vector3.zero);
            InstantiatePrefab($"{kb}/Input Field Global Keyboard.prefab", ctx.content, new Vector3(-0.5f, 0.85f, 2.6f));
            InstantiatePrefab($"{kb}/Input Field World Keyboard.prefab", ctx.content, new Vector3(0.9f, 0.85f, 2.6f));
            Label(ctx.content, new Vector3(0f, 1.8f, 2.6f), "Spatial Keyboard: global keyboard (follows you) vs world keyboard", 0.5f);
        }

        static void BuildTeleport(Ctx ctx)
        {
            // Raised platforms that are teleport areas.
            var platformMat = Mat("Platform", new Color(0.4f, 0.6f, 0.85f));
            for (var i = 0; i < 4; i++)
            {
                var pos = new Vector3(-6f + i * 4f, 0.3f + i * 0.4f, 7f);
                var p = Prim(PrimitiveType.Cube, $"Platform {i + 1}", ctx.content, pos, new Vector3(2.5f, 0.6f + i * 0.8f, 2.5f), platformMat);
                p.transform.position = new Vector3(pos.x, (0.6f + i * 0.8f) / 2f, pos.z);
                p.AddComponent<TeleportationArea>().interactionLayers = TeleportLayerMask;
            }

            Label(ctx.content, new Vector3(0f, 3.5f, 7f), "Teleportation Areas (any point on the surface)", 0.8f);

            // Anchors with fixed orientation facing a monument.
            var monument = Prim(PrimitiveType.Cylinder, "Monument", ctx.content, new Vector3(0f, 2f, -8f), new Vector3(1f, 2f, 1f), Mat("Monument", new Color(0.9f, 0.8f, 0.5f), emission: new Color(0.2f, 0.15f, 0f)));
            for (var i = 0; i < 5; i++)
            {
                var a = Mathf.Lerp(-60f, 60f, i / 4f) * Mathf.Deg2Rad;
                var pos = monument.transform.position + new Vector3(Mathf.Sin(a) * 5f, -2f, Mathf.Cos(a) * 5f);
                var rot = Quaternion.LookRotation(new Vector3(monument.transform.position.x - pos.x, 0f, monument.transform.position.z - pos.z));
                var anchorGo = InstantiatePrefab($"{StarterPrefabs}/Teleport/Teleport Anchor.prefab", ctx.content, pos, rot);
                if (anchorGo == null)
                {
                    anchorGo = Prim(PrimitiveType.Cylinder, "Teleport Anchor", ctx.content, pos, new Vector3(1f, 0.02f, 1f), Mat("Anchor", new Color(0.3f, 0.8f, 1f)));
                    anchorGo.transform.rotation = rot;
                    var anchor = anchorGo.AddComponent<TeleportationAnchor>();
                    anchor.interactionLayers = TeleportLayerMask;
                    anchor.matchOrientation = MatchOrientation.TargetUpAndForward;
                }
            }

            Label(ctx.content, monument.transform.position + new Vector3(0f, 2.8f, 0f), "Teleportation Anchors (behind you)\nThey snap your position AND rotation.", 0.8f);

            InstantiatePrefab($"{StarterPrefabs}/Teleportation Environment.prefab", ctx.content, new Vector3(10f, 0f, 0f), Quaternion.Euler(0f, -90f, 0f));
            Label(ctx.content, new Vector3(9f, 3f, 0f), "XRI Starter teleport environment\n(multi-anchor volume, blocked areas)", 0.8f);
        }

        static void AddVignette(Ctx ctx)
        {
            if (ctx.camera == null)
                return;
            var v = InstantiatePrefab(XriSamples + "/Starter Assets/TunnelingVignette/TunnelingVignette.prefab", ctx.camera.transform, ctx.camera.transform.position, ctx.camera.transform.rotation);
            if (v == null)
                return;
            v.transform.localPosition = Vector3.zero;
            v.transform.localRotation = Quaternion.identity;
            if (v.GetComponent<TunnelingVignetteController>() != null)
                v.AddComponent<VignetteAutoSetup>();
        }

        static LocomotionPanel LocomotionSettings(Ctx ctx, Vector3 position, bool withGrabMove = false, bool withJump = false)
        {
            var canvas = Panel(ctx, "Locomotion Settings", position, new Vector2(800f, withGrabMove || withJump ? 820f : 640f), out var g, 10f);
            UIFactory.CreateText(g, "LOCOMOTION SETTINGS", 36f, UIFactory.AccentColor, TextAlignmentOptions.Center, FontStyles.Bold, 50f);
            var panel = canvas.gameObject.AddComponent<LocomotionPanel>();
            panel.smoothMoveToggle = UIFactory.CreateToggle(g, "Smooth move (left stick)", true);
            panel.smoothTurnToggle = UIFactory.CreateToggle(g, "Smooth turn (else snap turn)", false);
            panel.vignetteToggle = UIFactory.CreateToggle(g, "Comfort tunneling vignette", false);
            panel.moveSpeedSlider = UIFactory.CreateSlider(g, "Move speed (m/s)", 0.5f, 6f, 2.5f);
            panel.turnSpeedSlider = UIFactory.CreateSlider(g, "Smooth turn speed (deg/s)", 30f, 180f, 60f);
            if (withGrabMove)
            {
                panel.grabMoveToggle = UIFactory.CreateToggle(g, "Grab Move (hold grip in the air)", true);
                panel.grabScaleToggle = UIFactory.CreateToggle(g, "Two-handed scaling", true);
                panel.grabMove = true;
                panel.grabScale = true;
            }

            if (withJump)
            {
                panel.gravityToggle = UIFactory.CreateToggle(g, "Gravity", true);
                panel.jumpHeightSlider = UIFactory.CreateSlider(g, "Jump height (m)", 0.3f, 2.5f, 1.25f);
            }

            return panel;
        }

        static void BuildMoveTurn(Ctx ctx)
        {
            AddVignette(ctx);
            var panel = LocomotionSettings(ctx, new Vector3(-1.4f, 1.4f, 1.6f));
            panel.vignette = true;
            panel.teleport = false;

            // A slalom course with cones and a ramp.
            var cone = Mat("Cone", new Color(1f, 0.5f, 0.1f));
            for (var i = 0; i < 10; i++)
                Prim(PrimitiveType.Cylinder, "Slalom Pole", ctx.content, new Vector3((i % 2 == 0 ? -1f : 1f), 0.75f, 4f + i * 2.5f), new Vector3(0.15f, 0.75f, 0.15f), cone);
            var ramp = Prim(PrimitiveType.Cube, "Ramp", ctx.content, new Vector3(4f, 0.5f, 10f), new Vector3(3f, 0.2f, 8f), Mat("Ramp", new Color(0.6f, 0.6f, 0.65f)));
            ramp.transform.rotation = Quaternion.Euler(-12f, 0f, 0f);
            Prim(PrimitiveType.Cube, "Ramp Top", ctx.content, new Vector3(4f, 0.9f, 16f), new Vector3(3f, 1.8f, 4f), Mat("Ramp", Color.gray));
            Label(ctx.content, new Vector3(0f, 2f, 4f), "Slalom: walk with the LEFT stick, turn with the RIGHT stick", 0.8f);
        }

        static void BuildClimbing(Ctx ctx)
        {
            InstantiatePrefab($"{StarterPrefabs}/Climb/Climb Sample.prefab", ctx.content, new Vector3(-4f, 0f, 4f), Quaternion.Euler(0f, -30f, 0f));
            Label(ctx.content, new Vector3(-4f, 3.5f, 4f), "XRI Starter: ladders & climbing wall", 0.8f);
            ClimbWall(ctx, new Vector3(1f, 0f, 2.5f), 6f, 10);
            Label(ctx.content, new Vector3(1f, 6.8f, 2.6f), "Custom wall: ClimbInteractable handholds", 0.8f);
        }

        /// <summary>A vertical wall with climb handholds and a teleportable platform on top.</summary>
        public static void ClimbWall(Ctx ctx, Vector3 basePos, float height, int holds)
        {
            Prim(PrimitiveType.Cube, "Climb Wall", ctx.content, basePos + new Vector3(0f, height / 2f, 0.3f), new Vector3(2.4f, height, 0.4f), Mat("Climb Wall", new Color(0.45f, 0.4f, 0.38f)));
            var holdMat = Mat("Handhold", new Color(1f, 0.75f, 0.2f));
            var rng = new System.Random(holds * 31 + (int)(height * 10));
            for (var i = 0; i < holds; i++)
            {
                var y = 0.9f + i * (height - 0.6f) / holds;
                var x = ((float)rng.NextDouble() - 0.5f) * 1.6f;
                var hold = Prim(PrimitiveType.Sphere, $"Handhold {i + 1}", ctx.content, basePos + new Vector3(x, y, 0.05f), new Vector3(0.14f, 0.1f, 0.1f), holdMat);
                hold.AddComponent<ClimbInteractable>();
                hold.AddComponent<InteractionFeedback>();
            }

            var top = Prim(PrimitiveType.Cube, "Wall Top Platform", ctx.content, basePos + new Vector3(0f, height - 0.1f, 1.5f), new Vector3(2.4f, 0.2f, 2.4f), Mat("Platform", new Color(0.4f, 0.6f, 0.85f)));
            top.AddComponent<TeleportationArea>().interactionLayers = TeleportLayerMask;
        }

        static void BuildGrabMove(Ctx ctx)
        {
            var panel = LocomotionSettings(ctx, new Vector3(-1.4f, 1.4f, 1.6f), withGrabMove: true);
            panel.grabMove = true;
            panel.grabScale = true;

            // Miniature city: blocks of different heights.
            var rng = new System.Random(7);
            for (var x = -4; x <= 4; x++)
            {
                for (var z = 3; z <= 11; z++)
                {
                    if (rng.NextDouble() < 0.35)
                        continue;
                    var h = 0.3f + (float)rng.NextDouble() * 2.5f;
                    var c = Color.HSVToRGB(0.55f + (float)rng.NextDouble() * 0.1f, 0.25f, 0.5f + (float)rng.NextDouble() * 0.4f);
                    Prim(PrimitiveType.Cube, "Building", ctx.content, new Vector3(x * 1.5f, h / 2f, z * 1.5f), new Vector3(1f, h, 1f), Mat($"Building {(int)(c.r * 10)}", c));
                }
            }

            Label(ctx.content, new Vector3(0f, 3.5f, 4f), "Hold GRIP in empty space and pull the world.\nBoth grips: rotate + scale yourself.", 0.8f);
        }

        static void BuildGravityJump(Ctx ctx)
        {
            var panel = LocomotionSettings(ctx, new Vector3(-1.4f, 1.4f, 1.6f), withJump: true);
            panel.jump = true;
            panel.teleport = false;

            var mat = Mat("Platform", new Color(0.4f, 0.6f, 0.85f));
            var positions = new[]
            {
                new Vector3(0f, 0.4f, 3f), new Vector3(1.5f, 0.8f, 5f), new Vector3(0f, 1.2f, 7f), new Vector3(-1.8f, 1.6f, 8.5f),
                new Vector3(-1f, 2f, 10.5f), new Vector3(1f, 2.4f, 12f), new Vector3(2.5f, 2.8f, 13.5f),
            };
            for (var i = 0; i < positions.Length; i++)
            {
                var p = positions[i];
                Prim(PrimitiveType.Cube, $"Step {i + 1}", ctx.content, new Vector3(p.x, p.y / 2f, p.z), new Vector3(1.6f, p.y, 1.6f), mat);
            }

            var goal = positions[^1];
            Prim(PrimitiveType.Cylinder, "Golden Goal", ctx.content, new Vector3(goal.x, goal.y + 0.02f, goal.z), new Vector3(1f, 0.02f, 1f), Mat("Gold", new Color(1f, 0.8f, 0.2f), emission: new Color(0.5f, 0.35f, 0f), metallic: 0.8f), false);
            var timerText = Label(ctx.content, new Vector3(0f, 2.2f, 2f), "Time 0.0s", 1f);
            var timer = timerText.gameObject.AddComponent<CourseTimer>();
            timer.display = timerText;
            timer.start = Empty("Start", ctx.content, Vector3.zero).transform;
            timer.goal = Empty("Goal", ctx.content, new Vector3(goal.x, goal.y + 1.5f, goal.z)).transform;
            Label(ctx.content, new Vector3(goal.x, goal.y + 1.2f, goal.z), "GOAL", 1.2f);
        }
    }
}
