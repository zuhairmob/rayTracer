[![Review Assignment Due Date](https://classroom.github.com/assets/deadline-readme-button-22041afd0340ce965d47ae6ef1cefeee28c7c493a6346c4f15d667ab976d596c.svg)](https://classroom.github.com/a/oMRiv2DB)
# COMP30019 - Project 1 - Ray Tracer

This is your README.md... you should write anything relevant to your
implementation here.

Please ensure your student details are specified below (*exactly* as on UniMelb
records):

**Name:** Zuhair Mobasshar \
**Student Number:** 1418850 \
**Username:** MOBASSHARZ \
**Email:** MOBASSHARZ@student.unimelb.edu.au

## Completed stages

Tick the stages bellow that you have completed so we know what to mark (by
editing README.md). **At most 3** add-ons can be chosen for marking of stage three. If you complete more than this, pick your best one(s) to be marked, otherwise we will pick at random!

<!---
Tip: To tick, place an x between the square brackes [ ], like so: [x]
-->

##### Stage 1

- [x] Stage 1.1 - Familiarise yourself with the template
- [x] Stage 1.2 - Implement vector mathematics
- [x] Stage 1.3 - Fire a ray for each pixel
- [x] Stage 1.4 - Calculate ray-entity intersections
- [x] Stage 1.5 - Output primitives as solid colours

##### Stage 2

- [x] Stage 2.1 - Illumination
- [x] Stage 2.2 - Shadow rays
- [x] Stage 2.3 - Reflection rays
- [x] Stage 2.4 - Refraction rays
- [x] Stage 2.5 - The Whitted Illumination Model

##### Stage 3

- [x] Stage 3.1 - Advanced features
- [x] Stage 3.2 - Advanced add-ons
  - [x] A.1 - Anti-aliasing
  - [x] A.2 - Soft shadows
  - [x] A.3 - Depth of field blur
  - [ ] A.4 - Motion blur
  - [ ] B.1 - Color texture mapping
  - [ ] B.2 - Bump or normal mapping
  - [ ] B.3 - Procedural textures
  - [ ] C.1 - Simple animation
  - [ ] C.2 - Keyframe animation
  - [ ] C.3 - Camera animation

*Please summarise your approach(es) to stage 3 here.*

**Stage 3.1: OBJ Models & Custom Camera**

To support 3D models, the `ObjModel` class in `src/extensions/ObjModel.cs` was implemented. This class parses `.obj` files, specifically reading vertex positions (`v`) and face definitions (`f`). The parser handles polygonal faces by triangulating them into a triangle fan, ensuring compatibility with the existing triangle-based intersection logic. When a scene file specifies an `ObjModel`, the `SceneReader` applies a transformation (translation, rotation, scale) to the model's vertices upon loading. The model's `Intersect` method checks for intersections by iterating through its internal list of transformed `Triangle` objects.

For the custom camera, the `Camera` class and `SceneReader` were updated to parse a position, look-at point, and up vector from the scene file. In `Program.cs`, these parameters are used to construct a view-to-world transformation matrix. This matrix correctly orients the rays fired from the camera, allowing for full control over the viewpoint and direction.

**Stage 3.2: Advanced Add-ons**

*   **A.1 - Anti-aliasing:** Implemented via supersampling in the `Scene.Render` method. For each pixel, a number of sample rays (controlled by the `-x` command-line argument) are generated. Each sample ray is aimed at a randomly jittered position within the pixel's area. The `Trace` method is called for each sample, and the resulting colors are accumulated. The final color for the pixel is the average of all samples, resulting in smoother edges.

*   **A.2 - Soft shadows:** This was achieved by introducing area lights. A new `EmissiveMaterial` was created to define light-emitting surfaces. In the `Scene.Trace` method, any object with this material is treated as an area light. To calculate shadows, a number of shadow rays (currently set to 16) are cast from the intersection point to random points on the surface of each area light. The `GetRandomPointOnSurface()` method was added to the `SceneEntity` interface and implemented for primitives like `Sphere` and `Triangle` to facilitate this. The final illumination is scaled by the `visibility` factor (the proportion of these shadow rays that are not occluded) which creates a soft penumbra effect.

*   **A.3 - Depth of field blur:** This simulates a camera lens with a finite aperture. The effect is controlled by the `--aperture-radius` and `--focal-length` command-line arguments. In the `Scene.Render` method, a primary ray is first cast through the pixel's center to determine the `focalPoint` on the nearest surface. Then, for each anti-aliasing sample, the ray's origin is shifted to a random point on a virtual aperture disk. This new ray is then directed towards the `focalPoint`. Averaging the colors from these rays creates a realistic depth of field effect, where objects outside the focal plane appear blurred.

## Final scene render

Be sure to replace ```/images/final_scene.png``` with your final render so it
shows up here.

![My final render](images/final_scene.png)

This render took **x** minutes and **y** seconds on my PC.

I used the following command to render the image exactly as shown:

```
dotnet run -- -f "tests/final_scene.txt" -o "images/final_scene.png" -w 1024 -h 768 -x 4 --aperture-radius 0.1 --focal-length 9.0
```

## Sample outputs

We have provided you with some sample tests located at ```/tests/*```. So you
have some point of comparison, here are the outputs our ray tracer solution
produces for given command line inputs (for the first two stages, left and right
respectively):

###### Sample 1

```
dotnet run -- -f tests/sample_scene_1.txt -o images/sample_scene_1.png
```

<p float="left">
  <img src="images/sample_scene_1_s1.png" />
  <img src="images/sample_scene_1_s2.png" /> 
</p>

###### Sample 2

```
dotnet run -- -f tests/sample_scene_2.txt -o images/sample_scene_2.png
```

<p float="left">
  <img src="images/sample_scene_2_s1.png" />
  <img src="images/sample_scene_2_s2.png" /> 
</p>

## References

*You must list any references you used - add them here!*

