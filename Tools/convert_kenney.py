import base64
import io
import json
import struct
import subprocess
from pathlib import Path

import numpy as np
import trimesh

ROOT = Path(__file__).resolve().parents[1] / 'Assets' / 'Resources'
REPOSITORY = 'shorepine/kenney'
TEXTURE_PREFIX = {
    'blocky-characters': 'blocky_',
    'retro-fantasy': 'retro_',
    'fantasy-town': 'fantasy_',
}
MODELS = [
    ('blocky-characters', 'character-a', 'hero_warrior'),
    ('blocky-characters', 'character-b', 'hero_mage'),
    ('blocky-characters', 'character-c', 'hero_rogue'),
    ('blocky-characters', 'character-d', 'enemy_guardian'),
    ('blocky-characters', 'character-e', 'enemy_boss'),
    ('blocky-characters', 'character-f', 'ranger'),
    ('nature', 'tree_default', 'tree'),
    ('nature', 'rock_largeA', 'rock'),
    ('nature', 'rock_smallA', 'rock_small'),
    ('nature', 'cliff_large_rock', 'cliff'),
    ('nature', 'plant_bush', 'bush'),
    ('retro-fantasy', 'column', 'column'),
    ('retro-fantasy', 'detail-crate', 'treasure_chest'),
    ('retro-fantasy', 'barrels', 'barrel'),
    ('fantasy-town', 'pillar-stone', 'pillar'),
    ('fantasy-town', 'lantern', 'lantern'),
]


def fetch(path):
    result = subprocess.run(
        ['gh', 'api', f'repos/{REPOSITORY}/contents/{path}', '--jq', '.content'],
        check=True,
        capture_output=True,
        text=True,
    )
    return base64.b64decode(result.stdout)


def glb_document(data):
    length = struct.unpack_from('<I', data, 12)[0]
    return json.loads(data[20:20 + length])


def flatten(values):
    return [round(float(value), 5) for value in np.asarray(values).reshape(-1)]


def material_color(material):
    color = getattr(material, 'main_color', None)
    if color is not None:
        return [round(float(value) / 255.0, 5) for value in color]
    factor = material._data.get('baseColorFactor')
    if factor is not None:
        if max(factor) <= 1.0:
            return [round(float(value), 5) for value in factor]
        return [round(float(value) / 255.0, 5) for value in factor]
    return [0.8, 0.8, 0.8, 1.0]


def convert(kit, model, output_name, texture_sources):
    data = fetch(f'3d/{kit}/{model}.glb')
    document = glb_document(data)
    images = document.get('images', [])
    textures = document.get('textures', [])
    material_textures = {}

    for material in document.get('materials', []):
        name = material.get('name')
        base_color = material.get('pbrMetallicRoughness', {}).get('baseColorTexture')
        if not base_color or 'index' not in base_color:
            continue
        texture_index = base_color['index']
        if texture_index >= len(textures):
            continue
        source = textures[texture_index].get('source')
        if source is None or source >= len(images):
            continue
        uri = images[source].get('uri', '')
        stem = Path(uri).stem
        if stem:
            material_textures[name] = stem
            texture_sources[(kit, stem)] = TEXTURE_PREFIX.get(kit, '') + stem

    scene = trimesh.load(io.BytesIO(data), file_type='glb', force='scene')
    parts = []
    minimum_y = float('inf')

    for index, geometry in enumerate(scene.dump()):
        vertices = np.array(geometry.vertices, dtype=float, copy=True)
        vertices[:, 2] *= -1
        minimum_y = min(minimum_y, float(vertices[:, 1].min()))
        normals = np.array(geometry.vertex_normals, dtype=float, copy=True)
        normals[:, 2] *= -1
        uvs = getattr(geometry.visual, 'uv', None)
        if uvs is None:
            uvs = np.zeros((len(vertices), 2))
        else:
            uvs = np.array(uvs, dtype=float, copy=True)
            uvs[:, 1] = 1.0 - uvs[:, 1]
        faces = np.array(geometry.faces, dtype=int, copy=True)
        faces = faces[:, [0, 2, 1]]
        material = geometry.visual.material
        material_name = material._data.get('name', '') if hasattr(material, '_data') else ''
        texture = material_textures.get(material_name, '')
        if texture:
            texture = TEXTURE_PREFIX.get(kit, '') + texture
        parts.append({
            'name': f'{output_name}_part_{index}',
            'vertices': flatten(vertices),
            'normals': flatten(normals),
            'uvs': flatten(uvs),
            'triangles': faces.reshape(-1).tolist(),
            'texture': texture,
            'color': material_color(material),
        })

    for part in parts:
        vertices = part['vertices']
        for index in range(1, len(vertices), 3):
            vertices[index] = round(vertices[index] - minimum_y, 5)

    asset = {'name': output_name, 'parts': parts}
    (ROOT / 'Models' / f'{output_name}.txt').write_text(json.dumps(asset, separators=(',', ':')))
    print(output_name, len(parts))


def main():
    texture_sources = {}
    for kit, model, output_name in MODELS:
        convert(kit, model, output_name, texture_sources)
    for (kit, stem), output_name in sorted(texture_sources.items()):
        data = fetch(f'3d/{kit}/Textures/{stem}.png')
        (ROOT / 'Textures' / f'{output_name}.png').write_bytes(data)
        print('texture', output_name)


if __name__ == '__main__':
    main()
