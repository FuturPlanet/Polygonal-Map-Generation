using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VoronoiCell
{
    public Vertex sitePos;

    public List<VoronoiEdge> edges = new List<VoronoiEdge>();

    public VoronoiCell(Vertex sitePos)
    {
        this.sitePos = sitePos;
    }

    public Color32 color;
}
