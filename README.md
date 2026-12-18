# Rabbit Run – Forest Adventure

## Live Demo

[Play Rabbit Run Online](https://berkakkas.github.io/Rabbit-Nature-Adventure-Unity/)

[Download Windows Release v1.0](https://github.com/berkakkas/Rabbit-Nature-Adventure-Unity/releases/tag/v1.0)

## Project Information

| Field | Information |
|---|---|
| Student Name | Nevzat Berk Akkas |
| Student ID | 1005415 |
| University | International Balkan University |
| Course | Computer Graphics |
| Semester | Winter 2026/2027 |
| Lecturer | Asst. Amra Abazi |
| Game Engine | Unity 6 |
| Programming Language | C# |
| 3D Modeling | Blender |
| Project Type | Individual 3D Platformer |
## Project Overview

Rabbit Run is a 3D platformer game developed using Unity and C# for the Computer Graphics course. The player controls a rabbit, explores a forest environment, collects carrots, avoids obstacles, crosses bridges and reaches the finish gate.

## Technologies Used

* Unity 6 (6000.0.63f1)
* C#
* Blender
* ShaderLab and HLSL/CG
* Unity Input System
* Unity Post-processing
* Git and GitHub

## Computer Graphics Techniques

### Transformations

* Translation, rotation and scaling
* Quaternion rotation and interpolation
* Hierarchical transformations
* Perspective and orthographic projection

### Modeling and Texturing

* Custom Blender bridge model
* UV mapping
* Procedural mesh generation
* Procedural textures using Perlin noise
* PBR materials and normal mapping
* Animated UV coordinates

### Lighting and Rendering

* Directional, point and spot lights
* Lambert diffuse lighting
* Blinn-Phong specular lighting
* Custom shaders
* Baked and mixed lighting
* Reflection probes and light probes
* Panoramic HDR skybox
* Linear color space
* SMAA anti-aliasing
* ACES tonemapping
* Bloom and vignette
* Occlusion culling

### Animation and Physics

* Skeletal character animation
* Idle, walk and run Blend Tree
* Keyframe animation
* Non-linear easing
* Cubic Bézier platform movement
* Rigidbody physics and collisions
* Particle effects
* Raycasting

## Gameplay Features

* Forest environment
* Collectible carrots
* Moving platforms and obstacles
* Checkpoint system
* Animated finish gate
* Victory animation
* Restart and pause menu
* Sound effects
* Graphics debug menu

## Controls

|Key|Action|
|-|-|
|W, A, S, D / Arrow Keys|Movement|
|Space|Jump|
|Left Shift|Run|
|C|Switch camera projection|
|F1|Graphics debug menu|
|Left Mouse Button|Object selection|
|R|Restart|
|Escape|Pause menu|

## Installation

1. Clone or download this repository.
2. Install Unity 6 (6000.0.63f1).
3. Open the RabbitRun\_Forest folder using Unity Hub.
4. Open the Platformer scene inside Assets/Generated.
5. Press Play.

## Asset Credits

* HDR skybox: Hausdorf Clear Sky, Poly Haven.
* Custom bridge model processed in Blender.
* Procedural geometry and textures generated using C#.

## Academic Information

**Course:** Computer Graphics

**University:** International Balkan University

**Project Type:** Final Course Project

**Developer:** Nevzat Berk Akkas

**Year:** 2026

## Live Demo

[Play Rabbit Forest Adventure Online](https://berkakkas.github.io/Rabbit-Nature-Adventure-Unity/)

## Performance Analysis

|Test Environment|Observed FPS|
|-|-|
|Unity Editor|140–150 FPS|
|WebGL (Google Chrome)|80–90 FPS|
|Required Target|30 FPS|

The observed frame rates exceed the minimum performance target specified in the course project requirements.

## Computer Graphics Requirement Mapping

|Requirement|Implementation|Explanation|
|-|-|-|
|Transform Hierarchy|Player / Character rig|Parent-child-grandchild hierarchy|
|Scripted Transformations|CoinPickup.cs|Translation, rotation and scaling|
|Quaternion Rotation|PlatformGame.cs|Smooth character rotation|
|Camera Projection|Main Camera|Perspective and orthographic switching|
|Custom 3D Model|ForestBridge.obj / ForestBridge.blend|Polygonal bridge model prepared in Blender|
|Procedural Mesh|BuildCourse editor script|Vertices, triangles, normals and UV coordinates|
|Bézier Curve|BezierPlatform script|Curved platform movement|
|PBR Materials|Stone material|Albedo, metallic and normal maps|
|Animated UV|PlatformGame.cs|Moving water texture|
|Procedural Texture|BuildCourse editor script|Perlin noise texture generation|
|Skybox|Sky material|Panoramic HDR environment|
|Custom Shaders|CoinGlow / CustomLighting|Glow and custom lighting effects|
|Lighting Model|CustomLighting|Lambert diffuse and Blinn-Phong specular|
|Light Types|Sun / Point lamp / Finish spotlight|Directional, point and spot lighting|
|Baked Lighting|Scene Lighting Settings|Precomputed global illumination|
|Reflection Probe|Scene Reflection Probe|Environmental reflections|
|Post-processing|Global post-processing / Main Camera|Bloom, ACES, vignette and SMAA|
|Raycasting|PlatformGame.cs|Mouse-based object selection|
|Culling|Main Camera / Occlusion data|Rendering optimization|
|Keyframe Animation|DoorOpening|Animated gate with non-linear easing|
|Skeletal Animation|Character rig|Skinned rabbit mesh and Animator|
|Blend Tree|Rabbit Animator|Idle, walk and run animations|
|Physics|Player Rigidbody / Colliders|Gravity, movement and collisions|
|Input System|PlatformGame.cs|Keyboard and mouse interaction|

## Technical Explanation

**Model–View–Projection:** The model matrix transforms local coordinates into world coordinates. The view matrix transforms world coordinates into camera space. The projection matrix transforms camera-space coordinates into clip space.

**Quaternions:** Quaternion-based rotation avoids the gimbal lock associated with Euler-angle rotation representations and provides smooth rotational interpolation.

**Texture Filtering:** Trilinear filtering, mipmaps and anisotropic filtering are used to improve texture quality at different distances and viewing angles.

## Credits and AI Disclosure

* HDR environment: Hausdorf Clear Sky, Poly Haven — CC0.
* https://polyhaven.com/a/hausdorf\_clear\_sky
* ChatGPT was used to assist with C# scripts, shader development, procedural geometry, debugging.
* Unity and Blender were used for project integration, configuration and testing.
## Project Media

![Gameplay](docs/media/01-gameplay.png)

![Platforms](docs/media/02-platforms.png)

![Finish Gate](docs/media/03-finish-gate.png)

## Animated Preview

![Screenshot Montage](docs/media/04-screenshot-montage.gif)

## Project Overview Video

[Watch the video](docs/media/05-project-overview.mp4)****



## Project documentation

- [Installation and build](docs/INSTALLATION.md)
- [Graphics concepts guide](docs/GRAPHICS_GUIDE.md)
- [Performance observations](docs/PERFORMANCE.md)
- [Gameplay acceptance checklist](docs/PLAYTEST_CHECKLIST.md)
- [Final submission checklist](docs/SUBMISSION_CHECKLIST.md)

The animated screenshot montage and project overview video illustrate the project using still images; they are not live gameplay recordings.
