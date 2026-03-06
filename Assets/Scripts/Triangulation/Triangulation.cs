using System;
using System.Collections.Generic;
using UnityEngine;
public class Triangulation
{
    public static double Area(Vertex v0, Vertex v1, Vertex v2)
    {
        return Math.Abs((v0.x * (v1.y - v2.y) +
                         v1.x * (v2.y - v0.y) +
                         v2.x * (v0.y - v1.y)) / 2.0);
    }
    public static Triangle SuperTriangle(Vertex[,] _nodes)
    {
        float minX = float.MaxValue;
        float minY = float.MaxValue;
        float maxX = float.MinValue;
        float maxY = float.MinValue;

        for (int x = 0; x < _nodes.GetLength(0); x++)
        {
            for (int y = 0; y < _nodes.GetLength(1); y++)
            {
                minX = Mathf.Min(minX, _nodes[x, y].x);
                minY = Mathf.Min(minY, _nodes[x, y].y);
                maxX = Mathf.Max(maxX, _nodes[x, y].x);
                maxY = Mathf.Max(maxY, _nodes[x, y].y);
            }
        }
        float dX = (maxX - minX) * 10;
        float dY = (maxY - minY) * 10;
        return new Triangle(new Vertex(minX - dX, minY - dY * 3), //v0
                            new Vertex(minX - dX, maxY + dY),     //v1
                            new Vertex(maxX + dX * 3, maxY + dY));//v2
    }
	public static Vertex CalculateCircleCenter(Vertex p0, Vertex p1, Vertex p2)
	{
		//Vertex center = new Vertex();

		//float ma = (p1.y - p0.y) / (p1.x - p0.x);
		//float mb = (p2.y - p1.y) / (p2.x - p1.x);

		//center.x = (ma * mb * (p0.y - p2.y) + mb * (p0.x + p1.x) - ma * (p1.x + p2.x)) / (2 * (mb - ma));

		//center.y = (-1 / ma) * (center.x - (p0.x + p1.x) / 2) + (p0.y + p1.y) / 2;

		//return center;

		var center = new Vertex();
		center.x = (p0.x + p1.x + p2.x) / 3;
		center.y = (p0.y + p1.y + p2.y) / 3;

		return center;
	}
	public static List<Triangle> GenerateHalfEdges(List<Triangle> triangles)
	{
		OrientTrianglesClockwise(triangles);

		List<HalfEdge> halfEdges = new List<HalfEdge>(triangles.Count * 3);

		for (int i = 0; i < triangles.Count; i++)
		{
			Triangle t = triangles[i];

			HalfEdge he0 = new HalfEdge(t.v0);
			HalfEdge he1 = new HalfEdge(t.v1);
			HalfEdge he2 = new HalfEdge(t.v2);

			he0.nextEdge = he1;
			he1.nextEdge = he2;
			he2.nextEdge = he0;

			he0.prevEdge = he2;
			he1.prevEdge = he0;
			he2.prevEdge = he1;

			he0.v0.halfEdge = he1;
			he1.v0.halfEdge = he2;
			he2.v0.halfEdge = he0;

			t.halfEdge = he0;

			he0.t0 = t;
			he1.t0 = t;
			he2.t0 = t;

			halfEdges.Add(he0);
			halfEdges.Add(he1);
			halfEdges.Add(he2);
		}

		//Find the half-edges going in the opposite direction
		for (int i = 0; i < halfEdges.Count; i++)
		{
			HalfEdge he = halfEdges[i];

			Vertex goingToVertex = he.v0;
			Vertex goingFromVertex = he.prevEdge.v0;

			for (int j = 0; j < halfEdges.Count; j++)
			{
				if (i == j)
				{
					continue;
				}

				HalfEdge heOpposite = halfEdges[j];

				if (goingFromVertex == heOpposite.v0 && goingToVertex == heOpposite.prevEdge.v0)
				{
					he.oppositeEdge = heOpposite;

					break;
				}
			}
		}

        for (int i = 0; i < triangles.Count; i++)
        {
			triangles[i].halfEdge = halfEdges[i * 3];
		}
		return triangles;
	}

	public static void OrientTrianglesClockwise(List<Triangle> triangles)
	{
		for (int i = 0; i < triangles.Count; i++)
		{
			Triangle tri = triangles[i];

			Vertex v0 = new Vertex(tri.v0.x, tri.v0.y);
			Vertex v1 = new Vertex(tri.v1.x, tri.v1.y);
			Vertex v2 = new Vertex(tri.v2.x, tri.v2.y);

			if (!IsTriangleOrientedClockwise(v0, v1, v2))
			{
				tri.ChangeOrientation();
			}
		}
	}

	public static bool IsTriangleOrientedClockwise(Vertex p0, Vertex p1, Vertex p2)
	{
		bool isClockWise = true;

		float determinant = p0.x * p1.y + p2.x * p0.y + p1.x * p2.y - p0.x * p2.y - p2.x * p1.y - p1.x * p0.y;

		if (determinant > 0f)
		{
			isClockWise = false;
		}

		return isClockWise;
	}
}