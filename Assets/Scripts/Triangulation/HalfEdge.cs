using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HalfEdge
{
    private Vertex _v0 = Vertex.Zero;
    public Vertex v0
    {
        get => _v0;
        set => _v0 = value;
    }
    private Triangle _t0;
    public Triangle t0
    {
        get => _t0;
        set => _t0 = value;
    }

    public HalfEdge(Vertex v0)
    {
        _v0 = v0;
    }

    //The next edge
    public HalfEdge nextEdge;
    //The previous
    public HalfEdge prevEdge;
    //The edge going in the opposite direction
    public HalfEdge oppositeEdge;

}