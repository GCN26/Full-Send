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
    public string difficulty;
    public int baseScrap;
    public int rewardMoney;
    public int faction;

    public Mission(string name, int[] actions, string difficulty, int baseScrap, int rewardMoney, int faction)
    {
        this.name = name;
        this.actions = actions;
        this.difficulty = difficulty;
        this.baseScrap = baseScrap;
        this.rewardMoney = rewardMoney;
        this.faction = faction;
    }
}
[System.Serializable]
public class Wave
{
    public int waveId;
    public int[] enemySpawns;
    public int[] enemyPrefabs;
    public int[] debrisSpawns;
    public int[] cometSpawns;
    public float timeMult;

    public Wave(int[] enemySpawns, int[] enemyPrefabs, int[] debrisSpawns, int[] cometSpawns, float timeMult)
    {
        this.enemySpawns = enemySpawns;
        this.enemyPrefabs = enemyPrefabs;
        this.debrisSpawns = debrisSpawns;
        this.cometSpawns = cometSpawns;
        this.timeMult = timeMult;
    }
}