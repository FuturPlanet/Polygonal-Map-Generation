using UnityEngine;

[System.Serializable]
public class Edge
{
    public Edge() { }
    public Edge(Vertex v0, Vertex v1)
    {
        _v0 = v0;
        _v1 = v1;
    }

    [SerializeField]
    private Vertex _v0 = Vertex.Zero;
    public Vertex v0
    {
        get => _v0;
        set => _v0 = value;
    }
    [SerializeField]
    private Vertex _v1 = Vertex.Zero;
    public Vertex v1
    {
        get => _v1;
        set => _v1 = value;
    }
    //public static Edge Zero { get; } = new Edge() { v0 = Vertex.Zero, v1 = Vertex.Zero };
    public static bool operator ==(Edge e0, Edge e1) => (e0.v0 == e1.v0 && e0.v1 == e1.v1) || (e0.v0 == e1.v1 && e0.v1 == e1.v0);
    public static bool operator !=(Edge e0, Edge e1) => !(e0 == e1);
    public override bool Equals(object e1)
    {
        if (e1.GetType() == typeof(Edge)) return this == (Edge)e1;
        else return base.Equals(e1);
    }
    public override int GetHashCode()
    {
        return base.GetHashCode();
    }
}
