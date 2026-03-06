using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TMPro;

public class Main : MonoBehaviour
{
    //Components
    private Camera MainCam;
    private GameObject ChangeStats;

    private NodeGenerator NG;
    private DelaunayAlgorithm DA;
    private VoronoiAlgorithim VA;
    private DelaunayToVoronoi D2V;
    private ColorGenerator CG;
    private DisplayMesh DM;

    private void Awake()
    {
        MainCam ??= GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();
        ChangeStats = GameObject.Find("Change Stats");
        NG  ??= this.GetComponent<NodeGenerator>();
        DA  ??= this.GetComponent<DelaunayAlgorithm>();
        VA  ??= this.GetComponent<VoronoiAlgorithim>();
        D2V ??= this.GetComponent<DelaunayToVoronoi>();
        CG  ??= this.GetComponent<ColorGenerator>();
        DM  ??= this.GetComponent<DisplayMesh>();
    }
    private void Start()
    {
        Generate();
    }
    public void Regenerate()
    {
        GameObject meshes = GameObject.Find("Meshes");
        //foreach (Transform child in meshes.transform) {
        //    Destroy(child.gameObject);
        //}
        Destroy(meshes);
        Generate();
    }
    public void Generate()
    {
        //int saveSeed = 42;
        //int saveSeed = Random.Range(0,101);
        int magnification = int.Parse(ChangeStats.transform.Find("Magnification").gameObject.transform.Find("InputField (TMP)").gameObject.GetComponent<TMP_InputField>().text);
        int saveSeed = int.Parse(ChangeStats.transform.Find("Seed").gameObject.transform.Find("InputField (TMP)").gameObject.GetComponent<TMP_InputField>().text) * 73;
        string struc = ChangeStats.transform.Find("Choose Structure").gameObject.transform.Find("Dropdown").gameObject.transform.Find("Label").gameObject.GetComponent<TMP_Text>().text;
        if (saveSeed < 0)
        {
            saveSeed *= -1;
        }
        NG.seed = saveSeed; //later from save !!!! TODO!
        int gridSize = int.Parse(ChangeStats.transform.Find("Grid Size").gameObject.transform.Find("InputField (TMP)").gameObject.GetComponent<TMP_InputField>().text) + 5;
        if (gridSize < 0)
        {
            gridSize *= -1;
        }
        NG.gridSize = gridSize;
        NG.jitter = 4.5f;// also this

        NG.Initiate();

        DA.nodes = NG.nodes;
        DA.Initiate();

        VA.seed = saveSeed;

        VA.cells = D2V.GenerateVoronoiDiagram(Triangulation.GenerateHalfEdges(DA.triangles));

        VA.cells = (from cell in VA.cells
                    orderby cell.sitePos.y, cell.sitePos.x
                    select cell).ToList();

        Transform trans = MainCam.transform;



        float farClip = (NG.gridSize * 4 + 375);
        if (MainCam.farClipPlane < farClip) 
        {
            MainCam.farClipPlane = farClip;
        } 
        MainCam.transform.position = new Vector3(trans.position.x, trans.position.y, -farClip + 10);

        CG.cells = VA.cells;
        //CG.CurveColoring(saveSeed);
        CG.magnification = magnification;
        if(struc == "Standart")
        {
            CG.Standart(saveSeed);
        }
        else if (struc == "Island")
        {
            CG.Island(saveSeed);
        }        
        else if (struc == "ColorCurve")
        {
            CG.CurveColoring(saveSeed);
        }

        DM.DisplayVoronoiCells(CG.cells);

        Debug.Log("Done");
    }
}