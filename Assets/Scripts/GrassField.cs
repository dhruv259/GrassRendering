using System.Collections.Generic;
using UnityEngine;

public class GrassField : MonoBehaviour
{
    [Header("Rendering")]
    [Tooltip("Assign a material using a shader with #pragma multi_compile_instancing enabled.")]
    public Material grassMaterial;

    [Header("Field Dimensions")]
    public int bladeCount = 100000;
    public Vector2 fieldSize = new Vector2(50f, 50f);

    [Header("Blade Shape & Variation")]
    public float baseWidth = 0.08f;
    public float baseHeight = 1.0f;
    public Vector2 heightScaleRange = new Vector2(0.75f, 1.45f);
    public Vector2 widthScaleRange = new Vector2(0.8f, 1.25f);
    private const int MAX_BATCH_SIZE = 1023;

    private Mesh _bladeMesh;
    private List<Matrix4x4[]> _batches = new List<Matrix4x4[]>();

    private void Start()
    {
        if (grassMaterial == null)
        {
            Debug.LogError("GrassField: Please assign a Grass Material in the Inspector.");
            enabled = false;
            return;
        }

        grassMaterial.enableInstancing = true;
        _bladeMesh = GrassBladeMesh.CreateBladeMesh(baseWidth, baseHeight);
        GenerateGrassBatches();
    }

    private void GenerateGrassBatches()
    {
        _batches.Clear();

        Random.InitState(42);

        int remaining = bladeCount;
        float halfX = fieldSize.x * 0.5f;
        float halfZ = fieldSize.y * 0.5f;

        while (remaining > 0)
        {
            int countInBatch = Mathf.Min(remaining, MAX_BATCH_SIZE);
            Matrix4x4[] batch = new Matrix4x4[countInBatch];

            for (int i = 0; i < countInBatch; i++)
            {
                Vector3 localPos = new Vector3(
                    Random.Range(-halfX, halfX),
                    0f,
                    Random.Range(-halfZ, halfZ)
                );
                Vector3 worldPos = transform.position + localPos;
                Quaternion rot = Quaternion.Euler(
                    Random.Range(-8f, 8f),
                    Random.Range(0f, 360f),
                    Random.Range(-8f, 8f)
                );

                float widthScale = Random.Range(widthScaleRange.x, widthScaleRange.y);
                float heightScale = Random.Range(heightScaleRange.x, heightScaleRange.y);
                Vector3 scale = new Vector3(widthScale, heightScale, widthScale);

                batch[i] = Matrix4x4.TRS(worldPos, rot, scale);
            }

            _batches.Add(batch);
            remaining -= countInBatch;
        }
    }

    private void Update()
    {
        if (_bladeMesh == null || grassMaterial == null) return;

        for (int i = 0; i < _batches.Count; i++)
        {
            Graphics.DrawMeshInstanced(
                _bladeMesh,
                0,
                grassMaterial,
                _batches[i],
                _batches[i].Length,
                null,
                UnityEngine.Rendering.ShadowCastingMode.Off,
                false
            );
        }
    }

    private void OnDestroy()
    {
        if (_bladeMesh != null)
        {
            Destroy(_bladeMesh);
        }
    }
}