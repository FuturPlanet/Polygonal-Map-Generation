using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Table1 : MonoBehaviour
{
    private Dictionary<string, WorldTileType> stats = new Dictionary<string, WorldTileType>();
    public WorldTileType[,,] HeatHumidityDepthTable = new WorldTileType[5, 5, 4];

    private void Awake()
    {
        CreateWorldTileType("Dry Tundra",  new Color32(114, 102, 102, 255));
        CreateWorldTileType("Tundra",  new Color32(114, 102, 102, 255));
        CreateWorldTileType("Ice Sheet",  new Color32(211, 217, 210, 255));
        CreateWorldTileType("Sea Ice",  new Color32(214, 242, 238, 255));
        CreateWorldTileType("Boreal Forest", new Color32(161, 120, 92, 255));
        CreateWorldTileType("Shallow Water", new Color32(0, 154, 206, 255));
        CreateWorldTileType("Ocean", new Color32(2, 105, 190, 255));
        CreateWorldTileType("Drylands", new Color32(250, 213, 165, 255));
        CreateWorldTileType("Grasslands", new Color32(128, 177, 69, 255));
        CreateWorldTileType("Temperate Forest", new Color32(34, 139, 34, 255));
        CreateWorldTileType("Wetlands", new Color32(166, 185, 111, 255));
        CreateWorldTileType("Savannah", new Color32(247, 148, 95, 255));
        CreateWorldTileType("Swamp", new Color32(116, 136, 60, 255));
        CreateWorldTileType("Desert", new Color32(250, 213, 165, 255));
        CreateWorldTileType("Tropical Forest",  new Color32(32, 202, 16, 255));
        CreateWorldTileType("Mountains",  new Color32(129, 139, 153, 255));
        CreateWorldTileType("Snowy Mountains",  new Color32(177, 196, 216, 255));
        //                     Hu He De
        HeatHumidityDepthTable[0, 0, 0] = stats["Dry Tundra"];
        HeatHumidityDepthTable[1, 0, 0] = stats["Sea Ice"];
        HeatHumidityDepthTable[2, 0, 0] = stats["Sea Ice"];
        HeatHumidityDepthTable[3, 0, 0] = stats["Sea Ice"];
        HeatHumidityDepthTable[4, 0, 0] = stats["Sea Ice"];

        HeatHumidityDepthTable[0, 1, 0] = stats["Dry Tundra"];
        HeatHumidityDepthTable[1, 1, 0] = stats["Shallow Water"];
        HeatHumidityDepthTable[2, 1, 0] = stats["Ocean"];
        HeatHumidityDepthTable[3, 1, 0] = stats["Ocean"];
        HeatHumidityDepthTable[4, 1, 0] = stats["Ocean"];

        HeatHumidityDepthTable[0, 2, 0] = stats["Drylands"];
        HeatHumidityDepthTable[1, 2, 0] = stats["Shallow Water"];
        HeatHumidityDepthTable[2, 2, 0] = stats["Ocean"];
        HeatHumidityDepthTable[3, 2, 0] = stats["Ocean"];
        HeatHumidityDepthTable[4, 2, 0] = stats["Ocean"];

        HeatHumidityDepthTable[0, 3, 0] = stats["Drylands"];
        HeatHumidityDepthTable[1, 3, 0] = stats["Shallow Water"];
        HeatHumidityDepthTable[2, 3, 0] = stats["Shallow Water"];
        HeatHumidityDepthTable[3, 3, 0] = stats["Ocean"];
        HeatHumidityDepthTable[4, 3, 0] = stats["Ocean"];

        HeatHumidityDepthTable[0, 4, 0] = stats["Desert"];
        HeatHumidityDepthTable[1, 4, 0] = stats["Drylands"];
        HeatHumidityDepthTable[2, 4, 0] = stats["Shallow Water"];
        HeatHumidityDepthTable[3, 4, 0] = stats["Shallow Water"];
        HeatHumidityDepthTable[4, 4, 0] = stats["Ocean"];


        HeatHumidityDepthTable[0, 0, 1] = stats["Dry Tundra"];
        HeatHumidityDepthTable[1, 0, 1] = stats["Tundra"];
        HeatHumidityDepthTable[2, 0, 1] = stats["Ice Sheet"];
        HeatHumidityDepthTable[3, 0, 1] = stats["Ice Sheet"];
        HeatHumidityDepthTable[4, 0, 1] = stats["Sea Ice"];

        HeatHumidityDepthTable[0, 1, 1] = stats["Dry Tundra"];
        HeatHumidityDepthTable[1, 1, 1] = stats["Tundra"];
        HeatHumidityDepthTable[2, 1, 1] = stats["Wetlands"];
        HeatHumidityDepthTable[3, 1, 1] = stats["Shallow Water"];
        HeatHumidityDepthTable[4, 1, 1] = stats["Shallow Water"];

        HeatHumidityDepthTable[0, 2, 1] = stats["Drylands"];
        HeatHumidityDepthTable[1, 2, 1] = stats["Grasslands"];
        HeatHumidityDepthTable[2, 2, 1] = stats["Wetlands"];
        HeatHumidityDepthTable[3, 2, 1] = stats["Wetlands"];
        HeatHumidityDepthTable[4, 2, 1] = stats["Shallow Water"];

        HeatHumidityDepthTable[0, 3, 1] = stats["Savannah"];
        HeatHumidityDepthTable[1, 3, 1] = stats["Grasslands"];
        HeatHumidityDepthTable[2, 3, 1] = stats["Swamp"];
        HeatHumidityDepthTable[3, 3, 1] = stats["Swamp"];
        HeatHumidityDepthTable[4, 3, 1] = stats["Shallow Water"];

        HeatHumidityDepthTable[0, 4, 1] = stats["Desert"];
        HeatHumidityDepthTable[1, 4, 1] = stats["Desert"];
        HeatHumidityDepthTable[2, 4, 1] = stats["Swamp"];
        HeatHumidityDepthTable[3, 4, 1] = stats["Swamp"];
        HeatHumidityDepthTable[4, 4, 1] = stats["Shallow Water"];


        HeatHumidityDepthTable[0, 0, 2] = stats["Dry Tundra"];
        HeatHumidityDepthTable[1, 0, 2] = stats["Tundra"];
        HeatHumidityDepthTable[2, 0, 2] = stats["Tundra"];
        HeatHumidityDepthTable[3, 0, 2] = stats["Ice Sheet"];
        HeatHumidityDepthTable[4, 0, 2] = stats["Ice Sheet"];

        HeatHumidityDepthTable[0, 1, 2] = stats["Dry Tundra"];
        HeatHumidityDepthTable[1, 1, 2] = stats["Tundra"];
        HeatHumidityDepthTable[2, 1, 2] = stats["Tundra"];
        HeatHumidityDepthTable[3, 1, 2] = stats["Boreal Forest"];
        HeatHumidityDepthTable[4, 1, 2] = stats["Boreal Forest"];

        HeatHumidityDepthTable[0, 2, 2] = stats["Savannah"];
        HeatHumidityDepthTable[1, 2, 2] = stats["Grasslands"];
        HeatHumidityDepthTable[2, 2, 2] = stats["Temperate Forest"];
        HeatHumidityDepthTable[3, 2, 2] = stats["Wetlands"];
        HeatHumidityDepthTable[4, 2, 2] = stats["Wetlands"];

        HeatHumidityDepthTable[0, 3, 2] = stats["Savannah"];
        HeatHumidityDepthTable[1, 3, 2] = stats["Grasslands"];
        HeatHumidityDepthTable[2, 3, 2] = stats["Temperate Forest"];
        HeatHumidityDepthTable[3, 3, 2] = stats["Swamp"];
        HeatHumidityDepthTable[4, 3, 2] = stats["Swamp"];

        HeatHumidityDepthTable[0, 4, 2] = stats["Desert"];
        HeatHumidityDepthTable[1, 4, 2] = stats["Desert"];
        HeatHumidityDepthTable[2, 4, 2] = stats["Tropical Forest"];
        HeatHumidityDepthTable[3, 4, 2] = stats["Tropical Forest"];
        HeatHumidityDepthTable[4, 4, 2] = stats["Tropical Forest"];


        HeatHumidityDepthTable[0, 0, 3] = stats["Mountains"];
        HeatHumidityDepthTable[1, 0, 3] = stats["Snowy Mountains"];
        HeatHumidityDepthTable[2, 0, 3] = stats["Snowy Mountains"];
        HeatHumidityDepthTable[3, 0, 3] = stats["Snowy Mountains"];
        HeatHumidityDepthTable[4, 0, 3] = stats["Snowy Mountains"];

        HeatHumidityDepthTable[0, 1, 3] = stats["Mountains"];
        HeatHumidityDepthTable[1, 1, 3] = stats["Snowy Mountains"];
        HeatHumidityDepthTable[2, 1, 3] = stats["Snowy Mountains"];
        HeatHumidityDepthTable[3, 1, 3] = stats["Snowy Mountains"];
        HeatHumidityDepthTable[4, 1, 3] = stats["Snowy Mountains"];

        HeatHumidityDepthTable[0, 2, 3] = stats["Mountains"];
        HeatHumidityDepthTable[1, 2, 3] = stats["Mountains"];
        HeatHumidityDepthTable[2, 2, 3] = stats["Mountains"];
        HeatHumidityDepthTable[3, 2, 3] = stats["Snowy Mountains"];
        HeatHumidityDepthTable[4, 2, 3] = stats["Snowy Mountains"];

        HeatHumidityDepthTable[0, 3, 3] = stats["Mountains"];
        HeatHumidityDepthTable[1, 3, 3] = stats["Mountains"];
        HeatHumidityDepthTable[2, 3, 3] = stats["Mountains"];
        HeatHumidityDepthTable[3, 3, 3] = stats["Mountains"];
        HeatHumidityDepthTable[4, 3, 3] = stats["Mountains"];

        HeatHumidityDepthTable[0, 4, 3] = stats["Mountains"];
        HeatHumidityDepthTable[1, 4, 3] = stats["Mountains"];
        HeatHumidityDepthTable[2, 4, 3] = stats["Mountains"];
        HeatHumidityDepthTable[3, 4, 3] = stats["Mountains"];
        HeatHumidityDepthTable[4, 4, 3] = stats["Mountains"];
    }
    public void CreateWorldTileType(string name, Color32 color32)
    {
        WorldTileType newWTT = new WorldTileType();
        newWTT.name = name;
        newWTT.color32 = color32;

        stats.Add(name, newWTT);
    }
}
