# Rabbit Run – Forest Adventure

## Project Overview

Rabbit Run is a 3D platformer game developed using Unity and C# for the Computer Graphics course. The player controls a rabbit, explores a forest environment, collects carrots, avoids obstacles, crosses bridges and reaches the finish gate.

## Technologies Used

- Unity 6 (6000.0.63f1)
- C#
- Blender
- ShaderLab and HLSL/CG
- Unity Input System
- Unity Post-processing
- Git and GitHub

## Computer Graphics Techniques

### Transformations
- Translation, rotation and scaling
- Quaternion rotation and interpolation
- Hierarchical transformations
- Perspective and orthographic projection

### Modeling and Texturing
- Custom Blender bridge model
- UV mapping
- Procedural mesh generation
- Procedural textures using Perlin noise
- PBR materials and normal mapping
- Animated UV coordinates

### Lighting and Rendering
- Directional, point and spot lights
- Lambert diffuse lighting
- Blinn-Phong specular lighting
- Custom shaders
- Baked and mixed lighting
- Reflection probes and light probes
- Panoramic HDR skybox
- Linear color space
- SMAA anti-aliasing
- ACES tonemapping
- Bloom and vignette
- Occlusion culling

### Animation and Physics
- Skeletal character animation
- Idle, walk and run Blend Tree
- Keyframe animation
- Non-linear easing
- Cubic Bézier platform movement
- Rigidbody physics and collisions
- Particle effects
- Raycasting

## Gameplay Features

- Forest environment
- Collectible carrots
- Moving platforms and obstacles
- Checkpoint system
- Animated finish gate
- Victory animation
- Restart and pause menu
- Sound effects
- Graphics debug menu

## Controls

| Key | Action |
|---|---|
| W, A, S, D / Arrow Keys | Movement |
| Space | Jump |
| Left Shift | Run |
| C | Switch camera projection |
| F1 | Graphics debug menu |
| Left Mouse Button | Object selection |
| R | Restart |
| Escape | Pause menu |

## Installation

1. Clone or download this repository.
2. Install Unity 6 (6000.0.63f1).
3. Open the RabbitRun_Forest folder using Unity Hub.
4. Open the Platformer scene inside Assets/Generated.
5. Press Play.

## Asset Credits

- HDR skybox: Hausdorf Clear Sky, Poly Haven.
- Custom bridge model processed in Blender.
- Procedural geometry and textures generated using C#.

## Academic Information

**Course:** Computer Graphics

**University:** International Balkan University

**Project Type:** Final Course Project

**Developer:** Nevzat Berk Akkas

**Year:** 2026
## Live Demo

[Play Rabbit Forest Adventure Online](https://berkakkas.github.io/Rabbit-Nature-Adventure-Unity/)

## Performance Analysis

| Test Environment | Observed FPS |
|---|---|
| Unity Editor | 140–150 FPS |
| WebGL (Google Chrome) | 80–90 FPS |
| Required Target | 30 FPS |

The observed frame rates exceed the minimum performance target specified in the course project requirements.
