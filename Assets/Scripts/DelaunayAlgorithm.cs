using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DelaunayAlgorithm : MonoBehaviour
{
    private Triangle superTriangle;
    [HideInInspector]
    public Vertex[,] nodes = new Vertex[0,0];
    public List<Triangle> triangles = new List<Triangle>();
    public void Initiate()
    {
        triangles.Clear();
        superTriangle ??= Triangulation.SuperTriangle(nodes);//Creating SuperTriangle for inital kickoff
        triangles.Add(superTriangle);

        foreach (Vertex vertex in nodes)
        {
            AddVertex(vertex);
            //yield return new WaitForEndOfFrame();
        }
        triangles = (from triangle in triangles
                     where !((triangle.v0 == superTriangle.v0 || triangle.v0 == superTriangle.v1 || triangle.v0 == superTriangle.v2) ||
                     (triangle.v1 == superTriangle.v0 || triangle.v1 == superTriangle.v1 || triangle.v1 == superTriangle.v2) ||
                     (triangle.v2 == superTriangle.v0 || triangle.v2 == superTriangle.v1 || triangle.v2 == superTriangle.v2))
                     select triangle).ToList();
    }
    private void AddVertex(Vertex vertex)
    {
        var edges = new List<Edge>();
        var filteredTriangles = new List<Triangle>();

        foreach (var triangle in triangles)
        {
            if (triangle.InCircumCirc(vertex))
            {
                edges.Add(new Edge(triangle.v0, triangle.v1));
                edges.Add(new Edge(triangle.v1, triangle.v2));
                edges.Add(new Edge(triangle.v2, triangle.v0));
            }
            else
            {
                filteredTriangles.Add(triangle);
            }
        }
        triangles = filteredTriangles;

        edges = UniqueEdges(edges);

        foreach (var edge in edges)
        {
            triangles.Add(new Triangle(edge.v0, edge.v1, vertex));
        }
    }
    private List<Edge> UniqueEdges(List<Edge> edges)
    {
        List<Edge> uniqueEdges = new List<Edge>();
        for (int a = 0; a < edges.Count; a++)
        {
            bool isUnique = true;
            for (int b = 0; b < edges.Count; b++)
            {
                if(a != b && edges[a].Equals(edges[b]))
                {
                    isUnique = false;
                    break;
                }
            }
            if (isUnique)
            {
                uniqueEdges.Add(edges[a]);
            }
        }
        return uniqueEdges;
    }
    //private void ondrawgizmos()
    //{
    //    gizmos.color = color.blue;
    //    foreach (var triangle in triangles)
    //    {
    //        gizmos.drawline(triangle.v0, triangle.v1);
    //        gizmos.drawline(triangle.v1, triangle.v2);
    //        gizmos.drawline(triangle.v2, triangle.v0);
    //    }
    //}
}
