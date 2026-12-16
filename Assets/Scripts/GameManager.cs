using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{

    public GameObject mainMenu;
    public GameObject tutorialMenu;
    public InputActionReference pauseMenuAction;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if(pauseMenuAction.action.WasPressedThisFrame())
        {
            mainMenu.SetActive(true);
            tutorialMenu.SetActive(false);
        }
        
    }

    public void OpenTutorial()
    {
        mainMenu.SetActive(false);
        tutorialMenu.SetActive(true);
    }

    public void StartGame()
    {
        SceneManager.LoadScene(1);
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
