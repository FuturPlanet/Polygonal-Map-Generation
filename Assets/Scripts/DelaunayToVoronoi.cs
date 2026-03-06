using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DelaunayToVoronoi : MonoBehaviour
{
    public List<VoronoiCell> GenerateVoronoiDiagram(List<Triangle> triangles)
    {
        List<VoronoiEdge> voronoiEdges = new List<VoronoiEdge>();

        for (int i = 0; i < triangles.Count; i++)
        {
            Triangle t = triangles[i];

            //Each triangle consists of these edges
            HalfEdge e0 = t.halfEdge;
            HalfEdge e1 = e0.nextEdge;
            HalfEdge e2 = e1.nextEdge;

            Vertex center2D = Triangulation.CalculateCircleCenter(e0.v0, e1.v0, e2.v0);

            Vector3 voronoiVertex = new Vector3(center2D.x, center2D.y, 0f);

            TryAddVoronoiEdgeFromTriangleEdge(e0, voronoiVertex, voronoiEdges);
            TryAddVoronoiEdgeFromTriangleEdge(e1, voronoiVertex, voronoiEdges);
            TryAddVoronoiEdgeFromTriangleEdge(e2, voronoiVertex, voronoiEdges);
        }

        List<VoronoiCell> voronoiCells = new List<VoronoiCell>();

        for (int i = 0; i < voronoiEdges.Count; i++)
        {
            VoronoiEdge e = voronoiEdges[i];

            //Find the position in the list of all cells that includes this site
            int cellPos = TryFindCellPos(e, voronoiCells);

            //No cell was found so we need to create a new cell
            if (cellPos == -1)
            {
                VoronoiCell newCell = new VoronoiCell(e.sitePos);

                voronoiCells.Add(newCell);

                newCell.edges.Add(e);
            }
            else
            {
                voronoiCells[cellPos].edges.Add(e);
            }
        }


        return voronoiCells;
    }

    private static int TryFindCellPos(VoronoiEdge e, List<VoronoiCell> voronoiCells)
    {
        for (int i = 0; i < voronoiCells.Count; i++)
        {
            if (e.sitePos == voronoiCells[i].sitePos)
            {
                return i;
            }
        }

        return -1;//Returns -1 if no cell is found
    }

    private static void TryAddVoronoiEdgeFromTriangleEdge(HalfEdge e, Vector3 voronoiVertex, List<VoronoiEdge> allEdges)
    {
        if (e.oppositeEdge == null)
        {
            return;
        }

        HalfEdge eNeighbor = e.oppositeEdge;

        Vertex center2D = Triangulation.CalculateCircleCenter(eNeighbor.v0, eNeighbor.nextEdge.v0, eNeighbor.nextEdge.nextEdge.v0);

        Vector3 voronoiVertexNeighbor = new Vector3(center2D.x, center2D.y, 0f);

        VoronoiEdge edge = new VoronoiEdge(voronoiVertex, voronoiVertexNeighbor, e.prevEdge.v0);

        allEdges.Add(edge);
    }
}

public class VoronoiEdge
{
    public Vector3 v0;
    public Vector3 v1;

    public Vertex sitePos;

    public VoronoiEdge(Vector3 _v0, Vector3 _v1, Vertex sitePos)
    {
        this.v0 = _v0;
        this.v1 = _v1;

        this.sitePos = sitePos;
    }
}