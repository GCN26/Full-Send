using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MissionLoader : MonoBehaviour
{
    public static Mission selectedMission;
    public TextAsset missionFile,waveFile;
    public Scene missionScene;

    //Temp Stuff
    public TextMeshProUGUI missionName;
    public TextMeshProUGUI missionDifficulty;
    public TextMeshProUGUI missionSpeed;
    public TextMeshProUGUI missionScrap;
    public Image startPlanet;
    public Image endPlanet;


    [SerializeField] private FSSceneLoad sceneLoader;

    [System.Serializable]
    public class Missions
    {
        public Mission[] missions;
    }
    [System.Serializable]
    public class Waves
    {
        public Wave[] waves;
    }
    public static Missions mis;
    public static Waves wav;

    void Start()
    {
        missionFile = Resources.Load("MissionFile") as TextAsset;
        mis = JsonUtility.FromJson<Missions>(missionFile.text);
        for(int i = 0; i < mis.missions.Length; i++)
        {
            mis.missions[i].missionId = i;
        }

        waveFile = Resources.Load("WaveFile") as TextAsset;
        wav = JsonUtility.FromJson<Waves>(waveFile.text);
        for(int i = 0; i < wav.waves.Length; i++)
        {
            wav.waves[i].waveId = i;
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
        missionSpeed.text = "Reward Money: " + selectedMission.rewardMoney;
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
        sceneLoader.fsLoadScene("MissionScene");
    }
}

[System.Serializable]
public class Mission
{
    public string name;
    public int missionId;
    public int[] actions;
    public string startPlanetHex;
    public string endPlanetHex;
    public string difficulty;
    public int baseScrap;
    public int rewardMoney;

    public Mission(string name, int[] actions, string startPlanetHex, string endPlanetHex, string difficulty, int baseScrap, int rewardMoney)
    {
        this.name = name;
        this.actions = actions;
        this.startPlanetHex = startPlanetHex;
        this.endPlanetHex = endPlanetHex;
        this.difficulty = difficulty;
        this.baseScrap = baseScrap;
        this.rewardMoney = rewardMoney;
    }
}
[System.Serializable]
public class Wave
{
    public int waveId;
    public int[] enemySpawns;
    public int[] debrisSpawns;
    public int[] cometSpawns;
    public float timeMult;

    public Wave(int[] enemySpawns, int[] debrisSpawns, int[] cometSpawns, float timeMult)
    {
        this.enemySpawns = enemySpawns;
        this.debrisSpawns = debrisSpawns;
        this.cometSpawns = cometSpawns;
        this.timeMult = timeMult;
    }
}