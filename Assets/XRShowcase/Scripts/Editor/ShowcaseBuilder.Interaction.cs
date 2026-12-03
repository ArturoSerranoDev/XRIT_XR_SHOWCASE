using UnityEditor.Events;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Attachment;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Transformers;
using MovementType = UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable.MovementType;

namespace XRShowcase.Editor
{
    public static partial class ShowcaseBuilder
    {
        // Interaction layer bits (named by ShowcaseProjectSetup). Bit 0 = Default.
        public const int LayerDefault = 1 << 0;
        public const int LayerCube = 1 << 1;
        public const int LayerSphere = 1 << 2;
        public const int LayerCylinder = 1 << 3;
        public const int LayerBattery = 1 << 4;
        public const int LayerKey = 1 << 7;

        static void BuildDirectGrab(Ctx ctx)
        {
            (MovementType type, string label, Color color, float x)[] stations =
            {
                (MovementType.Instantaneous, "Instantaneous\n(follows exactly, ignores physics)", new Color(0.3f, 0.7f, 1f), -1.1f),
                (MovementType.Kinematic, "Kinematic\n(smooth, pushes others)", new Color(0.4f, 1f, 0.5f), 0f),
                (MovementType.VelocityTracking, "Velocity Tracking\n(collides with the world)", new Color(1f, 0.6f, 0.2f), 1.1f),
            };
            foreach (var s in stations)
            {
                var table = Table(ctx.content, new Vector3(s.x, 0f, 1.1f), new Vector3(0.9f, 0.85f, 0.6f));
                var top = table.transform.position + Vector3.up * 0.1f;
                GrabPrim(PrimitiveType.Cube, $"{s.type} Cube", ctx.content, top + new Vector3(-0.25f, 0f, 0f), Vector3.one * 0.12f, s.color, s.type);
                GrabPrim(PrimitiveType.Sphere, $"{s.type} Ball", ctx.content, top + new Vector3(0f, 0f, 0f), Vector3.one * 0.12f, s.color, s.type);
                GrabPrim(PrimitiveType.Cylinder, $"{s.type} Can", ctx.content, top + new Vector3(0.25f, 0.04f, 0f), new Vector3(0.08f, 0.08f, 0.08f), s.color, s.type);
                Label(ctx.content, top + new Vector3(0f, 0.5f, 0.1f), s.label, 0.45f);
            }

            // Fixed attach point: a "mug" always grabbed by its handle.
            var mugTable = Table(ctx.content, new Vector3(-2.2f, 0f, 0.2f), new Vector3(0.6f, 0.85f, 0.6f));
            var mug = Prim(PrimitiveType.Cylinder, "Mug (fixed attach)", ctx.content, mugTable.transform.position + Vector3.up * 0.1f, new Vector3(0.09f, 0.06f, 0.09f), Mat("Mug", new Color(0.9f, 0.9f, 0.95f)));
            Child(PrimitiveType.Cube, "Handle", mug.transform, new Vector3(0.65f, 0f, 0f), new Vector3(0.25f, 0.8f, 0.15f), Mat("Mug", Color.white));
            var attach = Empty("Attach (handle)", mug.transform, mug.transform.position + new Vector3(0.065f, 0f, 0f), Quaternion.Euler(0f, 0f, 0f));
            var mugGrab = Grab(mug, MovementType.VelocityTracking, true, false);
            mugGrab.attachTransform = attach.transform;
            Label(ctx.content, mugTable.transform.position + new Vector3(0f, 1.25f, 0f), "Attach Transform\n(always held by the handle)", 0.45f);

            // Heavy object.
            var heavy = GrabPrim(PrimitiveType.Cube, "Heavy Crate (10 kg)", ctx.content, new Vector3(2.3f, 0.2f, 0.4f), Vector3.one * 0.4f, new Color(0.5f, 0.35f, 0.2f));
            heavy.GetComponent<Rigidbody>().mass = 10f;
            Label(ctx.content, new Vector3(2.3f, 0.9f, 0.4f), "Heavy (velocity tracking\nfeels the mass)", 0.45f);

            // Throwing wall with targets.
            var wall = Prim(PrimitiveType.Cube, "Target Wall", ctx.content, new Vector3(0f, 1.5f, 5f), new Vector3(4f, 3f, 0.2f), Mat("Target Wall", new Color(0.25f, 0.27f, 0.32f)));
            for (var i = 0; i < 3; i++)
            {
                var t = Prim(PrimitiveType.Cylinder, "Throw Target", ctx.content, new Vector3(-1.2f + i * 1.2f, 1.4f + (i % 2) * 0.4f, 4.85f), new Vector3(0.6f, 0.03f, 0.6f), Mat("Target Red", new Color(1f, 0.25f, 0.2f), emission: new Color(0.3f, 0.05f, 0f)));
                t.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
                t.AddComponent<ShootingTarget>().minImpactSpeed = 2.5f;
            }

            var score = Label(ctx.content, new Vector3(0f, 3.3f, 4.85f), "SCORE 0", 1.5f, false);
            score.transform.rotation = Quaternion.identity;
            var keeper = wall.AddComponent<ScoreKeeper>();
            keeper.display = score;
            keeper.roundSeconds = 0f;
        }

        static void BuildRayFarGrab(Ctx ctx)
        {
            var near = new Color(0.3f, 0.8f, 1f);
            var far = new Color(1f, 0.6f, 0.2f);
            for (var i = 0; i < 4; i++)
            {
                var pos = new Vector3(-3f + i * 2f, 0f, 4f + (i % 2) * 2f);
                Pedestal(ctx.content, pos, i % 2 == 0 ? "Far attach: NEAR\n(flies to your hand)" : "Far attach: FAR\n(stays on the ray)");
                var go = GrabPrim(i % 2 == 0 ? PrimitiveType.Cube : PrimitiveType.Sphere, i % 2 == 0 ? "Pull To Hand" : "Stay On Ray", ctx.content, pos + Vector3.up * 1.05f, Vector3.one * 0.25f, i % 2 == 0 ? near : far);
                go.GetComponent<XRGrabInteractable>().farAttachMode = i % 2 == 0 ? InteractableFarAttachMode.Near : InteractableFarAttachMode.Far;
            }

            // Snap volume: a small target with a big invisible snap region so the ray snaps to it.
            var small = GrabPrim(PrimitiveType.Sphere, "Tiny Target (snap volume)", ctx.content, new Vector3(0f, 2.2f, 7f), Vector3.one * 0.08f, new Color(1f, 0.3f, 0.8f));
            small.GetComponent<Rigidbody>().useGravity = false;
            small.GetComponent<Rigidbody>().isKinematic = true;
            var snap = Empty("Snap Volume", ctx.content, small.transform.position);
            var sc = snap.AddComponent<SphereCollider>();
            sc.isTrigger = true;
            sc.radius = 0.6f;
            var volume = snap.AddComponent<XRInteractableSnapVolume>();
            volume.interactable = small.GetComponent<XRGrabInteractable>();
            volume.snapCollider = sc;
            var halo = Prim(PrimitiveType.Sphere, "Snap Volume Visual", snap.transform, snap.transform.position, Vector3.one * 1.2f, Mat("Snap Halo", new Color(1f, 0.3f, 0.8f, 0.12f), true), false);
            halo.transform.SetParent(snap.transform, true);
            Label(ctx.content, new Vector3(0f, 3.2f, 7f), "XR Interactable Snap Volume\n(aim anywhere in the bubble)", 0.6f);

            InstantiatePrefab($"{StarterPrefabs}/Far Grab Samples.prefab", ctx.content, new Vector3(4.5f, 0f, 2.5f), Quaternion.Euler(0f, -60f, 0f));
            Label(ctx.content, new Vector3(4.5f, 2f, 2.5f), "XRI Starter: Far Grab Samples", 0.6f);
        }

        static void BuildPoke(Ctx ctx)
        {
            // Wall-mounted panel with toggle buttons controlling lamps (poke towards the wall = local -Y after rotating).
            var board = Prim(PrimitiveType.Cube, "Button Board", ctx.content, new Vector3(0f, 1.2f, 1.1f), new Vector3(1.2f, 0.6f, 0.05f), Mat("Board", new Color(0.2f, 0.22f, 0.26f)));
            Color[] colors = { new(1f, 0.3f, 0.3f), new(0.3f, 1f, 0.4f), new(0.3f, 0.5f, 1f) };
            string[] names = { "Red", "Green", "Blue" };
            for (var i = 0; i < 3; i++)
            {
                var lamp = LampAt(ctx.content, new Vector3(-1f + i, 0f, 2.6f), $"{names[i]} Lamp", false);
                lamp.color = colors[i];
                var btn = PokeButtonAt(ctx.content, board.transform.position + new Vector3(-0.35f + i * 0.35f, 0f, -0.03f), Quaternion.Euler(-90f, 0f, 0f), colors[i], names[i], 0.12f, true);
                UnityEventTools.AddPersistentListener(btn.onPressed, lamp.Toggle);
            }

            Label(ctx.content, new Vector3(0f, 1.7f, 1.1f), "Poke the buttons (finger or controller tip)", 0.55f);

            // Table-top buttons poked downwards that play notes.
            var table = Table(ctx.content, new Vector3(1.6f, 0f, 0.6f), new Vector3(0.7f, 0.85f, 0.5f));
            for (var i = 0; i < 4; i++)
            {
                var b = PokeButtonAt(ctx.content, table.transform.position + new Vector3(-0.24f + i * 0.16f, 0.04f, 0f), Quaternion.identity, Color.HSVToRGB(i / 4f, 0.6f, 1f), $"{i + 1}", 0.1f);
                b.toneFrequency = ToneGenerator.Midi(60 + i * 4);
            }

            Label(ctx.content, table.transform.position + new Vector3(0f, 0.45f, 0f), "Down-facing poke buttons", 0.45f);

            InstantiatePrefab($"{StarterPrefabs}/Poke Interactions Sample.prefab", ctx.content, new Vector3(-2.2f, 0f, 1.4f), Quaternion.Euler(0f, -40f, 0f));
            Label(ctx.content, new Vector3(-2.2f, 1.9f, 1.4f), "XRI Starter: Poke samples", 0.5f);
        }

        static void BuildGaze(Ctx ctx)
        {
            for (var i = 0; i < 5; i++)
            {
                var a = Mathf.Lerp(-40f, 40f, i / 4f) * Mathf.Deg2Rad;
                var pos = new Vector3(Mathf.Sin(a) * 3f, 1.6f + (i % 2) * 0.3f, Mathf.Cos(a) * 3f);
                var orb = Prim(PrimitiveType.Sphere, $"Gaze Orb {i + 1}", ctx.content, pos, Vector3.one * 0.35f, Mat($"Orb {i}", Color.HSVToRGB(i / 5f, 0.5f, 1f)));
                var it = orb.AddComponent<XRSimpleInteractable>();
                it.allowGazeInteraction = true;
                it.allowGazeSelect = true;
                it.overrideGazeTimeToSelect = true;
                it.gazeTimeToSelect = 1.2f;
                orb.AddComponent<InteractionFeedback>().hoverHapticAmplitude = 0f;
                orb.AddComponent<SelectReaction>().randomizeColorOnSelect = true;
                orb.AddComponent<Floater>();
            }

            Label(ctx.content, new Vector3(0f, 2.6f, 3f), "Look at an orb (gaze hover) and keep looking 1.2 s to dwell-select", 0.6f);

            // Gaze assistance: small far objects that snap the controller ray to what you look at.
            for (var i = 0; i < 3; i++)
            {
                var pos = new Vector3(-1.5f + i * 1.5f, 0.9f, 5.5f);
                Pedestal(ctx.content, pos + Vector3.down * 0.9f, "Gaze assisted");
                var g = GrabPrim(PrimitiveType.Cube, "Gaze Assisted Cube", ctx.content, pos + Vector3.up * 0.15f, Vector3.one * 0.1f, new Color(0.9f, 0.9f, 0.3f));
                var gi = g.GetComponent<XRGrabInteractable>();
                gi.allowGazeInteraction = true;
                gi.allowGazeAssistance = true;
            }

            var gazeSamples = InstantiatePrefab($"{StarterPrefabs}/Gaze Interactables.prefab", ctx.content, new Vector3(-3f, 0f, 2f), Quaternion.Euler(0f, -60f, 0f));
            if (gazeSamples != null)
                RemoveInvalidMaterialCalls(gazeSamples);
        }

        /// <summary>
        /// The XRI 3.7 "Gaze Interactables" sample wires hover events to Renderer.set_material with an FBX mesh
        /// as argument, which throws on hover exit. Strip those broken persistent calls from the scene instance.
        /// </summary>
        static void RemoveInvalidMaterialCalls(GameObject root)
        {
            foreach (var behaviour in root.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if (behaviour == null)
                    continue;
                var so = new UnityEditor.SerializedObject(behaviour);
                var it = so.GetIterator();
                var changed = false;
                while (it.Next(true))
                {
                    if (it.name != "m_Calls" || !it.isArray)
                        continue;
                    for (var i = it.arraySize - 1; i >= 0; i--)
                    {
                        var call = it.GetArrayElementAtIndex(i);
                        var method = call.FindPropertyRelative("m_MethodName")?.stringValue;
                        var arg = call.FindPropertyRelative("m_Arguments.m_ObjectArgument")?.objectReferenceValue;
                        if (method == "set_material" && !(arg is Material))
                        {
                            it.DeleteArrayElementAtIndex(i);
                            changed = true;
                        }
                    }
                }

                if (changed)
                    so.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        static void BuildSockets(Ctx ctx)
        {
            var table = Table(ctx.content, new Vector3(0f, 0f, 1.1f), new Vector3(1.8f, 0.85f, 0.7f));
            var top = table.transform.position + Vector3.up * 0.03f;
            (PrimitiveType type, string name, int layer, Color color)[] shapes =
            {
                (PrimitiveType.Cube, "Cube", LayerCube, new Color(1f, 0.4f, 0.3f)),
                (PrimitiveType.Sphere, "Sphere", LayerSphere, new Color(0.3f, 0.8f, 1f)),
                (PrimitiveType.Cylinder, "Cylinder", LayerCylinder, new Color(0.5f, 1f, 0.4f)),
            };
            for (var i = 0; i < shapes.Length; i++)
            {
                var s = shapes[i];
                var socketPos = top + new Vector3(-0.6f + i * 0.4f, 0.08f, 0.15f);
                var socket = Socket(ctx, $"{s.name} Socket", socketPos, s.layer, out var ring);
                ring.GetComponent<Renderer>().sharedMaterial = Mat("Socket Ring", new Color(1f, 0.3f, 0.3f), emission: new Color(0.3f, 0f, 0f));
                Label(ctx.content, socketPos + new Vector3(0f, 0.25f, 0f), $"{s.name} socket", 0.4f);
                var shape = GrabPrim(s.type, $"{s.name} Piece", ctx.content, top + new Vector3(-0.6f + i * 0.4f, 0.08f, -0.2f), Vector3.one * 0.1f, s.color);
                shape.GetComponent<XRGrabInteractable>().interactionLayers = LayerDefault | s.layer;
            }

            // Battery socket powers a lamp.
            var lamp = LampAt(ctx.content, new Vector3(1.4f, 0f, 1.6f), "Powered Lamp", false);
            var bSocket = Socket(ctx, "Battery Socket", top + new Vector3(0.6f, 0.1f, 0.15f), LayerBattery, out var bRing);
            var events = bSocket.gameObject.AddComponent<SocketEvents>();
            events.indicator = bRing.GetComponent<Renderer>();
            UnityEventTools.AddPersistentListener(events.onFilled, lamp.TurnOn);
            UnityEventTools.AddPersistentListener(events.onEmptied, lamp.TurnOff);
            var battery = GrabPrim(PrimitiveType.Capsule, "Battery", ctx.content, top + new Vector3(0.6f, 0.1f, -0.2f), new Vector3(0.07f, 0.07f, 0.07f), new Color(1f, 0.85f, 0.2f));
            battery.GetComponent<XRGrabInteractable>().interactionLayers = LayerDefault | LayerBattery;
            Label(ctx.content, top + new Vector3(0.6f, 0.35f, 0.15f), "Battery socket\n(powers the lamp)", 0.4f);
        }

        /// <summary>Creates a socket interactor with a trigger sphere and a ring visual.</summary>
        public static XRSocketInteractor Socket(Ctx ctx, string name, Vector3 position, int layerMask, out GameObject ring, float radius = 0.09f)
        {
            var go = Empty(name, ctx.content, position);
            var col = go.AddComponent<SphereCollider>();
            col.isTrigger = true;
            col.radius = radius;
            var socket = go.AddComponent<XRSocketInteractor>();
            socket.interactionLayers = layerMask;
            socket.showInteractableHoverMeshes = true;
            socket.interactableHoverMeshMaterial = Mat("Socket Hover", new Color(0.3f, 0.8f, 1f, 0.35f), true);
            socket.recycleDelayTime = 0.5f;
            ring = Child(PrimitiveType.Cylinder, "Ring", go.transform, new Vector3(0f, -0.07f, 0f), new Vector3(radius * 2.2f, 0.005f, radius * 2.2f), Mat("Socket Ring", new Color(1f, 0.3f, 0.3f)), false);
            return socket;
        }

        static void BuildGrabTransformers(Ctx ctx)
        {
            // Two-handed crate with scaling.
            var crate = GrabPrim(PrimitiveType.Cube, "Two-Hand Scalable Crate", ctx.content, new Vector3(0f, 1.2f, 1.2f), Vector3.one * 0.35f, new Color(0.9f, 0.6f, 0.25f), MovementType.Kinematic);
            crate.GetComponent<Rigidbody>().useGravity = false;
            crate.GetComponent<Rigidbody>().isKinematic = true;
            var grab = crate.GetComponent<XRGrabInteractable>();
            grab.selectMode = InteractableSelectMode.Multiple;
            grab.throwOnDetach = false;
            var general = crate.AddComponent<XRGeneralGrabTransformer>();
            general.allowTwoHandedScaling = true;
            general.minimumScaleRatio = 0.3f;
            general.maximumScaleRatio = 4f;
            Label(ctx.content, new Vector3(0f, 1.75f, 1.2f), "XRGeneralGrabTransformer\nTwo hands: rotate + scale", 0.5f);

            // Axis-constrained slider block.
            var rail = Prim(PrimitiveType.Cube, "Rail", ctx.content, new Vector3(1.5f, 0.95f, 1.2f), new Vector3(1.2f, 0.02f, 0.06f), Mat("Metal Dark", new Color(0.2f, 0.2f, 0.22f)));
            Table(ctx.content, new Vector3(1.5f, 0f, 1.2f), new Vector3(1.4f, 0.9f, 0.4f));
            var block = GrabPrim(PrimitiveType.Cube, "X-Axis Only Block", ctx.content, new Vector3(1.5f, 1.02f, 1.2f), new Vector3(0.12f, 0.12f, 0.12f), new Color(0.3f, 0.8f, 1f), MovementType.Instantaneous);
            var brb = block.GetComponent<Rigidbody>();
            brb.isKinematic = true;
            brb.useGravity = false;
            var bgrab = block.GetComponent<XRGrabInteractable>();
            bgrab.trackRotation = false;
            bgrab.throwOnDetach = false;
            var axis = block.AddComponent<XRGeneralGrabTransformer>();
            axis.permittedDisplacementAxes = XRGeneralGrabTransformer.ManipulationAxes.X;
            Label(ctx.content, new Vector3(1.5f, 1.4f, 1.2f), "Permitted displacement axes: X", 0.45f);

            // Dual grab free transformer for comparison.
            var free = GrabPrim(PrimitiveType.Cylinder, "Dual Grab Free Staff", ctx.content, new Vector3(-1.5f, 1.1f, 1.2f), new Vector3(0.05f, 0.5f, 0.05f), new Color(0.6f, 0.4f, 1f), MovementType.Kinematic);
            free.GetComponent<Rigidbody>().useGravity = false;
            free.GetComponent<Rigidbody>().isKinematic = true;
            var fgrab = free.GetComponent<XRGrabInteractable>();
            fgrab.selectMode = InteractableSelectMode.Multiple;
            fgrab.throwOnDetach = false;
            free.AddComponent<XRDualGrabFreeTransformer>();
            Label(ctx.content, new Vector3(-1.5f, 1.85f, 1.2f), "XRDualGrabFreeTransformer\n(staff: hold both ends)", 0.45f);
        }

        static void BuildLayersAndFilters(Ctx ctx)
        {
            var table = Table(ctx.content, new Vector3(0f, 0f, 1.1f), new Vector3(1.6f, 0.85f, 0.6f));
            var top = table.transform.position + Vector3.up * 0.1f;
            for (var i = 0; i < 3; i++)
            {
                var blue = GrabPrim(PrimitiveType.Cube, "Blue (left hand only)", ctx.content, top + new Vector3(-0.65f + i * 0.15f, 0f, 0f), Vector3.one * 0.1f, new Color(0.2f, 0.45f, 1f));
                blue.AddComponent<HandednessFilter>().allowedHand = InteractorHandedness.Left;
                var red = GrabPrim(PrimitiveType.Sphere, "Red (right hand only)", ctx.content, top + new Vector3(0.35f + i * 0.15f, 0f, 0f), Vector3.one * 0.1f, new Color(1f, 0.25f, 0.2f));
                red.AddComponent<HandednessFilter>().allowedHand = InteractorHandedness.Right;
            }

            Label(ctx.content, top + new Vector3(-0.5f, 0.45f, 0f), "LEFT hand only\n(HandednessFilter)", 0.45f);
            Label(ctx.content, top + new Vector3(0.5f, 0.45f, 0f), "RIGHT hand only\n(HandednessFilter)", 0.45f);

            // Vault: the lid can only be opened while the padlock is out of its socket (SocketConditionFilter).
            var vaultPos = new Vector3(1.8f, 0f, 1.6f);
            var body = Prim(PrimitiveType.Cube, "Vault Body", ctx.content, vaultPos + Vector3.up * 0.4f, new Vector3(0.6f, 0.8f, 0.6f), Mat("Vault", new Color(0.4f, 0.42f, 0.45f), metallic: 0.6f));
            var lid = Prim(PrimitiveType.Cube, "Vault Lid", ctx.content, vaultPos + Vector3.up * 0.83f, new Vector3(0.6f, 0.06f, 0.6f), Mat("Vault Lid", new Color(0.55f, 0.57f, 0.6f), metallic: 0.6f));
            var lidRb = lid.AddComponent<Rigidbody>();
            lidRb.mass = 2f;
            var hinge = lid.AddComponent<HingeJoint>();
            hinge.connectedBody = null;
            hinge.anchor = new Vector3(0f, 0f, 0.5f);
            hinge.axis = Vector3.right;
            hinge.useLimits = true;
            hinge.limits = new JointLimits { min = -110f, max = 0f };
            var lidGrab = lid.AddComponent<XRGrabInteractable>();
            lidGrab.movementType = MovementType.VelocityTracking;
            lidGrab.useDynamicAttach = true;
            lidGrab.throwOnDetach = false;
            lid.AddComponent<InteractionFeedback>();
            var lockSocket = Socket(ctx, "Padlock Socket", vaultPos + new Vector3(0f, 0.6f, -0.36f), LayerKey, out var ring);
            var filter = lid.AddComponent<SocketConditionFilter>();
            filter.socket = lockSocket;
            filter.requireSocketEmpty = true;
            var padlock = GrabPrim(PrimitiveType.Cube, "Padlock", ctx.content, lockSocket.transform.position, new Vector3(0.1f, 0.12f, 0.05f), new Color(1f, 0.8f, 0.2f));
            padlock.GetComponent<XRGrabInteractable>().interactionLayers = LayerDefault | LayerKey;
            GrabPrim(PrimitiveType.Sphere, "Treasure", ctx.content, vaultPos + Vector3.up * 0.55f, Vector3.one * 0.12f, new Color(1f, 0.85f, 0.1f));
            Label(ctx.content, vaultPos + new Vector3(0f, 1.4f, 0f), "Remove the padlock to open the lid\n(SocketConditionFilter = custom IXRSelectFilter)", 0.45f);
            Object.DestroyImmediate(body.GetComponent<BoxCollider>());
            // Hollow body so the treasure fits: four walls + bottom.
            var vm = Mat("Vault", Color.gray);
            Child(PrimitiveType.Cube, "Wall", body.transform, new Vector3(0f, 0f, 0.47f), new Vector3(1f, 1f, 0.06f), vm);
            Child(PrimitiveType.Cube, "Wall", body.transform, new Vector3(0f, 0f, -0.47f), new Vector3(1f, 1f, 0.06f), vm);
            Child(PrimitiveType.Cube, "Wall", body.transform, new Vector3(0.47f, 0f, 0f), new Vector3(0.06f, 1f, 1f), vm);
            Child(PrimitiveType.Cube, "Wall", body.transform, new Vector3(-0.47f, 0f, 0f), new Vector3(0.06f, 1f, 1f), vm);
            Child(PrimitiveType.Cube, "Bottom", body.transform, new Vector3(0f, -0.3f, 0f), new Vector3(1f, 0.06f, 1f), vm);
            body.GetComponent<MeshRenderer>().enabled = false;
        }

        static void BuildConstrained(Ctx ctx)
        {
            var lamp = LampAt(ctx.content, new Vector3(0f, 0f, 3f), "Controlled Lamp", false);
            var table = Table(ctx.content, new Vector3(0f, 0f, 1.1f), new Vector3(2.2f, 0.85f, 0.6f));
            var top = table.transform.position + Vector3.up * 0.025f;

            // Lever -> lamp on/off
            var lever = Lever(ctx, top + new Vector3(-0.85f, 0f, 0f));
            UnityEventTools.AddPersistentListener(lever.onLeverOn, lamp.TurnOn);
            UnityEventTools.AddPersistentListener(lever.onLeverOff, lamp.TurnOff);
            Label(ctx.content, top + new Vector3(-0.85f, 0.45f, 0f), "Lever\non / off", 0.4f);

            // Knob -> hue
            var knob = Knob(ctx, top + new Vector3(-0.4f, 0f, 0f), 0);
            UnityEventTools.AddPersistentListener(knob.onValueChanged, lamp.SetHue);
            Label(ctx.content, top + new Vector3(-0.4f, 0.3f, 0f), "Knob\ncolour", 0.4f);

            // Detent knob -> intensity
            var detent = Knob(ctx, top + new Vector3(0f, 0f, 0f), 6);
            UnityEventTools.AddPersistentListener(detent.onValueChanged, lamp.SetIntensity01);
            Label(ctx.content, top + new Vector3(0f, 0.3f, 0f), "Detent knob\nintensity", 0.4f);

            // Slider -> height
            var slider = Slider(ctx, top + new Vector3(0.45f, 0f, 0f), Quaternion.identity);
            UnityEventTools.AddPersistentListener(slider.onValueChanged, lamp.SetHeight01);
            Label(ctx.content, top + new Vector3(0.45f, 0.3f, 0.2f), "Slider\nheight", 0.4f);

            // Joystick -> cart
            var joystick = Joystick(ctx, top + new Vector3(0.9f, 0f, 0f));
            var arena = Prim(PrimitiveType.Cube, "Cart Arena", ctx.content, new Vector3(2.4f, 0.01f, 1.6f), new Vector3(2f, 0.02f, 2f), Mat("Arena", new Color(0.15f, 0.3f, 0.2f)), false);
            var cart = Prim(PrimitiveType.Cube, "Toy Cart", ctx.content, arena.transform.position + Vector3.up * 0.08f, new Vector3(0.2f, 0.12f, 0.3f), Mat("Cart", new Color(1f, 0.3f, 0.2f)), false);
            Child(PrimitiveType.Cube, "Nose", cart.transform, new Vector3(0f, 0.3f, 0.45f), new Vector3(0.6f, 0.4f, 0.2f), Mat("Cart Nose", Color.white), false);
            var toy = cart.AddComponent<ToyCart>();
            toy.areaHalfSize = new Vector2(0.9f, 0.9f);
            UnityEventTools.AddPersistentListener(joystick.onValueChanged, toy.SetInput);
            Label(ctx.content, top + new Vector3(0.9f, 0.45f, 0f), "Joystick\ndrive the cart", 0.4f);

            // Physics door on a hinge.
            Door(ctx, new Vector3(-2.6f, 0f, 2f), Quaternion.Euler(0f, 60f, 0f), out _, out _);
            Label(ctx.content, new Vector3(-2.6f, 2.4f, 2f), "Hinge door (HingeJoint +\nvelocity tracking grab)", 0.45f);
        }

        // --------------------------------------------------------------- constrained interactable factories

        public static XRLever Lever(Ctx ctx, Vector3 position, float scale = 1f)
        {
            var root = Empty("Lever", ctx.content, position);
            Child(PrimitiveType.Cube, "Base", root.transform, new Vector3(0f, 0.02f, 0f), new Vector3(0.12f, 0.04f, 0.16f) * scale, Mat("Metal Dark", Color.gray), false);
            var handle = Empty("Handle Pivot", root.transform, position + Vector3.up * 0.04f * scale);
            Child(PrimitiveType.Cylinder, "Stick", handle.transform, new Vector3(0f, 0.1f, 0f) * scale, new Vector3(0.02f, 0.1f, 0.02f) * scale, Mat("Metal Light", new Color(0.8f, 0.8f, 0.85f), metallic: 0.8f), false);
            var ball = Child(PrimitiveType.Sphere, "Grip", handle.transform, new Vector3(0f, 0.2f, 0f) * scale, Vector3.one * 0.06f * scale, Mat("Lever Grip", new Color(1f, 0.25f, 0.2f)));
            ball.GetComponent<SphereCollider>().radius = 0.9f;
            var lever = root.AddComponent<XRLever>();
            lever.handle = handle.transform;
            root.AddComponent<InteractionFeedback>();
            return lever;
        }

        public static XRKnob Knob(Ctx ctx, Vector3 position, int detents)
        {
            var root = Empty(detents > 0 ? "Detent Knob" : "Knob", ctx.content, position);
            var handle = Empty("Handle", root.transform, position);
            var cap = Child(PrimitiveType.Cylinder, "Cap", handle.transform, new Vector3(0f, 0.025f, 0f), new Vector3(0.1f, 0.025f, 0.1f), Mat("Knob", new Color(0.25f, 0.25f, 0.3f)));
            cap.GetComponent<Collider>().isTrigger = false;
            Child(PrimitiveType.Cube, "Pointer", handle.transform, new Vector3(0f, 0.052f, 0.03f), new Vector3(0.01f, 0.006f, 0.04f), Mat("Pointer White", Color.white, emission: Color.white * 0.5f), false);
            var knob = root.AddComponent<XRKnob>();
            knob.handle = handle.transform;
            knob.detents = detents;
            knob.startValue = detents > 0 ? 0.8f : 0.1f;
            root.AddComponent<InteractionFeedback>();
            return knob;
        }

        public static XRLinearSlider Slider(Ctx ctx, Vector3 position, Quaternion rotation)
        {
            var root = Empty("Linear Slider", ctx.content, position, rotation);
            Child(PrimitiveType.Cube, "Track", root.transform, new Vector3(0f, 0.01f, 0f), new Vector3(0.04f, 0.02f, 0.36f), Mat("Metal Dark", Color.gray), false);
            var handle = Child(PrimitiveType.Cube, "Handle", root.transform, new Vector3(0f, 0.035f, 0f), new Vector3(0.07f, 0.04f, 0.05f), Mat("Slider Handle", new Color(0.3f, 0.7f, 1f)));
            var slider = root.AddComponent<XRLinearSlider>();
            slider.handle = handle.transform;
            slider.startValue = 0.5f;
            root.AddComponent<InteractionFeedback>();
            return slider;
        }

        public static XRJoystick Joystick(Ctx ctx, Vector3 position)
        {
            var root = Empty("Joystick", ctx.content, position);
            Child(PrimitiveType.Cylinder, "Base", root.transform, new Vector3(0f, 0.015f, 0f), new Vector3(0.12f, 0.015f, 0.12f), Mat("Metal Dark", Color.gray), false);
            var pivot = Empty("Pivot", root.transform, position + Vector3.up * 0.03f);
            Child(PrimitiveType.Cylinder, "Stick", pivot.transform, new Vector3(0f, 0.07f, 0f), new Vector3(0.02f, 0.07f, 0.02f), Mat("Metal Light", Color.white), false);
            Child(PrimitiveType.Sphere, "Top", pivot.transform, new Vector3(0f, 0.15f, 0f), Vector3.one * 0.05f, Mat("Joystick Top", new Color(0.2f, 0.9f, 0.4f)));
            var js = root.AddComponent<XRJoystick>();
            js.handle = pivot.transform;
            root.AddComponent<InteractionFeedback>();
            return js;
        }

        public static GameObject Door(Ctx ctx, Vector3 position, Quaternion rotation, out XRGrabInteractable grab, out Rigidbody body)
        {
            var root = Empty("Door Frame", ctx.content, position, rotation);
            var frameMat = Mat("Door Frame", new Color(0.35f, 0.25f, 0.18f));
            Child(PrimitiveType.Cube, "Post L", root.transform, new Vector3(-0.55f, 1.05f, 0f), new Vector3(0.1f, 2.1f, 0.15f), frameMat);
            Child(PrimitiveType.Cube, "Post R", root.transform, new Vector3(0.55f, 1.05f, 0f), new Vector3(0.1f, 2.1f, 0.15f), frameMat);
            Child(PrimitiveType.Cube, "Top", root.transform, new Vector3(0f, 2.15f, 0f), new Vector3(1.2f, 0.1f, 0.15f), frameMat);
            var door = Child(PrimitiveType.Cube, "Door", root.transform, new Vector3(0f, 1.02f, 0f), new Vector3(0.98f, 2f, 0.05f), Mat("Door", new Color(0.6f, 0.42f, 0.28f)));
            Child(PrimitiveType.Sphere, "Knob", door.transform, new Vector3(0.4f, 0f, -0.8f), new Vector3(0.06f, 0.03f, 1.2f), Mat("Metal Light", Color.white));
            Child(PrimitiveType.Sphere, "Knob Back", door.transform, new Vector3(0.4f, 0f, 0.8f), new Vector3(0.06f, 0.03f, 1.2f), Mat("Metal Light", Color.white));
            body = door.AddComponent<Rigidbody>();
            body.mass = 8f;
            body.angularDamping = 2f;
            var hinge = door.AddComponent<HingeJoint>();
            hinge.anchor = new Vector3(-0.5f, 0f, 0f);
            hinge.axis = Vector3.up;
            hinge.useLimits = true;
            hinge.limits = new JointLimits { min = -100f, max = 100f };
            grab = door.AddComponent<XRGrabInteractable>();
            grab.movementType = MovementType.VelocityTracking;
            grab.useDynamicAttach = true;
            grab.throwOnDetach = false;
            grab.trackRotation = false;
            door.AddComponent<InteractionFeedback>();
            return door;
        }
    }
}
