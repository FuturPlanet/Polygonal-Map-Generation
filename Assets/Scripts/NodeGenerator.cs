using UnityEngine;

public class NodeGenerator : MonoBehaviour
{
    [HideInInspector]
    public int seed;
    [HideInInspector]
    public int gridSize;
    [HideInInspector]
    public float jitter;

    [HideInInspector]
    public Vertex[,] nodes = new Vertex[0,0];

    private int[] flickerX = {1, 1, -1, -1, 1, -1, 1, -1 };
    private int[] flickerY = {1, -1, 1, -1, 1, 1, -1, -1 };
    private byte flicker = 0;
    public void Initiate()
    {
        nodes = new Vertex[gridSize, gridSize];
        GenerateMap(); //temp
    }
    private void GenerateMap() 
    {
        Random.InitState(seed); //Making Random consistent with seed
        for (int x = 0; x < gridSize; x++)
        {
            for (int y = 0; y < gridSize; y++)
            {
                nodes[x, y] = new Vertex((x + Jitter()) * flickerX[flicker], (y + Jitter()) * flickerY[flicker]);
                flicker++;
                if (flicker > 7) flicker = 0;
            }
        }
    }
    private float Jitter()
    {
        return jitter * (Random.Range(0, 101) - Random.Range(0, 101));
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        for (int x = 0; x < gridSize; x++)
        {
            for (int y = 0; y < gridSize; y++)
            {
                Gizmos.DrawSphere(nodes[x, y], 0.1f);
            }
        }
    }
}