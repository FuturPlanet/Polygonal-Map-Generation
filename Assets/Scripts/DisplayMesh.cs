using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DisplayMesh : MonoBehaviour
{
    [SerializeField]
    private GameObject toInstanciate;
    [SerializeField]
    private Material baseMat;
    public void DisplayVoronoiCells(List<VoronoiCell> cells)
    {
        GameObject meshHolder = new GameObject("Meshes");
        meshHolder.transform.parent = this.gameObject.transform;

        for (int i = 0; i < cells.Count; i++)
        {
            List<Vector3> vertices = new List<Vector3>();
            List<int> triangles = new List<int>();

            VoronoiCell c = cells[i];
            Vector3 p0 = c.sitePos;

            vertices.Add(p0);

            for (int j = 0; j < c.edges.Count; j++)
            {
                vertices.Add(c.edges[j].v1);
                vertices.Add(c.edges[j].v0);

                triangles.Add(0);
                triangles.Add(vertices.Count - 2);
                triangles.Add(vertices.Count - 1);
            }

            int count = vertices.Count;
            Color[] colors = new Color[count];
            for (int v = 0; v < count; v++)
            {
                colors[v] = Color.Lerp(Color.red, Color.green, vertices[v].y);
            }

            Mesh triangleMesh = new Mesh();

            triangleMesh.vertices = vertices.ToArray();
            triangleMesh.triangles = triangles.ToArray();
            //triangleMesh.colors = colors;

            triangleMesh.RecalculateNormals();

            toInstanciate.GetComponent<MeshFilter>().mesh = triangleMesh;
            Material newMat = new Material(baseMat.shader);
            newMat.color = c.color;
            toInstanciate.GetComponent<MeshRenderer>().material = newMat;

            GameObject meshObject = new GameObject("Mesh");
            meshObject.transform.parent = meshHolder.gameObject.transform;

            Instantiate<GameObject>(toInstanciate, meshObject.transform);
        }
    }
}
