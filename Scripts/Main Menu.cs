using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public Button Indoor;
    public Button Outdoor;
    public Button Quiz;
    public Button Exit;

    // Start is called before the first frame update
    void Start()
    {
        Outdoor.onClick.AddListener(loadOutdoor);
        Indoor.onClick.AddListener(loadIndoor);
        Quiz.onClick.AddListener(loadQuiz);
        Exit.onClick.AddListener(loadExit);
    }

    void loadOutdoor()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1); // Load Outdoor scene
    }

    void loadIndoor()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 2); // Load Indoor scene
    }

    void loadQuiz()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 3); // Load Quiz scene
    }

    void loadExit()
    {
        Application.Quit(); // Exit the App
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
