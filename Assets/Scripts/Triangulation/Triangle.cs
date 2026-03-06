using UnityEngine;

[System.Serializable]
public class Triangle
{
    public Triangle(Vertex v0, Vertex v1, Vertex v2)
    {
        _v0 = v0;
        _v1 = v1;
        _v2 = v2;
    }

    public Triangle()
    {
    }

    [SerializeField]
    private Vertex _v0 = Vertex.Zero;
    public Vertex v0
    {
        get { return _v0; }
        set { _v0 = value; }
    }

    [SerializeField]
    private Vertex _v1 = Vertex.Zero;
    public Vertex v1
    {
        get { return _v1; }
        set { _v1 = value; }
    }

    [SerializeField]
    private Vertex _v2 = Vertex.Zero;
    public Vertex v2
    {
        get { return _v2; }
        set { _v2 = value; }
    }

    public HalfEdge halfEdge;
    public Triangle(HalfEdge halfEdge)
    {
        this.halfEdge = halfEdge;
    }

    public bool InCircumCirc(Vertex vertex)
    {
        if((v1.x - v0.x) * (v2.y - v0.y) - (v2.x - v0.x) * (v1.y - v0.y) > 0)
        {
            float dv0x = v0.x - vertex.x;
            float dv0y = v0.y - vertex.y;
            float dv1x = v1.x - vertex.x;
            float dv1y = v1.y - vertex.y;
            float dv2x = v2.x - vertex.x;
            float dv2y = v2.y - vertex.y;
            return (
                (dv0x * dv0x + dv0y * dv0y) * (dv1x * dv2y - dv2x * dv1y) -
                (dv1x * dv1x + dv1y * dv1y) * (dv0x * dv2y - dv2x * dv0y) +
                (dv2x * dv2x + dv2y * dv2y) * (dv0x * dv1y - dv1x * dv0y)
            ) > 0;
        }
        else
        {
            float dv0x = v2.x - vertex.x;
            float dv0y = v2.y - vertex.y;
            float dv1x = v1.x - vertex.x;
            float dv1y = v1.y - vertex.y;
            float dv2x = v0.x - vertex.x;
            float dv2y = v0.y - vertex.y;
            return (
                (dv0x * dv0x + dv0y * dv0y) * (dv1x * dv2y - dv2x * dv1y) -
                (dv1x * dv1x + dv1y * dv1y) * (dv0x * dv2y - dv2x * dv0y) +
                (dv2x * dv2x + dv2y * dv2y) * (dv0x * dv1y - dv1x * dv0y)
            ) > 0;
        }
    }
    public bool InTriangle(Vertex vertex)
    {
        double A = Triangulation.Area(v0, v1, v2);

        double A1 = Triangulation.Area(vertex, v1, v2);

        double A2 = Triangulation.Area(v0, vertex, v2);

        double A3 = Triangulation.Area(v0, v1, vertex);

        return (A == A1 + A2 + A3);
    }

    //Change orientation of triangle from cw -> ccw or ccw -> cw
    public void ChangeOrientation()
    {
        Vertex temp = this.v0;

        this.v0 = this.v1;

        this.v1 = temp;
    }
}
