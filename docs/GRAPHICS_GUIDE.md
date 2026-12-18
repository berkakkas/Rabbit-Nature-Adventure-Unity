# Graphics concepts and implementation review

Use the requirement mapping in the main README to locate the actual project objects and scripts. This guide explains what to inspect in Unity rather than claiming that every requirement has been verified.

- Transformations: inspect local and world transforms in the hierarchy. Model, view and projection matrices map object vertices to screen space.
- Quaternion rotation: inspect the rotation code and compare smooth interpolation with Euler-angle rotation.
- Modeling: inspect the custom bridge asset, generated mesh vertices, triangle indices, normals and UVs, and the Bezier moving-platform path.
- Textures: inspect material albedo, normal and metallic/smoothness inputs; compare tiling and offset. Water can illustrate animated UV coordinates.
- Shading: inspect the custom shader source and identify diffuse and specular terms, the light direction, the view direction and surface normals.
- Rendering: inspect light types, shadows, probes, color space and post-processing in the scene and project settings.
- Animation and physics: inspect the finish gate keyframes and curves, character animation state machine, collision components and particle systems.

For the presentation, demonstrate the actual implementation in the editor and explain any features that are incomplete.
