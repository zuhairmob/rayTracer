# Ray Tracer (C#)

A personal ray tracer built in C# for physically inspired rendering. It parses scene description files, traces rays with reflections and refractions, supports soft shadows and depth of field, and can render single images or animated sequences.

## Features

- Vector math and geometric intersections (spheres, planes, triangles)
- Whitted-style illumination with shadows, reflections, and refractions
- Anti-aliasing via supersampling
- Soft shadows using area lights
- Depth of field with configurable aperture and focal length
- OBJ model loading
- Optional animation rendering via frame output and GIF assembly

## Requirements

- .NET 9 SDK

## Build

```
dotnet build
```

## Run

Render a single scene:

```
dotnet run -- -f tests/sample_scene_1.txt -o images/sample_scene_1.png
```

Render with anti-aliasing and depth of field:

```
dotnet run -- -f tests/final_scene.txt -o images/final_scene.png -w 640 -h 640 -x 4 --aperture-radius 0.1 --focal-length 9.0
```

Render an animation (writes frames and a GIF):

```
dotnet run -- -f tests/sample_scene_anim_simple.txt -o images/anim.png -m 60 -s 30
```

## Command-Line Options

- `-f`, `--file` (required): Input scene file
- `-o`, `--output`: Output image path (PNG/GIF)
- `-w`, `--width`: Output width in pixels
- `-h`, `--height`: Output height in pixels
- `-x`, `--aa-mult`: Anti-aliasing sampling multiplier
- `-l`, `--ambient`: Enable ambient lighting
- `-r`, `--aperture-radius`: Aperture radius for depth of field
- `-t`, `--focal-length`: Focal length for depth of field
- `-m`, `--frames`: Number of frames to render
- `-s`, `--frames-per-second`: Frames per second for animation GIF
- `-q`, `--quality`: Render quality preset

## Project Structure

- `src/` — core renderer, math types, scene parsing, and primitives
- `src/extensions/` — OBJ loading, textures, and animation helpers
- `tests/` — sample scene files
- `images/` — rendered outputs (used in docs)

## Notes

- When rendering animations, frames are saved as sequential PNGs and a GIF is assembled automatically.
- For best results with soft shadows and depth of field, increase the anti-aliasing multiplier.
