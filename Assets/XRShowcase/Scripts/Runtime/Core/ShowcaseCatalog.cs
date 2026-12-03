using System;

namespace XRShowcase
{
    public enum ShowcaseCategory
    {
        Hub,
        Fundamentals,
        Interaction,
        UI,
        Locomotion,
        Hands,
        MixedReality,
        Platform,
        Creative,
    }

    [Serializable]
    public struct ShowcaseEntry
    {
        public string sceneName;
        public string title;
        public ShowcaseCategory category;
        public string summary;
        public string tryThis;

        public ShowcaseEntry(string sceneName, string title, ShowcaseCategory category, string summary, string tryThis)
        {
            this.sceneName = sceneName;
            this.title = title;
            this.category = category;
            this.summary = summary;
            this.tryThis = tryThis;
        }
    }

    /// <summary>
    /// Single source of truth for every scene in the showcase. Used by the hub menu at runtime
    /// and by the editor scene builder (titles, info panels and build settings order).
    /// </summary>
    public static class ShowcaseCatalog
    {
        public const string HubScene = "00_Hub";
        public const string ScenesFolder = "Assets/XRShowcase/Scenes";

        public static readonly ShowcaseEntry[] Entries =
        {
            new(HubScene, "XR Showcase Hub", ShowcaseCategory.Hub,
                "Pick any feature scene. Scenes go from the most basic XR building blocks to complete creative experiences.",
                "Point with a controller ray (or pinch with your hand) and select a scene. Press the LEFT MENU button in any scene to come back here."),

            // ---------------- Fundamentals ----------------
            new("01_TrackingAndOrigin", "Tracking & XR Origin", ShowcaseCategory.Fundamentals,
                "XR Origin, Camera Offset and Tracked Pose Drivers: how the head, controllers and hands are tracked and mapped into the scene.",
                "Look at the live pose readout. Switch between Floor and Device tracking origin, and use Recenter to move the origin to the marker."),
            new("02_ControllerInputAndHaptics", "Controller Input & Haptics", ShowcaseCategory.Fundamentals,
                "Input System actions for every controller control (trigger, grip, thumbstick, buttons) and haptic impulses.",
                "Press every button and watch the bars. Touch the haptic pads with each hand: each one plays a different amplitude/duration."),
            new("03_InteractionEvents", "Interaction States & Events", ShowcaseCategory.Fundamentals,
                "XR Simple Interactable lifecycle: hover, select, activate, focus. Every event is logged in real time.",
                "Hover, grab (grip) and activate (trigger) the shapes. Read the event log to understand the order of XRI events."),

            // ---------------- Interaction ----------------
            new("04_DirectGrabAndThrow", "Direct Grab & Throw", ShowcaseCategory.Interaction,
                "XR Grab Interactable with the three movement types (Instantaneous, Kinematic, Velocity Tracking), attach points, dynamic attach and throwing.",
                "Grab each object with your hand/controller. Compare how the movement types feel and throw them at the wall."),
            new("05_RayAndFarGrab", "Ray Interaction & Far Grab", ShowcaseCategory.Interaction,
                "Near-Far interactor: far casting, far attach modes (near vs far), snap volumes and the curved ray visuals.",
                "Aim at distant objects and grab them. Some pull to your hand, others stay at the end of the ray. Aim near the snap volume to see the ray snap."),
            new("06_PokeInteraction", "Poke Interaction", ShowcaseCategory.Interaction,
                "XR Poke Interactor + XR Poke Filter: physical buttons that respond to a finger or controller tip from a given direction.",
                "Push the buttons with your index finger or controller tip. Each button toggles the light of its colour."),
            new("07_GazeInteraction", "Gaze & Eye Tracking", ShowcaseCategory.Interaction,
                "XR Gaze Interactor (eye gaze on supported devices, head gaze otherwise): gaze hover, dwell-to-select and gaze assistance for rays.",
                "Look at the orbs to highlight them. Keep looking to dwell-select. Gaze-assisted targets help your controller ray snap to what you look at."),
            new("08_Sockets", "Socket Interactors", ShowcaseCategory.Interaction,
                "XR Socket Interactor: snapping objects into receptacles with hover previews, recycle delay and starting selections.",
                "Place the shapes in the matching sockets. The battery socket powers the lamp."),
            new("09_GrabTransformers", "Grab Transformers & Two-Hand Grab", ShowcaseCategory.Interaction,
                "XR General Grab Transformer: two-handed grab, two-handed scaling, axis-constrained movement and multiple-select interactables.",
                "Grab the big crate with both hands to rotate and scale it. The slider block only moves along one axis."),
            new("10_LayersAndFilters", "Interaction Layers & Filters", ShowcaseCategory.Interaction,
                "Interaction Layer Masks plus custom Select/Hover filters to control which interactor can interact with which object.",
                "Only the left hand can grab blue objects and only the right hand red ones. The vault box only opens while the padlock is removed."),
            new("11_ConstrainedInteractables", "Levers, Knobs, Sliders & Doors", ShowcaseCategory.Interaction,
                "Custom XR Base Interactable subclasses (lever, knob, linear slider, joystick) and a physics hinge door.",
                "Pull the lever, turn the knob and move the slider: they drive the lamp colour, intensity and height. Use the joystick to drive the toy cart."),

            // ---------------- UI ----------------
            new("12_WorldSpaceUI", "World-Space UI (uGUI)", ShowcaseCategory.UI,
                "Tracked Device Graphic Raycaster + XR UI Input Module: buttons, toggles, sliders, dropdowns and scroll views usable with rays, poke and hands.",
                "Use the panel with your ray or poke it with your finger. Change the light colour, sky and object rotation from UI."),
            new("13_UIToolkitAndKeyboard", "UI Toolkit, Grab UI & Spatial Keyboard", ShowcaseCategory.UI,
                "World-space UI Toolkit panels, grabbable UI windows and the XRI Spatial Keyboard.",
                "Grab the UI windows by their handle and move them around. Select an input field to type with the spatial keyboard."),

            // ---------------- Locomotion ----------------
            new("14_Teleportation", "Teleportation", ShowcaseCategory.Locomotion,
                "Teleportation Provider with Teleportation Areas, Anchors (with forced orientation) and Multi-Anchor Volumes.",
                "Push the RIGHT thumbstick forward, aim and release to teleport. Try the anchors (they fix your rotation) and the multi-anchor island."),
            new("15_MoveTurnComfort", "Continuous Move, Turn & Comfort", ShowcaseCategory.Locomotion,
                "Continuous Move, Snap Turn, Continuous Turn and the Tunneling Vignette comfort option.",
                "Use the LEFT thumbstick to walk. Toggle smooth/snap turn and the comfort vignette on the panel."),
            new("16_Climbing", "Climbing", ShowcaseCategory.Locomotion,
                "Climb Provider + Climb Interactables: ladders, climbing walls and climb-teleport.",
                "Grab the handholds with grip and pull yourself up. Reach the platform at the top."),
            new("17_GrabMove", "Grab Move & World Manipulation", ShowcaseCategory.Locomotion,
                "Grab Move and Two-Handed Grab Move providers: grab the air to pull, rotate and scale yourself in the world.",
                "Enable Grab Move on the panel, then hold both grips and pull/rotate/spread your hands to move through the miniature city."),
            new("18_GravityAndJump", "Gravity & Jump", ShowcaseCategory.Locomotion,
                "Gravity Provider and Jump Provider working with continuous movement on a platforming course.",
                "Walk with the left stick and jump with the RIGHT primary button (A). Reach the golden platform."),

            // ---------------- Hands ----------------
            new("19_HandTracking", "Hand Tracking & Hand Interactions", ShowcaseCategory.Hands,
                "XR Hands subsystem: hand joints visualisation, pinch, poke and grab with bare hands using the same interactables as controllers.",
                "Put the controllers down. Pinch to grab objects, poke the buttons and read the live joint data."),
            new("20_HandGestures", "Hand Gestures & Poses", ShowcaseCategory.Hands,
                "XR Hands gesture API (hand shapes & poses) plus a custom joint-based detector: pinch, fist, point, open palm, thumbs-up.",
                "Make each gesture with either hand and watch the indicators light up."),

            // ---------------- Mixed Reality ----------------
            new("21_Passthrough", "Passthrough", ShowcaseCategory.MixedReality,
                "AR Session + AR Camera Manager on Meta Quest: see-through mixed reality with a transparent camera background.",
                "Toggle passthrough and the virtual room. Grab objects in your real room."),
            new("22_PlaneDetection", "Plane Detection & Classification", ShowcaseCategory.MixedReality,
                "AR Plane Manager: floors, walls, tables and ceilings from the Quest scene model with their semantic classifications.",
                "Planes appear with labels. Aim and press TRIGGER to drop objects onto real surfaces."),
            new("23_BoundingBoxes", "3D Bounding Boxes", ShowcaseCategory.MixedReality,
                "AR Bounding Box Manager: furniture (tables, couches, screens...) as labelled 3D boxes.",
                "Your furniture shows up as labelled boxes. Throw balls at them: they are physical colliders."),
            new("24_SpatialAnchors", "Spatial Anchors & Persistence", ShowcaseCategory.MixedReality,
                "AR Anchor Manager: create anchors, save them to the device, load them in a later session and erase them.",
                "Press TRIGGER to place anchored markers. Save, quit, come back and Load: they reappear in the same real place."),
            new("25_SceneMeshing", "Scene Meshing & Physics", ShowcaseCategory.MixedReality,
                "AR Mesh Manager: the room mesh as visible geometry and physics colliders.",
                "Toggle the mesh visualisation and press A to throw bouncing balls against your real furniture."),
            new("26_Occlusion", "Depth Occlusion", ShowcaseCategory.MixedReality,
                "AR Occlusion Manager + AR Shader Occlusion: real objects (and your hands) hide virtual content using the environment depth.",
                "Walk around the virtual pillars and put your hand in front of them. Toggle occlusion to compare."),
            new("27_SharedAnchors", "Colocation & Shared Anchors", ShowcaseCategory.MixedReality,
                "Meta colocation discovery + shared spatial anchors: two headsets in the same room see content in the same real place.",
                "Headset A presses Host and places an anchor. Headset B presses Join. Both see the same shared object."),

            // ---------------- Platform / Rendering ----------------
            new("28_CompositionLayers", "Composition Layers", ShowcaseCategory.Platform,
                "XR Composition Layers: quad and cylinder layers composited by the runtime for razor-sharp text and video.",
                "Compare the sharpness of the regular mesh panel vs the composition layer panels (best seen in headset)."),
            new("29_DisplayAndPerformance", "Display, Foveation & Boundary", ShowcaseCategory.Platform,
                "Display refresh rate, foveated rendering level, render scale and boundary visibility (Meta OpenXR display utilities).",
                "Change the refresh rate, foveation and resolution and watch the frame timing panel."),

            // ---------------- Creative ----------------
            new("30_EscapeRoom", "Creative: Escape Room", ShowcaseCategory.Creative,
                "Sockets + levers + knobs + poke keypad + drawers + hinge door combined into a small puzzle.",
                "Find the key, open the drawer, read the code, dial it in, socket the fuse and pull the lever to escape!"),
            new("31_TargetRange", "Creative: Target Range", ShowcaseCategory.Creative,
                "Grab + activate + haptics + teleport anchors + UI scoreboard in an arcade shooting gallery.",
                "Grab a blaster, pull the trigger to shoot. Teleport between firing positions and beat the timer."),
            new("32_PaintStudio", "Creative: VR Paint Studio", ShowcaseCategory.Creative,
                "Activate-to-paint brushes, poke colour swatches, UI brush settings and two-handed grabbing/scaling of the artwork.",
                "Grab a brush, hold TRIGGER to paint in 3D. Poke a swatch to change colour. Grab the artwork with two hands to scale it."),
            new("33_MusicRoom", "Creative: Music Room", ShowcaseCategory.Creative,
                "Poke and direct interaction with hands or controllers as instruments, with knobs controlling pitch and volume.",
                "Hit the drum pads and the xylophone with your hands, controllers or the mallets. Turn the knobs to change the sound."),
            new("34_ClimbingTower", "Creative: Climbing Tower", ShowcaseCategory.Creative,
                "Climbing + gravity + jump + continuous move + comfort vignette in a vertical challenge with a timer.",
                "Climb, walk and jump your way to the top as fast as you can."),
            new("35_MRBallPit", "Creative: Mixed Reality Ball Pit", ShowcaseCategory.Creative,
                "Passthrough + planes + scene mesh + anchors: throw balls that bounce on your real furniture and hit an anchored target.",
                "Place the target with TRIGGER, then grab and throw the balls (or press A to launch) at it."),
            new("36_HandMagic", "Creative: Hand Magic", ShowcaseCategory.Creative,
                "Gesture-driven spells using XR Hands: open palm to summon a fireball, push to cast it, fist to shield, pinch to pull objects.",
                "Without controllers: open your palm upwards to summon, push forward to throw, make a fist to raise a shield."),
        };

        public static bool TryFind(string sceneName, out ShowcaseEntry entry)
        {
            foreach (var e in Entries)
            {
                if (e.sceneName == sceneName)
                {
                    entry = e;
                    return true;
                }
            }

            entry = default;
            return false;
        }

        public static string CategoryLabel(ShowcaseCategory category) => category switch
        {
            ShowcaseCategory.Fundamentals => "Fundamentals",
            ShowcaseCategory.Interaction => "Interaction",
            ShowcaseCategory.UI => "UI",
            ShowcaseCategory.Locomotion => "Locomotion",
            ShowcaseCategory.Hands => "Hands",
            ShowcaseCategory.MixedReality => "Mixed Reality",
            ShowcaseCategory.Platform => "Platform & Rendering",
            ShowcaseCategory.Creative => "Creative Examples",
            _ => category.ToString(),
        };
    }
}
