using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuScript : MonoBehaviour
{
    [SerializeField] private FSSceneLoad sceneLoader;
    public void StartGame()
    {
        GlobalBlackboard.seed = (int)System.DateTime.Now.Ticks;
        sceneLoader.fsLoadScene("MissionSelect");
    }
}
