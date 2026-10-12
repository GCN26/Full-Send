using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TempMenuScript : MonoBehaviour
{
    //NOTE - Move to mission manager
    public GameObject[] pauseObjects;
    public GameObject mainMenu;
    public PlayerMovement player;
    private bool mainMenuOpen;

    [SerializeField]
    private Button startButton;
    [SerializeField]
    private Button resumeButton;

    private void Start()
    {
        if(startButton != null)startButton.Select();
        //Time.timeScale = 0;
        //mainMenuOpen = true;
    }
    public void startGame()
    {
        mainMenu.SetActive(false);
        mainMenuOpen = false;
        Time.timeScale = 1;
    }
    public void pauseGame()
    {
        if (!mainMenuOpen)
        {
            Time.timeScale = 0;
            foreach (GameObject go in pauseObjects)
            {
                go.SetActive(true);
            }
            resumeButton.Select();
        }
        }
    public void resumeGame()
    {
        foreach (GameObject go in pauseObjects)
        {
            go.SetActive(false);
        }
        Time.timeScale = 1;
    }
    public void quitGame()
    {
        Application.Quit();
    }
    public void goToMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("MainMenu");
    }
}
