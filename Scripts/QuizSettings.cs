using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using Unity.XR.CoreUtils;
using Vuforia;
using TMPro;
using UnityEngine.SceneManagement;

public class QuizSettings : MonoBehaviour
{
    public GameObject Answersign_1;
    public GameObject Answersign_2;
    public GameObject Answersign_3;
    public GameObject Answersign_4;
    public TextMeshProUGUI scoreboard;
    public GameObject imageTarget;
    public Button Menu;

    private MeshRenderer SignMaterial1;
    private MeshRenderer SignMaterial2;
    private MeshRenderer SignMaterial3;
    private MeshRenderer SignMaterial4;
    private static int score;

    // Start is called before the first frame update
    void Start()
    {
        SignMaterial1 = Answersign_1.transform.GetChild(1).GetComponent<MeshRenderer>();
        SignMaterial2 = Answersign_2.transform.GetChild(1).GetComponent<MeshRenderer>();
        SignMaterial3 = Answersign_3.transform.GetChild(1).GetComponent<MeshRenderer>();
        SignMaterial4 = Answersign_4.transform.GetChild(1).GetComponent<MeshRenderer>();

        Menu.onClick.AddListener(loadMenu);

        //Initialise score
        score = 0;
    }

    void loadMenu()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 3); // Load Menu scene
    }

    // Update is called once per frame
    void Update()
    {
        //change color when clicked upon
        if (Input.GetMouseButtonDown(0))
        {
            if (Answersign_1 == GetClickedObject(out RaycastHit hit_1))
            {
                print("clicked/touched!");

                //add the score if answer is correct
                if (SignMaterial1.materials[0].color != Color.green)
                {
                    score++;
                    scoreboard.text = "Score: " + score.ToString() + "/25";
                }

                //set the correct answer to green color
                SignMaterial1.materials[0].color = Color.green;
            }
            
            if(Answersign_2 == GetClickedObject(out RaycastHit hit_2))
            {
                //set the wrong answer to red color
                SignMaterial2.materials[0].color = Color.red;

                //set the correct answer to green color
                SignMaterial1.materials[0].color = Color.green;
            }

            if (Answersign_3 == GetClickedObject(out RaycastHit hit_3))
            {
                //set the wrong answer to red color
                SignMaterial3.materials[0].color = Color.red;

                //set the correct answer to green color
                SignMaterial1.materials[0].color = Color.green;
            }

            if (Answersign_4 == GetClickedObject(out RaycastHit hit_4))
            {
                //set the wrong answer to red color
                SignMaterial4.materials[0].color = Color.red;

                //set the correct answer to green color
                SignMaterial1.materials[0].color = Color.green;
            }
        }

        if (Input.GetMouseButtonUp(0))
        {
            print("Mouse is off!");
        }
    }

    // This function returns the GameObject that is clicked by the mouse.
    GameObject GetClickedObject(out RaycastHit hit)
    {
        // Initialize the target GameObject as null.
        GameObject target = null;

        // Create a ray from the camera to the mouse position on the screen.
        var ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        // Cast a ray into the scene and check if it hits any object within a distance of 10 units.
        if (Physics.Raycast(ray.origin, ray.direction * 10, out hit))
        {
            // If the ray hits an object and the mouse is not over a UI element, set the target to the clicked object.
            if (!isPointerOverUIObject())
            {
                target = hit.collider.gameObject;
            }
        }

        // Return the target GameObject.
        return target;
    }

    // This function checks if the mouse pointer is over any UI element.
    private bool isPointerOverUIObject()
    {
        // Create a PointerEventData to represent the mouse pointer.
        PointerEventData ped = new PointerEventData(EventSystem.current);

        // Set the position of the pointer to the current mouse position.
        ped.position = new Vector2(Input.mousePosition.x, Input.mousePosition.y);

        // Create a list to store RaycastResults.
        List<RaycastResult> results = new List<RaycastResult>();

        // Use the EventSystem to perform a raycast into the scene and store the results in the 'results' list.
        EventSystem.current.RaycastAll(ped, results);

        // Return true if the list of results contains one or more elements
        return results.Count > 0;
    }

}

