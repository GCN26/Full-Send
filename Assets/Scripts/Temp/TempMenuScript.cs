using UnityEngine;

public class TempMenuScript : MonoBehaviour
{
    public GameObject[] pauseObjects;
    public void pauseGame()
    {
        Time.timeScale = 0;
        foreach (GameObject go in pauseObjects)
        {
            go.SetActive(true);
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
