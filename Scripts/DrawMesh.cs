using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AI;

public class DrawMesh : MonoBehaviour
{
    public Material MeshMaterial;
    public Vector3 GeneratedMeshOffset = new(0,-10f, 0);

    //private GameObject MeshVisualisation;
    public GameObject MeshVisualisation;
    void Start()
    {   //New meshvisualisation GameObject
        MeshVisualisation = new("NavMesh visualisation");

        //Set GameObject as child of MultipleArea object
        MeshVisualisation.transform.parent = GameObject.Find("MultipleArea").transform;

        //Add Mesh components
        MeshRenderer renderer = MeshVisualisation.AddComponent<MeshRenderer>();
        MeshFilter filter = MeshVisualisation.AddComponent<MeshFilter>();
        Mesh navMesh = new Mesh();

        NavMeshTriangulation triangulation = NavMesh.CalculateTriangulation();

        navMesh.SetVertices(triangulation.vertices);
        navMesh.SetIndices(triangulation.indices, MeshTopology.Triangles, 0);

        //Add material to mesh
        renderer.sharedMaterial = MeshMaterial;
        filter.mesh = navMesh;

    }

    // Update is called once per frame
    void Update()
    {
        //Activate the mesh at runtime
        MeshVisualisation.SetActive(true);

        //hide the mesh underground
        MeshVisualisation.transform.position = GeneratedMeshOffset;

      //Align the mesh with scanned area
      MeshVisualisation.transform.position = GameObject.Find("MultipleArea").transform.position;
    }
}
