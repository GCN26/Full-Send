using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TempMenuScript : MonoBehaviour
{
    //NOTE - Move to mission manager
    public GameObject[] pauseObjects;
    public GameObject mainMenu;
    public PlayerMovement player;

    [SerializeField]
    private Button startButton;
    [SerializeField]
    private Button resumeButton;

    [SerializeField] private FSSceneLoad sceneLoader;

    private void Start()
    {
        if(startButton != null)startButton.Select();

        //PLAYER INPUT
        if(player != null)player.inputs.Menu.Pause.performed += pauseGame;
    }
    public void startGame()
    {
        mainMenu.SetActive(false);
        Time.timeScale = 1;
    }
    public void pauseGame(InputAction.CallbackContext action)
    {
        if (Time.timeScale != 0)
        {
            //SceneManager.LoadScene("MissionSelect");
            Time.timeScale = 0;
            foreach (GameObject go in pauseObjects)
            {
                go.SetActive(true);
            }
            resumeButton.Select();
        }
        else
        {
            resumeGame();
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
        sceneLoader.fsLoadScene("MainMenu");
    }
}
