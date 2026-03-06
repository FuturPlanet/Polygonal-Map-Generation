using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColorGenerator : MonoBehaviour
{
    private Curve Cu;

    public List<VoronoiCell> cells;

    public int magnification;

    private void Awake()
    {
        Cu ??= this.GetComponent<Curve>();
    }
    public void CurveColoring(int seed)
    {
        foreach (VoronoiCell cell in cells)
        {
            var noise = Mathf.PerlinNoise(cell.sitePos.x * magnification * 0.001f * seed, cell.sitePos.y * magnification * 0.001f * seed);
            Color color = Color.HSVToRGB(noise, 1f, 1f);
            cell.color = color;
        }
    }
    public void Standart(int seed)
    {
        Table1 table = GameObject.FindGameObjectWithTag("Tables").GetComponent<Table1>();
        foreach (VoronoiCell cell in cells)
        {
            int humiditySeed = seed * 17;
            int heatSeed = seed * 7;
            int depthSeed = seed;

            byte possDepth = 4;
            byte possHeat = 5;
            byte possHumidity = 5;

            int humidity = GetIDUsingPerlin(possHumidity, humiditySeed, magnification, cell.sitePos.x, cell.sitePos.y);//Humidity
            int heat = GetIDUsingPerlin(possHeat, heatSeed, magnification, cell.sitePos.x, cell.sitePos.y);//Heat
            int depth = GetIDUsingPerlin(possDepth, depthSeed, magnification, cell.sitePos.x, cell.sitePos.y);//Depth

            cell.color = table.HeatHumidityDepthTable[humidity, heat, depth].color32;
        }
    }
    public void Island(int seed)
    {
        Table1 table = GameObject.FindGameObjectWithTag("Tables").GetComponent<Table1>();

        Random.InitState(seed);

        VoronoiCell max = cells[cells.Count - 1];
        float maxDist = Vector3.Distance(Vector3.zero, max.sitePos);

        foreach (VoronoiCell cell in cells)
        {
            int humiditySeed = seed * 17;
            int heatSeed = seed * 7;
            int extraDepthSeed = seed;

            byte possExtraDepth = 2;
            byte possDepth = 4;
            byte possHeat = 5;
            byte possHumidity = 5;

            int humidity = GetIDUsingPerlin(possHumidity, humiditySeed, magnification, cell.sitePos.x, cell.sitePos.y);//Humidity
            int heat = GetIDUsingPerlin(possHeat, heatSeed, magnification, cell.sitePos.x, cell.sitePos.y);//Heat
            int extraDepth = GetIDUsingPerlin(possExtraDepth, extraDepthSeed, magnification * 5, cell.sitePos.x, cell.sitePos.y);

            float dist = Vector3.Distance(Vector3.zero, cell.sitePos);
            float distPerc = dist / maxDist;

            if(distPerc > 0.75f)//Ocean
            {
                cell.color = table.HeatHumidityDepthTable[2, 2, 0].color32;
            }
            else if(distPerc < 0.75f && distPerc > 0.45f)//Make uneaven coast
            {
                int depth = (int)(Cu.islandCurve.Evaluate(distPerc) * possDepth) - extraDepth;

                if (depth >= possDepth)
                {
                    depth = possDepth - 1;
                }
                else if (depth < 0)
                {
                    depth = 0;
                }
                cell.color = table.HeatHumidityDepthTable[humidity, heat, depth].color32;
            }
            else
            {
                int depth = (int)(Cu.islandCurve.Evaluate(distPerc) * possDepth);

                if (depth >= possDepth)
                {
                    depth = possDepth - 1;
                }
                else if (depth < 0)
                {
                    depth = 0;
                }
                cell.color = table.HeatHumidityDepthTable[humidity, heat, depth].color32;
            }
        }
    }
    private int GetIDUsingPerlin(int poss, int seed, float magnification, float x, float y)
    {
        float rawPerlin = Mathf.PerlinNoise((x + seed) / magnification, (y + seed) / magnification);
        float clampPerlin = Mathf.Clamp(rawPerlin, 0.0f, 1.0f);
        float scaledPerlin = clampPerlin * poss;
        if (scaledPerlin >= poss)
        {
            scaledPerlin = poss - 1;
        }
        else if(scaledPerlin < 0)
        {
            scaledPerlin = 0;
        }
        return Mathf.FloorToInt(scaledPerlin);
    }
}
