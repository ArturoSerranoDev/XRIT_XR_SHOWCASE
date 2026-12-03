using TMPro;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace XRShowcase.Editor
{
    public static partial class ShowcaseBuilder
    {
        static void BuildHub(Ctx ctx)
        {
            var canvas = UIFactory.CreateWorldCanvas("Hub Menu", ctx.content, new Vector3(0f, 1.55f, 2.6f), Quaternion.identity, new Vector2(2700f, 1650f));
            canvas.gameObject.AddComponent<HubMenu>();

            // Decorative exhibits around the hub that hint at the categories.
            var accent = Mat("Hub Accent", new Color(0.2f, 0.55f, 1f), emission: new Color(0.1f, 0.3f, 0.7f));
            for (var i = 0; i < 8; i++)
            {
                var a = Mathf.Lerp(-150f, -30f, i / 7f) * Mathf.Deg2Rad;
                var pos = new Vector3(Mathf.Cos(a) * 4.5f, 0f, -Mathf.Sin(a) * 4.5f + 0.5f);
                var pillar = Prim(PrimitiveType.Cylinder, "Pillar", ctx.environment, pos + Vector3.up * 1.5f, new Vector3(0.25f, 1.5f, 0.25f), accent);
                pillar.AddComponent<Floater>().amplitude = 0.08f;
            }

            // A couple of toys to play with while choosing.
            var table = Table(ctx.content, new Vector3(1.3f, 0f, 0.9f), new Vector3(0.8f, 0.8f, 0.6f));
            GrabPrim(PrimitiveType.Cube, "Toy Cube", ctx.content, table.transform.position + new Vector3(-0.2f, 0.1f, 0f), Vector3.one * 0.1f, new Color(1f, 0.5f, 0.2f));
            GrabPrim(PrimitiveType.Sphere, "Toy Ball", ctx.content, table.transform.position + new Vector3(0.15f, 0.1f, 0f), Vector3.one * 0.1f, new Color(0.3f, 0.8f, 1f));
            Label(ctx.content, new Vector3(1.3f, 1.25f, 0.9f), "Warm up: grab & throw!", 0.6f);
        }

        static void BuildTracking(Ctx ctx)
        {
            var canvas = Panel(ctx, "Tracking Panel", new Vector3(0.6f, 1.45f, 2.2f), new Vector2(1250f, 820f), out var group);
            var text = UIFactory.CreateText(group, "...", 26f, UIFactory.TextColor, TextAlignmentOptions.TopLeft, FontStyles.Normal, 560f);
            var row = UIFactory.CreateHorizontalGroup(group, 80f, 16f);
            var floor = UIFactory.CreateButton(row, "Origin: Floor");
            var device = UIFactory.CreateButton(row, "Origin: Device");
            var recenter = UIFactory.CreateButton(row, "Recenter on marker", 80f, new Color(0.25f, 0.45f, 0.3f));

            var marker = Empty("Recenter Marker", ctx.content, new Vector3(2.5f, 0f, 1.5f), Quaternion.Euler(0f, -90f, 0f));
            Child(PrimitiveType.Cylinder, "Disc", marker.transform, Vector3.zero, new Vector3(0.7f, 0.01f, 0.7f), Mat("Marker Orange", new Color(1f, 0.55f, 0.1f), emission: new Color(0.5f, 0.25f, 0f)), false);
            Child(PrimitiveType.Cube, "Arrow", marker.transform, new Vector3(0f, 0.02f, 0.3f), new Vector3(0.1f, 0.02f, 0.3f), Mat("Marker Orange", Color.white), false);
            Label(ctx.content, new Vector3(2.5f, 0.6f, 1.5f), "Recenter target\n(forward = arrow)", 0.5f);

            var display = canvas.gameObject.AddComponent<TrackingInfoDisplay>();
            display.output = text;
            display.floorButton = floor;
            display.deviceButton = device;
            display.recenterButton = recenter;
            display.recenterTarget = marker.transform;

            // A "hologram" driven directly by a Tracked Pose Driver bound to the right controller, offset 1.2 m forward.
            var holoRoot = Empty("Tracked Pose Driver Hologram (offset)", ctx.content, new Vector3(0f, 0f, 1.2f));
            var holo = Child(PrimitiveType.Cube, "Right Controller Hologram", holoRoot.transform, Vector3.zero, new Vector3(0.06f, 0.04f, 0.14f),
                Mat("Hologram", new Color(0.3f, 0.9f, 1f, 0.5f), true, new Color(0.1f, 0.5f, 0.6f)), false);
            var tpd = holo.AddComponent<TrackedPoseDriver>();
            tpd.positionInput = new InputActionProperty(new InputAction("Position", binding: "<XRController>{RightHand}/devicePosition"));
            tpd.rotationInput = new InputActionProperty(new InputAction("Rotation", binding: "<XRController>{RightHand}/deviceRotation"));
            Label(ctx.content, new Vector3(-0.4f, 2.1f, 1.8f), "The blue box is a Tracked Pose Driver\nbound to the right controller,\nparented 1.2 m ahead of the origin.", 0.45f);

            // Axis gizmo at the world origin.
            Child(PrimitiveType.Cube, "X", ctx.content, new Vector3(0.25f, 0.01f, 0f), new Vector3(0.5f, 0.01f, 0.01f), Mat("Axis X", Color.red, emission: Color.red * 0.5f), false);
            Child(PrimitiveType.Cube, "Z", ctx.content, new Vector3(0f, 0.01f, 0.25f), new Vector3(0.01f, 0.01f, 0.5f), Mat("Axis Z", Color.blue, emission: Color.blue * 0.5f), false);
        }

        static void BuildControllerInput(Ctx ctx)
        {
            var canvas = UIFactory.CreateWorldCanvas("Input Panel", ctx.content, new Vector3(0.5f, 1.5f, 2.2f), Quaternion.identity, new Vector2(1500f, 720f));
            var row = new GameObject("Columns", typeof(RectTransform));
            row.layer = canvas.gameObject.layer;
            row.transform.SetParent(canvas.transform, false);
            UIFactory.Stretch((RectTransform)row.transform, 20f);
            var h = row.AddComponent<UnityEngine.UI.HorizontalLayoutGroup>();
            h.spacing = 30f;
            h.childForceExpandWidth = true;
            h.childControlWidth = true;
            h.childControlHeight = true;
            var left = UIFactory.CreateVerticalGroup(row.transform, 6f, 10);
            var right = UIFactory.CreateVerticalGroup(row.transform, 6f, 10);
            var display = canvas.gameObject.AddComponent<ControllerInputDisplay>();
            display.leftColumn = left;
            display.rightColumn = right;

            // Haptic pads: touch / grab / trigger them.
            var table = Table(ctx.content, new Vector3(0.5f, 0f, 1.0f), new Vector3(1.6f, 0.85f, 0.5f));
            float[] amps = { 0.1f, 0.3f, 0.5f, 0.8f, 1f };
            float[] durs = { 0.05f, 0.1f, 0.2f, 0.35f, 0.6f };
            for (var i = 0; i < amps.Length; i++)
            {
                var pos = table.transform.position + new Vector3(-0.6f + i * 0.3f, 0.06f, 0f);
                var c = Color.Lerp(new Color(0.3f, 0.6f, 1f), new Color(1f, 0.3f, 0.2f), i / 4f);
                var pad = Prim(PrimitiveType.Cube, $"Haptic Pad {i + 1}", ctx.content, pos, new Vector3(0.2f, 0.07f, 0.2f), Mat($"Haptic {i}", c));
                pad.AddComponent<XRSimpleInteractable>();
                pad.AddComponent<InteractionFeedback>();
                var hp = pad.AddComponent<HapticPad>();
                hp.amplitude = amps[i];
                hp.duration = durs[i];
                Label(ctx.content, pos + new Vector3(0f, 0.2f, 0f), $"amp {amps[i]:0.0}\n{durs[i] * 1000f:0} ms", 0.35f);
            }

            Label(ctx.content, table.transform.position + new Vector3(0f, 0.45f, 0.1f), "HAPTIC PADS - hover, grab or trigger", 0.5f);
        }

        static void BuildInteractionEvents(Ctx ctx)
        {
            var table = Table(ctx.content, new Vector3(0f, 0f, 1.0f), new Vector3(1.4f, 0.85f, 0.6f));
            var top = table.transform.position + Vector3.up * 0.1f;

            var simple = Prim(PrimitiveType.Cube, "Simple Interactable (cube)", ctx.content, top + new Vector3(-0.45f, 0.05f, 0f), Vector3.one * 0.15f, Mat("Events Cube", new Color(0.8f, 0.8f, 0.85f)));
            simple.AddComponent<XRSimpleInteractable>();
            simple.AddComponent<InteractionFeedback>();
            Label(ctx.content, simple.transform.position + Vector3.up * 0.25f, "XRSimpleInteractable", 0.4f);

            var grab = GrabPrim(PrimitiveType.Sphere, "Grab Interactable (sphere)", ctx.content, top + new Vector3(0f, 0.05f, 0f), Vector3.one * 0.14f, new Color(0.8f, 0.8f, 0.85f));
            Label(ctx.content, grab.transform.position + Vector3.up * 0.25f, "XRGrabInteractable", 0.4f);

            var multi = GrabPrim(PrimitiveType.Capsule, "Multi-select Grab (capsule)", ctx.content, top + new Vector3(0.45f, 0.1f, 0f), new Vector3(0.1f, 0.1f, 0.1f), new Color(0.8f, 0.8f, 0.85f));
            multi.GetComponent<XRGrabInteractable>().selectMode = InteractableSelectMode.Multiple;
            Label(ctx.content, multi.transform.position + Vector3.up * 0.25f, "Select Mode: Multiple\n(grab with both hands)", 0.4f);

            var log = Panel(ctx, "Event Log", new Vector3(1.4f, 1.5f, 1.8f), new Vector2(1100f, 760f), out var group, 4f);
            UIFactory.CreateText(group, "<b>EVENT LOG</b>  (newest at the bottom)", 30f, UIFactory.AccentColor, TextAlignmentOptions.TopLeft, FontStyles.Normal, 44f);
            var text = UIFactory.CreateText(group, string.Empty, 22f, UIFactory.TextColor, TextAlignmentOptions.TopLeft, FontStyles.Normal, 660f);
            var logger = log.gameObject.AddComponent<InteractionEventLog>();
            logger.output = text;
            logger.interactables.Add(simple.GetComponent<XRSimpleInteractable>());
            logger.interactables.Add(grab.GetComponent<XRGrabInteractable>());
            logger.interactables.Add(multi.GetComponent<XRGrabInteractable>());
            logger.autoFindAll = false;
        }
    }
}
