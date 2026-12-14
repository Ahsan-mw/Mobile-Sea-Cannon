using UnityEngine;

public class MeshMakingYT : MonoBehaviour
{
    private Mesh mesh;

    private void Start()
    {
         mesh  = new Mesh();

        Vector3[] vertex = new Vector3[4];
        int[] trigangle = new int[6];

        vertex[0] = new Vector3(0, 1, 0);
        vertex[1] = new Vector3(0, 0, 0);
        vertex[2] = new Vector3(1, 0, 0);
        vertex[3] = new Vector3(1, 1, 0);



        trigangle[0] = 0;
        trigangle[1] = 1;
        trigangle[2] = 2;

        trigangle[3] = 0;
        trigangle[4] = 2;
        trigangle[5] = 3;

        mesh.vertices = vertex;
        mesh.triangles = trigangle;


        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        GameObject meshGo = new GameObject("My Triangle");

        meshGo.AddComponent<MeshFilter>().mesh = mesh;

        MeshRenderer renderer = meshGo.AddComponent<MeshRenderer>();

        renderer.material = new Material(
            Shader.Find("Universal Render Pipeline/Unlit"));



    }
}
