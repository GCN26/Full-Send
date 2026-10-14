using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MissionLoader : MonoBehaviour
{
    public static Mission selectedMission;
    public TextAsset file;
    public Scene missionScene;

    //Temp Stuff
    public TextMeshProUGUI missionName;
    public TextMeshProUGUI missionDifficulty;
    public TextMeshProUGUI missionSpeed;
    public TextMeshProUGUI missionScrap;
    public Image startPlanet;
    public Image endPlanet;

    [System.Serializable]
    public class Missions
    {
        public Mission[] missions;
    }
    public Missions mis;
    void Start()
    {
<<<<<<< Updated upstream
        file = Resources.Load("TestMissionFile") as TextAsset;
        mis = JsonUtility.FromJson<Missions>(file.text);
=======
        missionFile = Resources.Load("MissionFile") as TextAsset;
        mis = JsonUtility.FromJson<Missions>(missionFile.text);
>>>>>>> Stashed changes
        for(int i = 0; i < mis.missions.Length; i++)
        {
            mis.missions[i].missionId = i;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void selectMission(int missionIndex)
    {
        selectedMission = mis.missions[missionIndex];

        missionName.text = selectedMission.name;
        missionDifficulty.text = "Difficulty: " + selectedMission.difficulty;
        missionSpeed.text = "Mission Speed: " + selectedMission.timeMultiplier;
        missionScrap.text = "Intial Scrap #: " + selectedMission.baseScrap;
        if (ColorUtility.TryParseHtmlString(selectedMission.startPlanetHex, out Color s))
        {
            startPlanet.color = s;
        }
        if (ColorUtility.TryParseHtmlString(selectedMission.endPlanetHex, out Color e))
        {
            endPlanet.color = e;
        }
    }
    public void startMission()
    {
        //Resets seed to system clock seed
        Random.InitState((int)System.DateTime.Now.Ticks);

        if (selectedMission == null) selectMission(0);
        SceneManager.LoadScene("MissionScene");
    }
}

[System.Serializable]
public class Mission
{
    public string name;
    public int missionId;
    public int[] enemySpawns;
    public int[] safePoints;
    public float timeMultiplier;
    public string startPlanetHex;
    public string endPlanetHex;
    public string difficulty;
    public int baseScrap;
    public int[] debrisSpawns;

    public Mission(string name, int[] enemySpawns, int[] safePoints, float timeMultiplier, string startPlanetHex, string endPlanetHex, string difficulty, int baseScrap)
    {
        this.name = name;
        this.enemySpawns = enemySpawns;
        this.safePoints = safePoints;
        this.timeMultiplier = timeMultiplier;
        this.startPlanetHex = startPlanetHex;
        this.endPlanetHex = endPlanetHex;
        this.difficulty = difficulty;
        this.baseScrap = baseScrap;
    }
}