using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuScript : MonoBehaviour
{
    [SerializeField] private FSSceneLoad sceneLoader;
    [SerializeField] private GameObject logo, credits, options;
    public void StartGame()
    {
        GlobalBlackboard.newDeck();
        GlobalBlackboard.money = 5000;//TEMP
        GlobalBlackboard.seed = (int)System.DateTime.Now.Ticks;
        GlobalBlackboard.savedActiveStates.Clear();
        sceneLoader.fsLoadScene("MissionSelect");
    }
    public void toggleCredits()
    {
        credits.SetActive(!credits.activeSelf);
        options.SetActive(false);
    }
    public void toggleOptions()
    {
        credits.SetActive(false);
        options.SetActive(!options.activeSelf);
    }
}
