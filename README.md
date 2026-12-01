[GitHub Repository](https://github.com/Millaceedee) · [Free itch.io Download](https://queendomia.itch.io/mesh-deformer) · [Patreon & Tutorials](https://www.patreon.com/Millaceedee/)

# Unity Mesh Deformer

**A free CPU-based runtime mesh deformation system for Unity.**

![Cryptostream preview](images/preview.png)

Unity Mesh Deformer is an experimental art-tech project demonstrating how actual 3D mesh geometry can be modified dynamically at runtime using C# and Unity's built-in geometry and collider functionality.

The project explores an alternative approach to traditional mesh deformation. Instead of relying on external model editing, Blender weight painting, or pre-authored deformation rigs, mesh geometry is modified directly during gameplay.

It includes real-time CPU-based vertex deformation, collider-driven interaction, and a specialized geometric penetration deformation example.

## Features

- **Runtime CPU Deformation:** Modify actual mesh vertices directly using C#.
- **Collider-Driven Interaction:** Calculate deformation based on spatial proximity to Unity colliders.
- **Runtime Penetration Response:** Calculate vertex displacement in relation to an interacting collider.
- **No External Model Editing:** No Blender deformation setup, weight painting, or pre-deformed models required.
- **Smooth Deformation:** Adjustable influence radius, displacement strength, and response speed.
- **Dynamic Mesh Updates:** Recalculate mesh normals and bounds after deformation.
- **Lightweight Implementation:** Uses Unity's built-in Mesh and Collider APIs.
- **Customizable Parameters:** Expose deformation settings directly in the Unity Inspector.

## How It Works

The system modifies the original mesh vertex positions during runtime.

Instead of using a traditional bone-based or shader-based deformation approach, it calculates geometric changes directly on the CPU.

### 1. Mesh Deformer

The general-purpose `MeshDeformer.cs` script uses a target collider to calculate deformation.

For each mesh vertex:

1. Transform the original vertex position into world space.
2. Find the closest point on the target collider.
3. Calculate the distance and direction between the vertex and collider.
4. Calculate deformation influence using a smooth falloff.
5. Apply displacement away from the collider.
6. Smoothly interpolate the vertex toward its target position.

The result is a dynamically deforming mesh that reacts to nearby collider interaction.

### 2. Penetrator Deformer

The `PenetratorDeformer.cs` script demonstrates a more specialized geometric deformation approach.

It uses a mathematical torus distance calculation to determine proximity between mesh vertices and a torus-shaped target.

When the mesh enters the defined influence area, its geometry gradually straightens along its local Y axis.

This example demonstrates how custom geometric calculations can create specialized deformation behavior without external model editing.

**Note:** This implementation uses manually configured torus geometry parameters and is designed for the corresponding torus-shaped interaction setup.

## Benefits

- No external modeling software required for deformation setup.
- No vertex weight painting or bone-based deformation rig required.
- Works directly with existing Unity meshes.
- Deformation is calculated dynamically during gameplay.
- Adjustable deformation behavior through Inspector parameters.
- Useful for experimentation, prototyping, and interactive 3D applications.
- Provides an accessible starting point for developers exploring procedural geometry.
- Offers an alternative to shader-based deformation for projects requiring direct mesh geometry modification.

## Limitations

This project is an experimental CPU-based implementation, not a fully optimized production deformation framework.

- **CPU Performance:** Every vertex is evaluated during Update. Performance depends on mesh vertex count and the number of deforming objects.
- **Mesh Resolution:** Low-poly meshes may produce limited or visibly angular deformation. Sufficient vertex density is important.
- **Collider Limitations:** The general-purpose implementation uses Unity's `Collider.ClosestPoint()` and does not provide a complete physical collision or penetration solver.
- **Single Target:** Each component currently references one target collider.
- **No GPU Acceleration:** Vertex calculations are performed on the CPU.
- **No Automatic Mesh Topology:** The system modifies existing vertices and does not generate additional geometry.
- **Specialized Geometry:** The Penetrator Deformer uses a torus-based mathematical distance calculation rather than a universal collider surface calculation.
- **No Automatic Collider Updates:** The scripts modify the visual mesh but do not automatically update a corresponding MeshCollider.
- **Original Geometry Reference:** Deformation is calculated from the original mesh vertices rather than accumulating new deformation on top of previous frames.

## Requirements

- Unity 3D
- A GameObject with a MeshFilter component
- A compatible target Collider
- A mesh with sufficient vertex density for the desired deformation

## Installation

### Recommended: Full Scene (`Mesh Deformer.zip`)

1. Download and extract **`Mesh Deformer.zip`**.
2. Open the included scene in Unity — all settings and references are already configured so you can start testing immediately without manual tweaking.

### Alternative: Scripts, Assets, or `.unitypackage`

- **Unity Package:** Import **`Mesh Deformer.unitypackage`** into your Unity project.
- **Manual Setup:** Download or clone the repository, import `MeshDeformer.cs` and `PenetratorDeformer.cs` along with the `Meshes` and `Materials` folders, attach `MeshDeformer` or `PenetratorDeformer` to a GameObject with a `MeshFilter`, assign the target collider in the Inspector, and adjust the parameters.

### Complete Project Setup

For the easiest way to explore the system, use the complete Unity project with its included Gameplay Scene.

The scene provides a ready-made example environment with the necessary project settings and component setup.

This is the recommended starting point if you want to experiment with the deformation system without configuring everything manually.

Alternatively, you can import the scripts into an existing Unity project and configure your own scene.

## Inspector Parameters

### Mesh Deformer

| Parameter | Description |
|---|---|
| Penetrator | Target collider used for deformation |
| Influence Radius | Distance at which deformation begins |
| Max Displacement | Maximum vertex displacement |
| Response Speed | Speed of the deformation response |

### Penetrator Deformer

| Parameter | Description |
|---|---|
| Target | Torus-shaped target collider |
| Major Radius | Radius from the torus center to the tube center |
| Tube Radius | Radius of the torus tube |
| Straightening Strength | Maximum straightening amount |
| Influence Radius | Distance at which deformation begins |
| Response Speed | Speed of the deformation response |

## Intended Use

This project is intended for:

- Unity developers exploring runtime mesh manipulation.
- Experimental art-tech and interactive 3D applications.
- Procedural geometry research and prototyping.
- Learning CPU-based mesh deformation using C#.
- Exploring collider-driven deformation techniques.
- Developers interested in alternative approaches to traditional mesh deformation.

## License

MIT License.

Copyright (c) Millaceedee

## Support My Work & Tutorials

I'm an independent game developer and creator working on experimental game mechanics, technical solutions, and interactive 3D projects.

Alongside developing games, I share my ideas, discoveries, experiments, and technical solutions as tutorials and downloadable projects.

I believe interesting solutions and discoveries are worth sharing. Some projects and tutorials are released for free, while more advanced experiments and specialized solutions are also available as paid resources.

If you find my work useful and want to support further development, tutorials, and experiments, you can find me on Patreon.

💗 **Support my work and explore more tutorials:**

[patreon.com/Millaceedee](https://www.patreon.com/Millaceedee/)

Every bit of support helps me continue exploring new ideas and sharing what I learn with other creators.

## Author

**Millaceedee**

- GitHub: [@Millaceedee](https://github.com/Millaceedee)
- Patreon: [Millaceedee](https://www.patreon.com/Millaceedee/)

---

*An experimental exploration of real-time geometry deformation in Unity, using code instead of external model editing.*