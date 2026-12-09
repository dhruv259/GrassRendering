using UnityEngine;

public static class GrassBladeMesh
{
    /// <summary>
    /// Generates a 7-vertex tapered grass blade mesh with UV.y mapped from 0 (root) to 1 (tip).
    /// </summary>
    public static Mesh CreateBladeMesh(float width = 0.08f, float height = 1.0f)
    {
        Mesh mesh = new Mesh();
        mesh.name = "ProceduralGrassBlade";

        // 3 stacked rows of 2 vertices + 1 tip vertex = 7 vertices
        Vector3[] vertices = new Vector3[7];
        Vector2[] uvs = new Vector2[7];
        Vector3[] normals = new Vector3[7];

        float halfWidth = width * 0.5f;

        // Row 0 (Base / Root - t = 0.0)
        vertices[0] = new Vector3(-halfWidth, 0f, 0f);
        vertices[1] = new Vector3( halfWidth, 0f, 0f);
        uvs[0] = new Vector2(0f, 0f);
        uvs[1] = new Vector2(1f, 0f);

        // Row 1 (Lower-Mid - t = 0.33, slightly tapered)
        float w1 = halfWidth * 0.85f;
        float h1 = height * 0.33f;
        vertices[2] = new Vector3(-w1, h1, 0f);
        vertices[3] = new Vector3( w1, h1, 0f);
        uvs[2] = new Vector2(0f, 0.33f);
        uvs[3] = new Vector2(1f, 0.33f);

        // Row 2 (Upper-Mid - t = 0.66, narrower taper)
        float w2 = halfWidth * 0.55f;
        float h2 = height * 0.66f;
        vertices[4] = new Vector3(-w2, h2, 0f);
        vertices[5] = new Vector3( w2, h2, 0f);
        uvs[4] = new Vector2(0f, 0.66f);
        uvs[5] = new Vector2(1f, 0.66f);

        // Row 3 (Tip - t = 1.0, single vertex)
        vertices[6] = new Vector3(0f, height, 0f);
        uvs[6] = new Vector2(0.5f, 1.0f);

        // Placeholder normals (will be analytically recalculated in the vertex shader)
        for (int i = 0; i < 7; i++)
        {
            normals[i] = Vector3.up;
        }

        // 5 triangles (15 indices) wound clockwise for Unity's front-face convention
        int[] triangles = new int[]
        {
            // Bottom quad
            0, 2, 1,
            1, 2, 3,
            // Middle quad
            2, 4, 3,
            3, 4, 5,
            // Top tip triangle
            4, 6, 5
        };

        mesh.vertices = vertices;
        mesh.uv = uvs;
        mesh.normals = normals;
        mesh.triangles = triangles;

        // Expand bounds slightly so Unity doesn't frustum-cull blades prematurely when wind bends them
        mesh.bounds = new Bounds(new Vector3(0f, height * 0.5f, 0f), new Vector3(height * 2f, height * 2f, height * 2f));

        return mesh;
    }
}