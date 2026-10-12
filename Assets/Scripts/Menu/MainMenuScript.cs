using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuScript : MonoBehaviour
{
    public void StartGame()
    {
        GlobalBlackboard.seed = (int)System.DateTime.Now.Ticks;
        SceneManager.LoadScene("MissionSelect");
    }
}
