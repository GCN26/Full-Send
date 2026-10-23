using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuScript : MonoBehaviour
{
    [SerializeField] private FSSceneLoad sceneLoader;
    public void StartGame()
    {
        GlobalBlackboard.newDeck();
        GlobalBlackboard.money = 5000;//TEMP
        GlobalBlackboard.seed = (int)System.DateTime.Now.Ticks;
        GlobalBlackboard.savedActiveStates.Clear();
        sceneLoader.fsLoadScene("MissionSelect");
    }
}
