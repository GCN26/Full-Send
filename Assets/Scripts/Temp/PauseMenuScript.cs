using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenuScript : MonoBehaviour
{
    public GameObject[] pauseObjects;

    public PlayerMovement player;
    private PlayerInputMaps inputs;
    [SerializeField] private GameObject options;

    [SerializeField] private FSSceneLoad sceneLoader;

    private void Start()
    {
        //PLAYER INPUT
        if(player != null)player.inputs.Menu.Pause.performed += pauseGame;
        else
        {
            inputs = new();
            inputs.Enable();
            inputs.Menu.Pause.performed += pauseGame;
        }
    }
    private void OnDisable()
    {
        if(player == null) inputs.Disable();
        options.SetActive(false);
    }
    public void pauseGame(InputAction.CallbackContext action)
    {
        if (Time.timeScale != 0)
        {
            Time.timeScale = 0;
            foreach (GameObject go in pauseObjects)
            {
                go.SetActive(true);
            }
        }
        else
        {
            resumeGame();
        }
    }
    public void resumeGame()
    {
        options.SetActive(false);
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
    public void goToMissionSelect()
    {
        Time.timeScale = 1;
        sceneLoader.fsLoadScene("MissionSelect");
    }
    public void toggleOptions()
    {
        options.SetActive(!options.activeSelf);
    }
}
