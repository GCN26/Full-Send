using UnityEngine;

public class TempMenuScript : MonoBehaviour
{
    public GameObject[] pauseObjects;
    public GameObject mainMenu;
    public PlayerMovement player;
    private bool mainMenuOpen;

    private void Start()
    {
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
}
