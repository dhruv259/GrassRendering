using UnityEngine;

public static class GrassBladeMesh
{
    public static Mesh CreateBladeMesh(float width = 0.08f, float height = 1.0f)
    {
        Mesh mesh = new Mesh();
        mesh.name = "ProceduralGrassBlade";

        Vector3[] vertices = new Vector3[7];
        Vector2[] uvs = new Vector2[7];
        Vector3[] normals = new Vector3[7];

        float halfWidth = width * 0.5f;

        vertices[0] = new Vector3(-halfWidth, 0f, 0f);
        vertices[1] = new Vector3( halfWidth, 0f, 0f);
        uvs[0] = new Vector2(0f, 0f);
        uvs[1] = new Vector2(1f, 0f);

        float w1 = halfWidth * 0.85f;
        float h1 = height * 0.33f;
        vertices[2] = new Vector3(-w1, h1, 0f);
        vertices[3] = new Vector3( w1, h1, 0f);
        uvs[2] = new Vector2(0f, 0.33f);
        uvs[3] = new Vector2(1f, 0.33f);

        float w2 = halfWidth * 0.55f;
        float h2 = height * 0.66f;
        vertices[4] = new Vector3(-w2, h2, 0f);
        vertices[5] = new Vector3( w2, h2, 0f);
        uvs[4] = new Vector2(0f, 0.66f);
        uvs[5] = new Vector2(1f, 0.66f);

        vertices[6] = new Vector3(0f, height, 0f);
        uvs[6] = new Vector2(0.5f, 1.0f);

        for (int i = 0; i < 7; i++)
        {
            normals[i] = Vector3.up;
        }

        int[] triangles = new int[]
        {
            0, 2, 1,
            1, 2, 3,
            2, 4, 3,
            3, 4, 5,
            4, 6, 5
        };

        mesh.vertices = vertices;
        mesh.uv = uvs;
        mesh.normals = normals;
        mesh.triangles = triangles;
        mesh.bounds = new Bounds(new Vector3(0f, height * 0.5f, 0f), new Vector3(height * 2f, height * 2f, height * 2f));
        return mesh;
    }
}