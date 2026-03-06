using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VoronoiAlgorithim : MonoBehaviour
{
    [HideInInspector]
    public int seed;

    [HideInInspector]
    public float halfMapSize = 10f;

    [HideInInspector]
    public float numberOfPoints = 20;

    [HideInInspector]
    public List<VoronoiCell> cells;
    private void OnDrawGizmos()
    {
        ////Generate the random sites
        //List<Vector3> randomSites = new List<Vector3>();

        ////Generate random numbers with a seed
        //Random.InitState(seed);

        //float max = halfMapSize;
        //float min = -halfMapSize;

        //for (int i = 0; i < numberOfPoints; i++)
        //{
        //    float randomX = Random.Range(min, max);
        //    float randomZ = Random.Range(min, max);

        //    randomSites.Add(new Vector3(randomX, 0f, randomZ));
        //}

        ////Points outside of the screen for voronoi which has some cells that are infinite
        //float bigSize = halfMapSize * 5f;

        ////Star shape which will give a better result when a cell is infinite large
        ////When using other shapes, some of the infinite cells misses triangles
        //randomSites.Add(new Vector3(0f, 0f, bigSize));
        //randomSites.Add(new Vector3(0f, 0f, -bigSize));
        //randomSites.Add(new Vector3(bigSize, 0f, 0f));
        //randomSites.Add(new Vector3(-bigSize, 0f, 0f));


        ////Generate the voronoi diagram
        //List<VoronoiCell> cells = DelaunayToVoronoi.GenerateVoronoiDiagram(randomSites);


        //Debug
        //Display the voronoi diagram
        //if (Application.isPlaying)
        //{
        //    DisplayVoronoiCells(cells);
        //}

        ////Display the sites
        //Gizmos.color = Color.white;

        //for (int i = 0; i < randomSites.Count; i++)
        //{
        //    float radius = 0.2f;

        //    Gizmos.DrawSphere(randomSites[i], radius);
        //}
    }

    //Display the voronoi diagram with mesh
    private void DisplayVoronoiCells(List<VoronoiCell> cells)
    {
        Random.InitState(seed);

        for (int i = 0; i < cells.Count; i++)
        {
            Gizmos.color = new Color(Random.Range(0f, 1f), Random.Range(0f, 1f), Random.Range(0f, 1f), 1f);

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

            Mesh triangleMesh = new Mesh();

            triangleMesh.vertices = vertices.ToArray();

            triangleMesh.triangles = triangles.ToArray();

            triangleMesh.RecalculateNormals();

            Gizmos.DrawMesh(triangleMesh);
        }
    }
}