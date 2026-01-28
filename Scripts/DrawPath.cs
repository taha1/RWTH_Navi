using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using Vuforia;

public class DrawPath : MonoBehaviour
{
    public TMP_Dropdown ResultsDropdown;
    public GameObject ARCamera;
    public Button Menu;
    public Button Reset;

    private Transform target;     // to hold the transform of the target
    private LineRenderer line;   // to hold the LineRenderer
    private NavMeshAgent agent;  // to hold the agent of this gameObject
    private int selectedValue;   // to hold the index value of dropdown menu
    private string selectedText; // to hold the text of the dropdown menu
    private VuforiaBehaviour vuforiabehaviour;

    void Start()
    {
        line = GetComponent<LineRenderer>();  // get the LineRenderer
        agent = GetComponent<NavMeshAgent>(); // get the agent
        vuforiabehaviour = GameObject.Find("ARCamera").GetComponent<VuforiaBehaviour>(); //fetch Vuforia behaviour component

        ResultsDropdown.onValueChanged.AddListener(delegate
        {
            GetPathToTarget();
        });

        Menu.onClick.AddListener(loadMenu);
        Reset.onClick.AddListener(ResetTracking);
    }

    void loadMenu()
    {
        //Load the menu scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 2); // Load Menu scene
    }

    void ResetTracking()
    {
        //Resetting environment Tracking
        vuforiabehaviour.DevicePoseBehaviour.Reset();
    } 

    void Update()
    {
        //Drawing the calculated path to the destination
        if (target != null)
        {
            DrawPathToTarget();
        }
    }

    void GetPathToTarget()
    {
        //get the selected destination from the dropdown menu
        selectedValue = ResultsDropdown.value;
        selectedText = ResultsDropdown.options[selectedValue].text;

        //
        if (selectedText != "")
        {
            target = GameObject.Find(selectedText).transform;
            StartCoroutine(GetPath());
        }
    }
    IEnumerator GetPath()
    {
        agent.SetDestination(target.position);   // create the path

        //Align position of the agent with the ARcamera position
        agent.gameObject.transform.position = ARCamera.transform.position;
        //agent.isStopped = true;

        yield return new WaitForEndOfFrame();    // wait for the path to generate
    }

    void DrawPathToTarget()
    {
        line.positionCount = 0;  // Clear the lineRenderer

        NavMeshPath path = new NavMeshPath();
        path.ClearCorners(); // Clear path

        if (agent.CalculatePath(target.position, path))
        {
            if (path.corners.Length < 2)
                return; 

            line.positionCount = path.corners.Length; // set the array of positions to the amount of corners

            line.SetPositions(path.corners); // go through each corner and set that to the LineRenderer's position
        }
        else
        {
            // Clear the line if there is no valid path
            line.positionCount = 0;
            line.enabled = false; 
        }
    }
}

