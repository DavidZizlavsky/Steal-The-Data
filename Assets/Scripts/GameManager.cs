using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{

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
            tutorialMenu.SetActive(false);
        }
        
    }

    public void OpenTutorial()
    {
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
