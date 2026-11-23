using UnityEngine;
using UnityEngine.SceneManagement;

public class FSSceneLoad : MonoBehaviour
{
    public GameObject screen;
    public void fsLoadScene(string sceneName)
    {
        screen.SetActive(true);
        GlobalBlackboard.cleanShips();
        AsyncOperation loadingOperation = SceneManager.LoadSceneAsync(sceneName);
    }
}
