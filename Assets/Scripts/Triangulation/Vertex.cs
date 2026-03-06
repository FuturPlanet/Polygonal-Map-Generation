using UnityEngine;

[System.Serializable]
public class Vertex: System.IComparable
{
    public Vertex(float x, float y)
    {
        _x = x;
        _y = y;
    }

    public HalfEdge halfEdge;

    public Vertex() { }

    [SerializeField]
    private float _x = 0.0f;
    public float x
    {
        get => _x;
        set => _x = value;
    }

    [SerializeField]
    private float _y = 0.0f;

    public float y
    {
        get => _y;
        set => _y = value;
    }

    public static Vertex Zero { get; } = new Vertex() { x = 0.0f, y = 0.0f };
    public static Vertex operator +(Vertex v0, Vertex v1) => new Vertex() { x = v0.x + v1.x, y = v0.y + v1.y };
    public static Vertex operator -(Vertex v0, Vertex v1) => new Vertex() { x = v0.x - v1.x, y = v0.y - v1.y };
    //public static Vertex operator *(Vertex v0, Vertex v1) => new Vertex() { x = v0.x * v1.x, y = v0.y * v1.y };
    public static Vertex operator /(Vertex v0, Vertex v1) => new Vertex() { x = v0.x / v1.x, y = v0.y / v1.y };
    public static Vertex operator /(Vertex v, float f) => new Vertex() { x = v.x / f, y = v.y / f };
    public static bool operator ==(Vertex v0, Vertex v1) => v0.x == v1.x && v0.y == v1.y;
    public static bool operator !=(Vertex v0, Vertex v1) => v0.x != v1.x || v0.y != v1.y;


    public static implicit operator Vector2(Vertex v) => new Vector2(v.x, v.y);
    public static implicit operator Vector3(Vertex v) => new Vector3(v.x, v.y,0);

    public override bool Equals(object v1) 
    {
        if (v1.GetType() == typeof(Vertex))
        {
            return x == ((Vertex)v1).x && y == ((Vertex)v1).y;
        }
        else return base.Equals(v1);
    }

    public override int GetHashCode()
    {
        return base.GetHashCode();
    }

    public int CompareTo(object obj)
    {
        if (obj.GetType() != typeof(Vertex)) return 0;
        var ver = (Vertex)obj;

        if (this.x == ver.x && this.y == ver.y) return 0;
        else if (this.x < ver.x) return 1;
        else if (this.x >= ver.x)
            if (this.y > ver.y) return 1;

        return -1;
    }
}
