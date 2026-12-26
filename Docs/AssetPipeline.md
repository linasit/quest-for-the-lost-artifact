# Real Asset Pipeline

## Source

The project uses Kenney's CC0 game assets through the `shorepine/kenney` mirror.

- Source repository: https://github.com/shorepine/kenney
- Original assets: https://kenney.nl
- License: CC0 1.0 Universal
- License details: https://creativecommons.org/publicdomain/zero/1.0/

## Selected Assets

- Blocky Characters: heroes, guardians, boss, and ranger.
- Nature: trees, rocks, cliffs, and bushes.
- Retro Fantasy: columns and treasure containers.
- Fantasy Town: stone pillars and lanterns.

## Conversion Pipeline

`Tools/convert_kenney.py` downloads selected GLB models and their referenced textures, then converts them into runtime mesh data.

For each model, the converter:

1. Reads the GLB scene and material references.
2. Applies scene-graph transforms.
3. Converts coordinates to Unity orientation.
4. Aligns the model to ground level.
5. Exports vertices, normals, UVs, triangles, texture references, and fallback colors.
6. Writes one JSON text asset per model into `Assets/Resources/Models`.
7. Writes referenced PNG textures into `Assets/Resources/Textures`.

## Runtime Loading

`ModelAssetLoader` loads each JSON text asset from `Resources`, builds Unity meshes and renderers, and loads referenced textures from `Resources/Textures`.

This avoids requiring a Unity glTF import plugin and keeps gameplay code independent of the source model format.

## Reproduce the Assets

Requirements:

- Python 3
- GitHub CLI authenticated with access to the public source repository
- Python packages from `Tools/requirements.txt`

Run:

```bash
python3 -m pip install -r Tools/requirements.txt
python3 Tools/convert_kenney.py
```

Unity will generate individual `.meta` files and import settings for models and textures on first open.

## Validation

- Every model contains valid mesh parts.
- Vertex, normal, UV, and triangle array lengths are consistent.
- Every referenced texture exists.
- C# scripts pass syntax parsing.
- Scene and project-settings references are valid.
- Unity play-testing confirms visual and gameplay behavior.

## Replacing Assets

To use a different asset pack, replace the selected source models and textures, update `Tools/convert_kenney.py`, and rerun the converter. Gameplay code should continue to load models by resource path.
