using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using Vuforia;

public class AgentControl : MonoBehaviour
{
    public GameObject ARCamera;
    public Camera Camera;
    public Slider zoomSlider;

    private float maxZoom = 15f;
    private float minZoom = 60f;
    private NavMeshAgent navMeshAgent;

    void Start()
    {
        //Fetch navigation mesh component
        navMeshAgent = GetComponent<NavMeshAgent>();

        //Set NavMeshAgent as child of MultipleArea
        navMeshAgent.gameObject.transform.parent = GameObject.Find("MultipleArea").transform;

        if (zoomSlider != null)
        {
            // Add a listener to the slider's value change event
            zoomSlider.onValueChanged.AddListener(OnSliderValueChanged);
        }
    }
    void Update()
    {

        //Align position of the agent with the ARcamera position
        navMeshAgent.gameObject.transform.position = ARCamera.transform.position;

        //Align x and y position of the 2D camera to follow the agent
        Camera.transform.position = new Vector3(ARCamera.transform.position.x, Camera.transform.position.y, ARCamera.transform.position.z);
    }

    void OnSliderValueChanged(float value)
    {
        // Map the slider value to the zoom range
        float zoomLevel = Mathf.Lerp(minZoom, maxZoom, value);

        // Apply the zoom to the camera
        Camera.fieldOfView = zoomLevel;
    }
}
