using UnityEngine;

[System.Serializable]
public class ModelPartData
{
    public string name;
    public float[] vertices;
    public float[] normals;
    public float[] uvs;
    public int[] triangles;
    public string texture;
    public float[] color;
}

[System.Serializable]
public class ModelAssetData
{
    public string name;
    public ModelPartData[] parts;
}

public static class ModelAssetLoader
{
    public static GameObject Load(string resourcePath, Vector3 position, Vector3 scale)
    {
        TextAsset asset = Resources.Load<TextAsset>(resourcePath);

        if (asset == null)
        {
            return null;
        }

        ModelAssetData data = JsonUtility.FromJson<ModelAssetData>(asset.text);

        if (data == null || data.parts == null)
        {
            return null;
        }

        GameObject root = new GameObject(data.name);
        root.transform.position = position;
        root.transform.localScale = scale;

        foreach (ModelPartData part in data.parts)
        {
            if (part == null || part.vertices == null || part.triangles == null)
            {
                continue;
            }

            Mesh mesh = new Mesh();
            Vector3[] vertices = new Vector3[part.vertices.Length / 3];

            for (int i = 0; i < vertices.Length; i++)
            {
                vertices[i] = new Vector3(part.vertices[i * 3], part.vertices[i * 3 + 1], part.vertices[i * 3 + 2]);
            }

            mesh.vertices = vertices;

            if (part.normals != null && part.normals.Length == part.vertices.Length)
            {
                Vector3[] normals = new Vector3[part.normals.Length / 3];

                for (int i = 0; i < normals.Length; i++)
                {
                    normals[i] = new Vector3(part.normals[i * 3], part.normals[i * 3 + 1], part.normals[i * 3 + 2]);
                }

                mesh.normals = normals;
            }

            if (part.uvs != null && part.uvs.Length == vertices.Length * 2)
            {
                Vector2[] uvs = new Vector2[vertices.Length];

                for (int i = 0; i < uvs.Length; i++)
                {
                    uvs[i] = new Vector2(part.uvs[i * 2], part.uvs[i * 2 + 1]);
                }

                mesh.uv = uvs;
            }

            mesh.triangles = part.triangles;
            mesh.RecalculateBounds();

            GameObject partObject = new GameObject(part.name);
            partObject.transform.SetParent(root.transform, false);
            MeshFilter filter = partObject.AddComponent<MeshFilter>();
            filter.mesh = mesh;
            MeshRenderer renderer = partObject.AddComponent<MeshRenderer>();
            Shader shader = Shader.Find("Standard");
            Material material = new Material(shader);
            bool hasTexture = false;

            if (!string.IsNullOrEmpty(part.texture))
            {
                Texture2D texture = Resources.Load<Texture2D>("Textures/" + part.texture);

                if (texture != null)
                {
                    texture.filterMode = FilterMode.Point;
                    texture.wrapMode = TextureWrapMode.Repeat;
                    material.mainTexture = texture;
                    hasTexture = true;
                }
            }

            if (hasTexture)
            {
                material.color = Color.white;
            }
            else if (part.color != null && part.color.Length >= 4)
            {
                material.color = new Color(part.color[0], part.color[1], part.color[2], part.color[3]);
            }

            renderer.material = material;
        }

        return root;
    }
}
