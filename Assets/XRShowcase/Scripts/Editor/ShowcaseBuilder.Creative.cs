using TMPro;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;
using UnityEngine.XR.Interaction.Toolkit.Transformers;
using MovementType = UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable.MovementType;

namespace XRShowcase.Editor
{
    public static partial class ShowcaseBuilder
    {
        static void BuildEscapeRoom(Ctx ctx)
        {
            var controllerGo = new GameObject("Escape Room Controller");
            controllerGo.transform.SetParent(ctx.content, false);
            var controller = controllerGo.AddComponent<EscapeRoomController>();

            // Inner walls around the door to make a small room feeling.
            var wall = Mat("Escape Wall", new Color(0.35f, 0.3f, 0.32f));
            Prim(PrimitiveType.Cube, "Front Wall L", ctx.content, new Vector3(-2.3f, 1.5f, 4f), new Vector3(3.4f, 3f, 0.2f), wall);
            Prim(PrimitiveType.Cube, "Front Wall R", ctx.content, new Vector3(2.3f, 1.5f, 4f), new Vector3(3.4f, 3f, 0.2f), wall);
            Prim(PrimitiveType.Cube, "Front Wall Top", ctx.content, new Vector3(0f, 2.6f, 4f), new Vector3(1.2f, 0.8f, 0.2f), wall);

            // Exit door.
            Door(ctx, new Vector3(0f, 0f, 4f), Quaternion.identity, out var doorGrab, out var doorBody);
            controller.door = doorGrab;
            controller.doorBody = doorBody;
            var sign = Label(ctx.content, new Vector3(0f, 3.3f, 3.85f), "EXIT LOCKED", 1.2f, false);
            sign.rectTransform.sizeDelta = new Vector2(3f, 0.8f);
            controller.sign = sign;

            // 1) Drawer (slider) hides the keypad code.
            var desk = Table(ctx.content, new Vector3(-2f, 0f, 2f), new Vector3(1.2f, 0.8f, 0.6f), "Desk");
            var drawer = Slider(ctx, desk.transform.position + new Vector3(0f, -0.15f, 0f), Quaternion.Euler(0f, 180f, 0f));
            drawer.name = "Desk Drawer";
            drawer.minPosition = 0f;
            drawer.maxPosition = 0.45f;
            drawer.startValue = 0f;
            var handle = drawer.handle;
            handle.localScale = new Vector3(0.6f, 0.12f, 0.5f);
            handle.localPosition = new Vector3(0f, 0f, 0f);
            handle.GetComponent<Renderer>().sharedMaterial = Mat("Drawer", new Color(0.45f, 0.3f, 0.2f));
            var note = UIFactory.CreateLabel3D(handle, handle.position + Vector3.up * 0.065f, "CODE\n4721", 0.25f, Color.black);
            note.transform.SetParent(handle, true);
            note.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            Child(PrimitiveType.Quad, "Paper", handle, new Vector3(0f, 0.505f, 0f), new Vector3(0.5f, 0.5f, 1f), Mat("Paper", new Color(0.95f, 0.93f, 0.85f)), false).transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            Label(ctx.content, desk.transform.position + new Vector3(0f, 0.5f, 0f), "Desk drawer", 0.4f);

            // 2) Keypad next to the door.
            var keypadRoot = Empty("Keypad", ctx.content, new Vector3(1.1f, 1.3f, 3.88f));
            Child(PrimitiveType.Cube, "Panel", keypadRoot.transform, Vector3.zero, new Vector3(0.36f, 0.5f, 0.03f), Mat("Board", new Color(0.15f, 0.15f, 0.18f)), false);
            var keypad = keypadRoot.AddComponent<Keypad>();
            keypad.code = "4721";
            var display = UIFactory.CreateLabel3D(keypadRoot.transform, keypadRoot.transform.position + new Vector3(0f, 0.19f, -0.02f), "____", 0.6f, new Color(0.3f, 1f, 0.4f));
            display.transform.rotation = Quaternion.identity;
            keypad.display = display;
            string[] keys = { "1", "2", "3", "4", "5", "6", "7", "8", "9", "C", "0", "OK" };
            for (var i = 0; i < keys.Length; i++)
            {
                var x = (i % 3 - 1) * 0.1f;
                var y = 0.08f - (i / 3) * 0.085f;
                var btn = PokeButtonAt(ctx.content, keypadRoot.transform.position + new Vector3(x, y, -0.025f), Quaternion.Euler(-90f, 0f, 0f),
                    keys[i] == "OK" ? new Color(0.3f, 0.9f, 0.4f) : keys[i] == "C" ? new Color(1f, 0.4f, 0.3f) : new Color(0.85f, 0.85f, 0.9f), keys[i], 0.07f);
                UnityEventTools.AddStringPersistentListener(btn.onPressed, keypad.Press, keys[i]);
            }

            UnityEventTools.AddPersistentListener(keypad.onCorrect, controller.KeypadSolved);

            // 3) Fuse in a cabinet + fuse box socket.
            var cabinet = Table(ctx.content, new Vector3(2.5f, 0f, 1.2f), new Vector3(0.6f, 1.1f, 0.5f), "Cabinet");
            var fuse = GrabPrim(PrimitiveType.Capsule, "Fuse", ctx.content, cabinet.transform.position + new Vector3(0f, 0.1f, 0f), new Vector3(0.05f, 0.07f, 0.05f), new Color(1f, 0.85f, 0.2f));
            fuse.GetComponent<XRGrabInteractable>().interactionLayers = LayerDefault | LayerBattery;
            Label(ctx.content, cabinet.transform.position + new Vector3(0f, 0.35f, 0f), "Fuse", 0.4f);

            var fuseBox = Prim(PrimitiveType.Cube, "Fuse Box", ctx.content, new Vector3(-1.2f, 1.3f, 3.88f), new Vector3(0.3f, 0.4f, 0.1f), Mat("Fuse Box", new Color(0.3f, 0.32f, 0.35f), metallic: 0.5f));
            var socket = Socket(ctx, "Fuse Socket", fuseBox.transform.position + new Vector3(0f, 0f, -0.12f), LayerBattery, out var ring);
            ring.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            ring.transform.localPosition = new Vector3(0f, 0f, 0.06f);
            var se = socket.gameObject.AddComponent<SocketEvents>();
            se.indicator = ring.GetComponent<Renderer>();
            UnityEventTools.AddPersistentListener(se.onStateChanged, controller.SetFuse);
            Label(ctx.content, fuseBox.transform.position + new Vector3(0f, 0.35f, -0.1f), "Fuse box", 0.4f);

            // 4) Power lever.
            var leverTable = Table(ctx.content, new Vector3(-2.2f, 0f, 3.3f), new Vector3(0.5f, 0.9f, 0.4f), "Lever Stand");
            var lever = Lever(ctx, leverTable.transform.position + Vector3.up * 0.025f, 1.3f);
            UnityEventTools.AddBoolPersistentListener(lever.onLeverOn, controller.SetLever, true);
            UnityEventTools.AddBoolPersistentListener(lever.onLeverOff, controller.SetLever, false);
            Label(ctx.content, leverTable.transform.position + new Vector3(0f, 0.55f, 0f), "Power", 0.4f);
            controller.powerLamp = LampAt(ctx.content, new Vector3(-3f, 0f, 3.4f), "Power Lamp", false);

            // Celebration particles.
            var ps = Empty("Celebration", ctx.content, new Vector3(0f, 2.5f, 3.5f)).AddComponent<ParticleSystem>();
            var main = ps.main;
            main.playOnAwake = false;
            main.loop = false;
            main.startSpeed = 4f;
            main.startSize = 0.05f;
            main.startLifetime = 2.5f;
            main.gravityModifier = 0.6f;
            main.startColor = new ParticleSystem.MinMaxGradient(Color.yellow, Color.cyan);
            var emission = ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 200) });
            ps.GetComponent<ParticleSystemRenderer>().sharedMaterial = Mat("Particle", Color.white, shader: "Universal Render Pipeline/Particles/Unlit");
            controller.celebration = ps;
        }

        static GameObject Blaster(Ctx ctx, Vector3 position, Color color, bool automatic)
        {
            var root = Prim(PrimitiveType.Cube, automatic ? "Auto Blaster" : "Blaster", ctx.content, position, new Vector3(0.05f, 0.08f, 0.22f), Mat($"Blaster {(automatic ? 1 : 0)}", color, metallic: 0.4f));
            Child(PrimitiveType.Cylinder, "Barrel", root.transform, new Vector3(0f, 0.25f, 0.7f), new Vector3(0.6f, 0.4f, 0.6f), Mat("Metal Dark", Color.gray), false).transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            Child(PrimitiveType.Cube, "Grip", root.transform, new Vector3(0f, -0.8f, -0.25f), new Vector3(0.8f, 1.2f, 0.3f), Mat("Metal Dark", Color.gray));
            var muzzle = Empty("Muzzle", root.transform, root.transform.TransformPoint(new Vector3(0f, 0.25f, 1.15f)), root.transform.rotation);
            var attach = Empty("Grip Attach", root.transform, root.transform.TransformPoint(new Vector3(0f, -0.8f, -0.25f)), root.transform.rotation);
            var grab = Grab(root, MovementType.VelocityTracking, true, false, 0.8f);
            grab.attachTransform = attach.transform;
            var launcher = root.AddComponent<Launcher>();
            launcher.muzzle = muzzle.transform;
            launcher.automatic = automatic;
            launcher.cooldown = automatic ? 0.1f : 0.25f;
            launcher.projectileColor = automatic ? new Color(0.3f, 0.8f, 1f) : new Color(1f, 0.5f, 0.1f);
            launcher.projectileMaterial = Mat("Projectile", Color.white, shader: "Universal Render Pipeline/Particles/Unlit");
            root.AddComponent<HapticPad>().onHover = false;
            return root;
        }

        static void BuildTargetRange(Ctx ctx)
        {
            var rack = Table(ctx.content, new Vector3(0f, 0f, 0.8f), new Vector3(1.4f, 0.9f, 0.5f), "Weapon Rack");
            for (var i = 0; i < 3; i++)
                Blaster(ctx, rack.transform.position + new Vector3(-0.45f + i * 0.45f, 0.08f, 0f), Color.HSVToRGB(i / 3f, 0.6f, 0.9f), i == 2);

            var targetMat = Mat("Target Red", new Color(1f, 0.25f, 0.2f), emission: new Color(0.3f, 0.05f, 0f));
            var rng = new System.Random(42);
            for (var i = 0; i < 12; i++)
            {
                var pos = new Vector3(-6f + (float)rng.NextDouble() * 12f, 0.8f + (float)rng.NextDouble() * 2.5f, 8f + (float)rng.NextDouble() * 12f);
                var t = Prim(PrimitiveType.Cylinder, "Target", ctx.content, pos, new Vector3(0.6f, 0.04f, 0.6f), targetMat);
                t.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
                Child(PrimitiveType.Cylinder, "Bullseye", t.transform, new Vector3(0f, -0.6f, 0f), new Vector3(0.4f, 0.5f, 0.4f), Mat("Target White", Color.white), false);
                var st = t.AddComponent<ShootingTarget>();
                st.moveSideways = i % 3 == 0;
                st.points = i % 3 == 0 ? 25 : 10;
                Prim(PrimitiveType.Cylinder, "Post", ctx.content, new Vector3(pos.x, pos.y / 2f - 0.3f, pos.z + 0.1f), new Vector3(0.05f, pos.y / 2f - 0.3f, 0.05f), Mat("Metal Dark", Color.gray), false);
            }

            var board = Panel(ctx, "Scoreboard", new Vector3(1.5f, 2f, 3f), new Vector2(900f, 300f), out var g);
            var score = UIFactory.CreateText(g, "SCORE 0", 80f, new Color(1f, 0.85f, 0.3f), TextAlignmentOptions.Center, FontStyles.Bold, 220f);
            var keeper = board.gameObject.AddComponent<ScoreKeeper>();
            keeper.display = score;
            keeper.roundSeconds = 60f;
            var reset = PokeButtonAt(ctx.content, rack.transform.position + new Vector3(0.6f, 0.04f, -0.15f), Quaternion.identity, new Color(1f, 0.4f, 0.3f), "Reset", 0.1f);
            UnityEventTools.AddPersistentListener(reset.onPressed, keeper.ResetRound);

            // Firing positions.
            for (var i = 0; i < 3; i++)
            {
                var pos = new Vector3(-4f + i * 4f, 0f, i == 1 ? 3f : 1.5f);
                var anchor = InstantiatePrefab($"{StarterPrefabs}/Teleport/Teleport Anchor.prefab", ctx.content, pos, Quaternion.identity);
                if (anchor == null)
                {
                    var a = Prim(PrimitiveType.Cylinder, "Firing Position", ctx.content, pos, new Vector3(1f, 0.02f, 1f), Mat("Anchor", new Color(0.3f, 0.8f, 1f)));
                    var ta = a.AddComponent<TeleportationAnchor>();
                    ta.interactionLayers = TeleportLayerMask;
                    ta.matchOrientation = MatchOrientation.TargetUpAndForward;
                }
            }
        }

        static void BuildPaintStudio(Ctx ctx)
        {
            var table = Table(ctx.content, new Vector3(0f, 0f, 0.7f), new Vector3(1.4f, 0.85f, 0.5f), "Art Table");
            var top = table.transform.position + Vector3.up * 0.03f;

            // Artwork: grabbable with two hands via the bar below; strokes become its children.
            var artwork = Empty("Artwork", ctx.content, new Vector3(0f, 1.3f, 1.6f));
            var bar = Child(PrimitiveType.Cube, "Artwork Handle Bar", artwork.transform, new Vector3(0f, -0.65f, 0f), new Vector3(1f, 0.05f, 0.05f), Mat("Artwork Handle", new Color(0.4f, 0.7f, 1f)));
            Child(PrimitiveType.Cube, "Bounds Visual", artwork.transform, Vector3.zero, new Vector3(1.2f, 1.2f, 1.2f), Mat("Artwork Bounds", new Color(0.4f, 0.7f, 1f, 0.05f), true), false);
            var rb = artwork.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;
            var agrab = artwork.AddComponent<XRGrabInteractable>();
            agrab.movementType = MovementType.Instantaneous;
            agrab.selectMode = InteractableSelectMode.Multiple;
            agrab.throwOnDetach = false;
            agrab.useDynamicAttach = true;
            var t = artwork.AddComponent<XRGeneralGrabTransformer>();
            t.allowTwoHandedScaling = true;
            t.minimumScaleRatio = 0.2f;
            t.maximumScaleRatio = 5f;
            Label(ctx.content, new Vector3(0f, 0.5f, 1.6f), "Grab the blue bar (two hands = scale/rotate the artwork)", 0.4f);

            // Brushes.
            for (var i = 0; i < 2; i++)
            {
                var brush = Prim(PrimitiveType.Cylinder, $"Brush {i + 1}", ctx.content, top + new Vector3(-0.5f + i * 0.2f, 0.03f, 0f), new Vector3(0.025f, 0.1f, 0.025f), Mat("Brush Handle", new Color(0.3f, 0.2f, 0.15f)));
                brush.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
                var tip = Child(PrimitiveType.Sphere, "Tip", brush.transform, new Vector3(0f, 1.1f, 0f), new Vector3(1f, 0.25f, 1f) * 1.2f, Mat("Brush Tip", Color.white), false);
                var g = Grab(brush, MovementType.Instantaneous, false, false, 0.2f);
                var attach = Empty("Attach", brush.transform, brush.transform.TransformPoint(new Vector3(0f, -0.3f, 0f)), brush.transform.rotation * Quaternion.Euler(-90f, 0f, 0f));
                g.attachTransform = attach.transform;
                var pb = brush.AddComponent<PaintBrush>();
                pb.tip = tip.transform;
                pb.tipRenderer = tip.GetComponent<Renderer>();
                pb.artwork = artwork.transform;
                pb.strokeMaterial = LineMat();
            }

            // Swatches.
            Color[] palette = { new(1f, 0.3f, 0.3f), new(1f, 0.6f, 0.2f), new(1f, 0.95f, 0.3f), new(0.3f, 1f, 0.4f), new(0.3f, 0.8f, 1f), new(0.4f, 0.4f, 1f), new(0.9f, 0.4f, 1f), Color.white };
            var swatches = new PokeButton[palette.Length];
            for (var i = 0; i < palette.Length; i++)
                swatches[i] = PokeButtonAt(ctx.content, top + new Vector3(0.05f + (i % 4) * 0.12f, 0.02f, -0.08f + (i / 4) * 0.14f), Quaternion.identity, palette[i], string.Empty, 0.09f);

            var canvas = Panel(ctx, "Paint Settings", new Vector3(1.4f, 1.3f, 1.2f), new Vector2(700f, 420f), out var grp, 12f);
            UIFactory.CreateText(grp, "BRUSH SETTINGS", 34f, UIFactory.AccentColor, TextAlignmentOptions.Center, FontStyles.Bold, 48f);
            var actions = canvas.gameObject.AddComponent<PaintActions>();
            actions.widthSlider = UIFactory.CreateSlider(grp, "Stroke width", 0f, 1f, 0.25f);
            var row = UIFactory.CreateHorizontalGroup(grp, 80f, 14f);
            actions.undoButton = UIFactory.CreateButton(row, "Undo", 80f);
            actions.clearButton = UIFactory.CreateButton(row, "Clear all", 80f, new Color(0.5f, 0.2f, 0.2f));
            actions.swatches = swatches;
        }

        static void BuildMusicRoom(Ctx ctx)
        {
            // Drum kit.
            int[] drumNotes = { 36, 38, 42, 45, 48 };
            for (var i = 0; i < drumNotes.Length; i++)
            {
                var a = Mathf.Lerp(-50f, 50f, i / 4f) * Mathf.Deg2Rad;
                var pos = new Vector3(-1.6f + Mathf.Sin(a) * 0.7f, 0.85f, 1.2f + Mathf.Cos(a) * 0.5f);
                Prim(PrimitiveType.Cylinder, "Drum Stand", ctx.content, new Vector3(pos.x, 0.4f, pos.z), new Vector3(0.04f, 0.4f, 0.04f), Mat("Metal Dark", Color.gray), false);
                var pad = Prim(PrimitiveType.Cylinder, $"Drum {i + 1}", ctx.content, pos, new Vector3(0.3f, 0.06f, 0.3f), Mat($"Drum {i}", Color.HSVToRGB(i / 5f, 0.5f, 0.9f)));
                pad.AddComponent<XRSimpleInteractable>();
                var poke = pad.AddComponent<UnityEngine.XR.Interaction.Toolkit.Filtering.XRPokeFilter>();
                poke.pokeConfiguration.Value.pokeDirection = UnityEngine.XR.Interaction.Toolkit.Filtering.PokeAxis.NegativeY;
                var ip = pad.AddComponent<InstrumentPad>();
                ip.midiNote = drumNotes[i];
                ip.wave = ToneGenerator.Wave.Drum;
                ip.duration = 0.5f;
            }

            Label(ctx.content, new Vector3(-1.6f, 1.5f, 1.4f), "DRUMS - poke or hit with a mallet", 0.5f);

            // Xylophone.
            int[] scale = { 60, 62, 64, 65, 67, 69, 71, 72 };
            var xyloTable = Table(ctx.content, new Vector3(0.6f, 0f, 1f), new Vector3(1.2f, 0.8f, 0.5f), "Xylophone Table");
            for (var i = 0; i < scale.Length; i++)
            {
                var pos = xyloTable.transform.position + new Vector3(-0.49f + i * 0.14f, 0.04f, 0f);
                var bar = Prim(PrimitiveType.Cube, $"Bar {i + 1}", ctx.content, pos, new Vector3(0.1f, 0.03f, 0.4f - i * 0.025f), Mat($"Xylo {i}", Color.HSVToRGB(i / 8f, 0.6f, 1f)));
                bar.AddComponent<XRSimpleInteractable>();
                var poke = bar.AddComponent<UnityEngine.XR.Interaction.Toolkit.Filtering.XRPokeFilter>();
                poke.pokeConfiguration.Value.pokeDirection = UnityEngine.XR.Interaction.Toolkit.Filtering.PokeAxis.NegativeY;
                var ip = bar.AddComponent<InstrumentPad>();
                ip.midiNote = scale[i];
                ip.wave = ToneGenerator.Wave.Pluck;
            }

            // Mallets.
            for (var i = 0; i < 2; i++)
            {
                var mallet = Prim(PrimitiveType.Cylinder, "Mallet", ctx.content, xyloTable.transform.position + new Vector3(-0.3f + i * 0.6f, 0.06f, -0.28f), new Vector3(0.02f, 0.15f, 0.02f), Mat("Mallet", new Color(0.6f, 0.45f, 0.3f)));
                mallet.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
                Child(PrimitiveType.Sphere, "Head", mallet.transform, new Vector3(0f, 1f, 0f), new Vector3(2.4f, 0.32f, 2.4f), Mat("Mallet Head", new Color(1f, 0.3f, 0.3f)));
                Grab(mallet, MovementType.VelocityTracking, true, true, 0.2f);
            }

            Label(ctx.content, xyloTable.transform.position + new Vector3(0f, 0.6f, 0f), "XYLOPHONE - poke the bars or use the mallets", 0.5f);

            // Knobs controlling global sound.
            var mixer = Table(ctx.content, new Vector3(2.1f, 0f, 1.2f), new Vector3(0.5f, 0.85f, 0.4f), "Mixer");
            var settingsGo = Empty("Music Settings", ctx.content, mixer.transform.position);
            var settings = settingsGo.AddComponent<MusicSettings>();
            settings.display = Label(ctx.content, mixer.transform.position + new Vector3(0f, 0.4f, 0f), "Transpose 0", 0.45f);
            var transpose = Knob(ctx, mixer.transform.position + new Vector3(-0.12f, 0.025f, 0f), 25);
            transpose.startValue = 0.5f;
            UnityEventTools.AddPersistentListener(transpose.onValueChanged, settings.SetTranspose01);
            var volume = Knob(ctx, mixer.transform.position + new Vector3(0.12f, 0.025f, 0f), 0);
            volume.startValue = 0.8f;
            UnityEventTools.AddPersistentListener(volume.onValueChanged, settings.SetVolume01);
        }

        static void BuildClimbingTower(Ctx ctx)
        {
            AddVignette(ctx);
            var panel = LocomotionSettings(ctx, new Vector3(-1.4f, 1.4f, 1.6f), withJump: true);
            panel.vignette = true;

            ClimbWall(ctx, new Vector3(0f, 0f, 3f), 5f, 9);
            // Jumping section on top of the first wall.
            var mat = Mat("Platform", new Color(0.4f, 0.6f, 0.85f));
            var steps = new[] { new Vector3(1.8f, 5.3f, 6f), new Vector3(0.2f, 5.6f, 7.6f), new Vector3(-1.6f, 5.9f, 8.8f) };
            foreach (var s in steps)
            {
                var p = Prim(PrimitiveType.Cube, "Sky Step", ctx.content, s, new Vector3(1.3f, 0.2f, 1.3f), mat);
                p.AddComponent<TeleportationArea>().interactionLayers = TeleportLayerMask;
            }

            ClimbWall(ctx, new Vector3(-1.6f, 5.9f, 9.8f), 5f, 9);
            var goal = new Vector3(-1.6f, 10.8f, 11.3f);
            Prim(PrimitiveType.Cylinder, "Summit", ctx.content, goal, new Vector3(1f, 0.02f, 1f), Mat("Gold", new Color(1f, 0.8f, 0.2f), emission: new Color(0.5f, 0.35f, 0f), metallic: 0.8f), false);
            Label(ctx.content, goal + Vector3.up * 1.2f, "SUMMIT", 1.5f);

            var timerText = Label(ctx.content, new Vector3(0.6f, 2.4f, 1.8f), "Time 0.0s", 1f);
            var timer = timerText.gameObject.AddComponent<CourseTimer>();
            timer.display = timerText;
            timer.start = Empty("Start", ctx.content, Vector3.zero).transform;
            timer.goal = Empty("Goal", ctx.content, goal + Vector3.up * 1.5f).transform;
        }

        static void BuildMRBallPit(Ctx ctx)
        {
            MRSetup(ctx, ARFeatures.Planes | ARFeatures.Meshing | ARFeatures.Anchors | ARFeatures.Raycasts);
            var launcher = new GameObject("Ball Launcher").AddComponent<BallLauncher>();
            launcher.transform.SetParent(ctx.content, false);
            launcher.ballMaterial = Mat("Ball", Color.white);
            launcher.bouncy = Bouncy();

            // Target that the user places on a real surface.
            var target = Empty("Placed Target", ctx.content, new Vector3(0f, -10f, 0f));
            var ring = Child(PrimitiveType.Cylinder, "Target Disc", target.transform, new Vector3(0f, 0.02f, 0f), new Vector3(0.5f, 0.02f, 0.5f), Mat("Target Red", new Color(1f, 0.25f, 0.2f), emission: new Color(0.3f, 0.05f, 0f)));
            ring.AddComponent<ShootingTarget>().minImpactSpeed = 1f;
            target.SetActive(false);
            var placer = new GameObject("Ray Placer").AddComponent<RayPlacer>();
            placer.transform.SetParent(ctx.content, false);
            placer.template = target;
            placer.maxSpawned = 3;

            // A basket of throwable balls.
            var basket = Empty("Ball Basket", ctx.content, new Vector3(0.5f, 0.75f, 0.5f));
            for (var i = 0; i < 6; i++)
            {
                var b = GrabPrim(PrimitiveType.Sphere, "Throwable Ball", ctx.content, basket.transform.position + new Vector3((i % 3) * 0.12f, 0.1f * (i / 3), 0f), Vector3.one * 0.1f, Color.HSVToRGB(i / 6f, 0.7f, 1f));
                b.GetComponent<Collider>().sharedMaterial = Bouncy();
                b.AddComponent<BounceSound>();
            }

            Prim(PrimitiveType.Cube, "Basket Shelf", ctx.content, new Vector3(0.62f, 0.7f, 0.5f), new Vector3(0.5f, 0.04f, 0.3f), Mat("Table Wood", Color.white));
            var board = Panel(ctx, "MR Score", new Vector3(0f, 2.1f, 2f), new Vector2(700f, 220f), out var g);
            var score = UIFactory.CreateText(g, "SCORE 0", 70f, new Color(1f, 0.85f, 0.3f), TextAlignmentOptions.Center, FontStyles.Bold, 160f);
            var keeper = board.gameObject.AddComponent<ScoreKeeper>();
            keeper.display = score;
            keeper.roundSeconds = 0f;
        }

        static void BuildHandMagic(Ctx ctx)
        {
            var detectorCanvas = Panel(ctx, "Spell Book", new Vector3(1.5f, 1.4f, 1.3f), new Vector2(800f, 560f), out var g);
            UIFactory.CreateText(g, "SPELL BOOK", 36f, UIFactory.AccentColor, TextAlignmentOptions.Center, FontStyles.Bold, 50f);
            UIFactory.CreateText(g, "<b>Open palm up</b>: summon a fire orb\n<b>Turn palm forward</b>: launch it\n<b>Fist</b>: raise a shield\n<b>Pinch</b> towards a glowing crate: telekinesis pull", 26f, UIFactory.TextColor, TextAlignmentOptions.TopLeft, FontStyles.Normal, 200f);
            var text = UIFactory.CreateText(g, "...", 22f, UIFactory.MutedTextColor, TextAlignmentOptions.TopLeft, FontStyles.Normal, 180f);
            detectorCanvas.gameObject.AddComponent<HandPoseDetector>().display = text;
            var magic = detectorCanvas.gameObject.AddComponent<HandMagic>();
            magic.orbMaterial = Mat("Fire Orb", new Color(1f, 0.5f, 0.1f), emission: new Color(2f, 0.8f, 0.2f));
            magic.shieldMaterial = Mat("Shield", new Color(0.3f, 0.7f, 1f, 0.35f), true, new Color(0.1f, 0.3f, 0.6f));

            var targetMat = Mat("Target Red", new Color(1f, 0.25f, 0.2f), emission: new Color(0.3f, 0.05f, 0f));
            for (var i = 0; i < 5; i++)
            {
                var pos = new Vector3(-2f + i, 1.2f + (i % 2) * 0.6f, 5f);
                var t = Prim(PrimitiveType.Sphere, "Magic Target", ctx.content, pos, Vector3.one * 0.5f, targetMat);
                t.AddComponent<ShootingTarget>().moveSideways = i % 2 == 0;
                t.AddComponent<Floater>();
            }

            var glow = Mat("Magnetic", new Color(0.5f, 0.3f, 1f), emission: new Color(0.3f, 0.1f, 0.6f));
            for (var i = 0; i < 4; i++)
                GrabPrim(PrimitiveType.Cube, $"Magnetic Crate {i + 1}", ctx.content, new Vector3(-1.5f + i, 0.2f, 3f), Vector3.one * 0.3f, glow.color).GetComponent<Renderer>().sharedMaterial = glow;

            var board = Label(ctx.content, new Vector3(0f, 3f, 5f), "SCORE 0", 1.5f);
            var keeper = board.gameObject.AddComponent<ScoreKeeper>();
            keeper.display = board;
            keeper.roundSeconds = 0f;
        }
    }
}
