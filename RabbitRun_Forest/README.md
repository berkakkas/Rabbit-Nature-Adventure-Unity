# Rabbit Forest Adventure
Computer Graphics · Winter 2026/27 · International Balkan University

**Status: source package for local validation, not a tested final release.**

- Student name / ID: [fill in]
- Live WebGL: [publish and insert URL]
- Demo video: [record and insert URL]
- Release v1.0: [build and insert URL]

## Description
Control a small rigged rabbit through a stylized forest river course. Collect carrots, cross moving platforms and avoid rotating obstacles. Checkpoints allow recovery after a fall. Reach the exit to finish; collecting all carrots is optional. The F1 panel exposes graphics settings for demonstration. The project uses original procedural geometry and generated textures rather than a large external asset pack. The planned session is 3–5 minutes; measure during testing.

## Controls
WASD/arrows move; Shift runs; Space jumps; C changes camera projection; left click raycasts; F1 opens graphics panel; Escape pauses; R restarts.

## Run
Unity 6 (source version 6000.0.63f1), Built-in Render Pipeline. Open folder in Unity Hub. Resolve packages; use both or new Input System if prompted and restart editor. Choose Course Project > Generate Nature Adventure. Save generated scene and assets; press Play. Do not regenerate after manual scene edits without a backup.

## Screenshots / GIF
Insert three actual gameplay screenshots and one actual gameplay GIF after testing. Do not substitute concept art.

## Topic mapping
The table identifies source implementations or pending tasks; it does not certify runtime success.

| Topic | Requirement | Location | Evidence / action |
|---|---|---|---|
| 3.1 | Hierarchy; local/world space | Player / Character rig / Head / Long ear; bridge marker | Generated hierarchy; demonstrate parent rotation |
| 3.1 | Move, rotate, scale; deltaTime | CoinPickup.cs | Position bob, quaternion spin, pulse scale |
| 3.1 | Quaternion; projection; MVP | PlatformGame.cs; Main Camera | Slerp/LookRotation; C key; explanation below |
| 3.2 | Own Blender model; UV | ForestBridge.obj; Blender/CreateBridge.py | OBJ included; create and edit actual .blend locally; verify UV and texture |
| 3.2 | Procedural mesh; Bézier | BuildCourseScene.GroundMesh/AddRiverBanks; BezierPlatform.cs | Vertices, indices, normals, UV; De Casteljau |
| 3.3 | PBR maps; normal map | Stone material | Albedo, normal and metallic/smoothness |
| 3.3 | Tiling; animated UV; procedural texture | Water; NatureTexture; Texture | UV offset and noise/checker textures |
| 3.3 | Skybox; filtering | Sky material; generated textures | Procedural sky included; replace with panoramic or six-sided skybox for exact requirement |
| 3.4 | Two custom shaders; lighting model | CustomLighting.shader; CoinGlow.shader | Lambert + Blinn-Phong; Fresnel-like rim emission |
| 3.5 | Three light types; shadows | Sun; Point lamp; Finish spotlight | Soft shadows, bias settings |
| 3.5 | Baked/mixed lighting or probes; reflection | Light probes; Reflection probe | Bake lighting locally; verify result |
| 3.5 | Linear; AA; tonemapping; effects | SetupPost; Global post-processing | SMAA, ACES, bloom and vignette |
| 3.5 | Raycast; culling; Web FPS | PlatformGame; Main Camera | Click to inspect; bake occlusion and measure browser FPS |
| 3.6 | Keyframes and easing | Door.controller; DoorOpening.anim | Zero endpoint tangents; inspect Animation window |
| 3.6 | Rigged character; Animator blend | MakeRig; Rabbit.controller | Six weighted bones, idle/walk/run blend; generated rabbit |
| 3.6 | Physics; collisions; particles | Player; BezierPlatform; CoinPickup; SpinHazard | Rigidbody, triggers, collision callbacks, pickup sparks |
| 3.7 | Input; menu; restart; audio | PlatformGame.cs; generated WAVs | Input System; IMGUI; synthesized jump/pickup sounds |
| Bonus | FPS and graphics toggles | PlatformGame.OnGUI | F1 toggles shadows, post, fog and projection; verify in play mode |

## Theory
MVP: a vertex moves from model-local coordinates to world coordinates via M, then to camera coordinates via V, then clip space via P. The shader uses UnityObjectToClipPos. Perspective divides by w, while orthographic projection preserves scale with distance. Quaternions represent rotation without the Euler-angle singularity (gimbal lock); Slerp interpolates orientations smoothly. Lambert uses max(0,N·L); Blinn-Phong uses max(0,N·H)^s with H normalized from L+V. De Casteljau repeatedly interpolates control points. Texture mipmaps reduce distant aliasing; trilinear filtering blends levels, anisotropic filtering improves oblique surfaces.

## Contribution and credits
Fill in each actual member's contributions and commits. Code, textures, meshes and synthesized sounds in this package were generated with ChatGPT assistance; review and adapt them yourself. Unity Input System and Post Processing packages are Unity packages; see https://docs.unity3d.com/Packages/ for package documentation and licenses. No external art is bundled. Add credits and licenses for any assets or tutorials added locally.

## AI disclosure
ChatGPT helped generate and revise the C# scene builder, runtime scripts, shaders, bridge OBJ geometry, Blender script, documentation and presentation. The student must personally review and explain the implementation and complete local editing/testing.
