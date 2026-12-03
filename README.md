# XRIT XR Showcase

A Unity 6 project that demonstrates the XR features available through Unity's own XR stack:
**XR Interaction Toolkit 3.7**, **XR Hands**, **AR Foundation 6.7**, **Unity OpenXR: Meta 2.7** and
**XR Composition Layers**. It targets Meta Quest (3 / 3S / Pro) through OpenXR, and also runs in the editor with the
XR Interaction Simulator.

The project has 36 feature scenes and a hub. They run from the most basic building blocks to complete creative
experiences that combine several features. Every scene is **generated from code**
(`Assets/XRShowcase/Scripts/Editor/ShowcaseBuilder.*.cs`), so the whole showcase can be rebuilt or extended
reproducibly.

## Scenes

| # | Scene | Category |
|---|-------|----------|
| 00 | Hub: pick any scene; press the **left menu button** (or `Home`/`Backspace`) anywhere to come back | Hub |
| 01 | Tracking & XR Origin | Fundamentals |
| 02 | Controller Input & Haptics | Fundamentals |
| 03 | Interaction States & Events | Fundamentals |
| 04 | Direct Grab & Throw | Interaction |
| 05 | Ray Interaction & Far Grab | Interaction |
| 06 | Poke Interaction | Interaction |
| 07 | Gaze & Eye Tracking | Interaction |
| 08 | Socket Interactors | Interaction |
| 09 | Grab Transformers & Two-Hand Grab | Interaction |
| 10 | Interaction Layers & Filters | Interaction |
| 11 | Levers, Knobs, Sliders & Doors | Interaction |
| 12 | World-Space UI (uGUI) | UI |
| 13 | UI Toolkit, Grab UI & Spatial Keyboard | UI |
| 14 | Teleportation | Locomotion |
| 15 | Continuous Move, Turn & Comfort (vignette) | Locomotion |
| 16 | Climbing | Locomotion |
| 17 | Grab Move & World Manipulation | Locomotion |
| 18 | Gravity & Jump | Locomotion |
| 19 | Hand Tracking & Hand Interactions | Hands |
| 20 | Hand Gestures & Poses | Hands |
| 21 | Passthrough | Mixed Reality |
| 22 | Plane Detection & Classification | Mixed Reality |
| 23 | 3D Bounding Boxes | Mixed Reality |
| 24 | Spatial Anchors & Persistence | Mixed Reality |
| 25 | Scene Meshing & Physics | Mixed Reality |
| 26 | Depth Occlusion | Mixed Reality |
| 27 | Colocation & Shared Anchors | Mixed Reality |
| 28 | Composition Layers | Platform |
| 29 | Display refresh rate, Foveation & Boundary | Platform |
| 30 | Creative: Escape Room (drawer, keypad, fuse socket, lever, door) | Creative |
| 31 | Creative: Target Range (blasters, moving targets, score, teleport anchors) | Creative |
| 32 | Creative: VR Paint Studio (brushes, poke swatches, UI, two-hand scalable artwork) | Creative |
| 33 | Creative: Music Room (drums, xylophone, mallets, knobs) | Creative |
| 34 | Creative: Climbing Tower (climb + jump + comfort + timer) | Creative |
| 35 | Creative: Mixed Reality Ball Pit (planes, meshing, raycast placement, physics) | Creative |
| 36 | Creative: Hand Magic (gesture-driven spells, telekinesis) | Creative |

Each scene has an info panel that explains what it shows and what to try, with **Hub** and **Reload** buttons.

## XRI vs Meta SDK: what is covered

Every feature listed above uses only Unity packages (XRI + OpenXR + AR Foundation + Unity OpenXR: Meta), so the
**Meta XR SDK is not included**. The following Meta-only features are not part of this showcase. They would need
the Meta XR Core / Movement / Voice / Avatars SDKs:

- Body tracking and Movement SDK retargeting
- Face tracking and expressions
- Voice SDK / Wit.ai
- Meta Avatars, Platform SDK (social, achievements, IAP)

## Requirements

- **Unity 6000.3.12f1** (other Unity 6.x versions should work).
- **Android Build Support** module (with OpenJDK and Android SDK/NDK) for that editor, needed to deploy to Quest.
- A Meta Quest headset with developer mode for the MR scenes (21–27, 35). Scene data for planes, boxes and meshes
  comes from the headset's Space Setup.

## Getting started

1. Open the project in Unity. Packages resolve automatically, including the MCP for Unity package.
2. Run **XR Showcase → 1. Configure Project**. It sets up the player, URP, XR Plug-in Management, OpenXR features
   (Meta Quest + PC), interaction layer names and the XR Interaction Simulator. Re-run it after installing the
   Android module so the Android OpenXR settings are created as well.
3. *(Optional)* Run **XR Showcase → 2. Build All Scenes** to regenerate every scene and the build settings.
4. Open `Assets/XRShowcase/Scenes/00_Hub.unity` and press Play. The XR Interaction Simulator appears automatically
   when no headset is connected.
5. To deploy, switch to Android and use **Build And Run** with a Quest connected.

Controls on Quest: controllers or hands. The left **menu** button returns to the hub.

## Project layout

```
Assets/XRShowcase/
  Scenes/                 Generated scenes (00_Hub ... 36_HandMagic)
  Scripts/Runtime/        Feature scripts by area (Core, Fundamentals, Interaction, UI, Locomotion,
                          Hands, MixedReality, Platform, Creative)
  Scripts/Editor/         Project setup + scene builders (one partial class per area)
  Shaders/OcclusionLit    URP lit shader with environment-depth occlusion
  Generated/              Materials and prefabs created by the builder
Assets/Samples/           XRI, XR Hands, AR Foundation and Composition Layers samples used by the scenes
```

To add a scene, add an entry to `ShowcaseCatalog.Entries`, add a builder method, and register it in
`ShowcaseBuilder.k_Builders`.

## MCP for Unity

The project includes [MCP for Unity](https://github.com/CoplayDev/unity-mcp) (`com.coplaydev.unity-mcp`), so AI
assistants such as Claude Code can inspect and edit the open editor: scenes, GameObjects, scripts, the console and
play mode. Open **Window → MCP for Unity** to start the bridge and configure your client.

## Notes

- Passthrough, scene understanding, anchors, occlusion, colocation, refresh rate and foveation only work on device.
  In the editor those scenes fall back to a virtual room.
- Shared anchors (scene 27) need two headsets on the same network, signed into accounts that can share anchors.
