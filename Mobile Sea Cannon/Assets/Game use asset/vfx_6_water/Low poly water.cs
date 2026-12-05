
using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class LowPolyWater : MonoBehaviour
{
    [Header("Mesh Settings")]
    [SerializeField] private int subdivisions = 30;
    [SerializeField] private float meshSize = 100f;

    [Header("Wave Settings")]
    [SerializeField] private float noiseScale = 0.08f;
    [SerializeField] private float noiseSpeed = 0.3f;
    [SerializeField] private float noiseHeight = 2f;

    [SerializeField] private float sineSpeed = 1f;
    [SerializeField] private float sineHeight = 0.3f;

    private Mesh waterMesh;
    private Vector3[] baseVertices;
    private Vector3[] displacedVertices;

    private void Start()
    {
      GenerateMesh();
    }

    private void GenerateMesh()
    {
        waterMesh = new Mesh();
        waterMesh.name = "Low Poly Water";

        int vertexCount = subdivisions * subdivisions * 6;

        Vector3[] vertices = new Vector3[vertexCount];
        int[] triangles = new int[vertexCount];

        int index = 0;
        float step = meshSize / subdivisions;

        for (int z = 0; z < subdivisions; z++)
        {
            for (int x = 0; x < subdivisions; x++)
            {
                Vector3 p00 = new Vector3(x * step, 0, z * step);
                Vector3 p10 = new Vector3((x + 1) * step, 0, z * step);
                Vector3 p01 = new Vector3(x * step, 0, (z + 1) * step);
                Vector3 p11 = new Vector3((x + 1) * step, 0, (z + 1) * step);

                if ((x + z) % 2 == 0)
                {
                    AddTriangle(vertices, triangles, ref index,
                        p00, p01, p10);

                    AddTriangle(vertices, triangles, ref index,
                        p10, p01, p11);
                }
                else
                {
                    AddTriangle(vertices, triangles, ref index,
                        p00, p01, p11);

                    AddTriangle(vertices, triangles, ref index,
                        p00, p11, p10);
                }
            }
        }

        waterMesh.vertices = vertices;
        waterMesh.triangles = triangles;

        waterMesh.RecalculateNormals();
        waterMesh.RecalculateBounds();
        waterMesh.MarkDynamic();

        GetComponent<MeshFilter>().mesh = waterMesh;

        baseVertices = waterMesh.vertices;
        displacedVertices = new Vector3[baseVertices.Length];
    }

    private void AddTriangle(
        Vector3[] vertices,
        int[] triangles,
        ref int index,
        Vector3 a,
        Vector3 b,
        Vector3 c)
    {
        vertices[index] = a;
        vertices[index + 1] = b;
        vertices[index + 2] = c;

        triangles[index] = index;
        triangles[index + 1] = index + 1;
        triangles[index + 2] = index + 2;

        index += 3;
    }

    private void Update()
    {
        AnimateWater();
    }

    private void AnimateWater()
    {
        for (int i = 0; i < baseVertices.Length; i++)
        {
            Vector3 vertex = baseVertices[i];

            float noise = Mathf.PerlinNoise(
                (vertex.x * noiseScale) + Time.time * noiseSpeed,
                (vertex.z * noiseScale) + Time.time * noiseSpeed
            ) - 0.5f;

            float sine = Mathf.Sin(
                vertex.x * 0.1f + Time.time * sineSpeed
            ) * Mathf.Sin(
                vertex.z * 0.1f + Time.time * sineSpeed
            );

            vertex.y += (noise * noiseHeight) +
                        (sine * sineHeight);

            displacedVertices[i] = vertex;
        }

        waterMesh.vertices = displacedVertices;

        // Important for low-poly flat shading
        waterMesh.RecalculateNormals();
        waterMesh.RecalculateBounds();
    }
}
