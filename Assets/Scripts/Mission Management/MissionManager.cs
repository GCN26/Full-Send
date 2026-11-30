using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MissionManager : MonoBehaviour
{
    public Blackboard blackboard;
    [Header("Mission Variables")]
    [SerializeField] private int progress;
    public float missionTimeMultiplier = 1;

    public Mission currentMission;
    public Wave currentWave;


    [System.NonSerialized] public int waveIndex = 0;

    [System.NonSerialized] public bool missionActive;
    [System.NonSerialized] public float waveProgress;
    [System.NonSerialized] public int waveProgInt;

    public bool blockSpawn;

    //Indexes to keep track of spawns/triggers as mission progresses
    [System.NonSerialized] private int enemySpawnIndex;
    [System.NonSerialized] private int debrisSpawnIndex;
    [System.NonSerialized] private int cometSpawnIndex;

    [System.NonSerialized] public float planetProgress;
    private int totalWaves;

    [SerializeField]
    private StartEndBackgrounds planetStart, planetEnd;

    [Header("Enemies & Hazards")]
    public List<EnemyBaseClass> enemies;
    [SerializeField] private EnemySpawnIndicator enemyIndicator, debrisIndicator;
    //Temp - Change this eventually to always instantiate in center with different setups\

    public PrefabSpawnScript enemySpawn;
    //Change to be per faction;
    [SerializeField] private PrefabSpawnScript[] enemySpawns;
    [SerializeField] private PrefabSpawnScript[] enemySpawnsAT, enemySpawnsS, enemySpawnsWS;

    public DebrisScript debrisPrefab;
    public DebrisScript cometPrefab;

    //TEMP HUD STUFF - CHECK TO SEE IF NEEDED LATER
    [Header("HUD Stuff")]
    public TextMeshProUGUI playerScrapDisplay;
    public TextMeshProUGUI missionNameDisplay;
    public TextMeshProUGUI playerTurretDisplay;
    public TextMeshProUGUI playerMoneyDisplay;
    public TextMeshProUGUI waveProgressDisplay;

    public GameObject nextWaveButton;
    [SerializeField] private TextMeshProUGUI nextMissionText;

    [Header("Turrets")]
    public List<TurretBaseClass> turrets;

    [Header("Menu Stuff")]
    [SerializeField] private GameObject safeAreaMenu;
    //TEMP
    [SerializeField] private Button safeAreaCloseButton;

    //Result Screen Stuff
    [SerializeField] private GameObject resultsMenu;
    [SerializeField] private TextMeshProUGUI progressBox, killsBox, buildBox, scrapBox, statusBox;
    //TEMP
    [SerializeField] private Button resultsButtonFocus;

    [SerializeField] private ScreenTransition screenTrans;
    [SerializeField] private FSSceneLoad sceneLoader;
    private bool triggerSetResults = false;

    public List<GlobalBlackboard.ShipCard> shipCards;
    public GlobalBlackboard.ShipCard selectedShipCard;

    public Sprite[] planets;

    [SerializeField]
    private TempLaunchScript launchButton;

    void Start()
    {
        blackboard = GlobalBlackboard.blackboard;
        blackboard.reset();
        blackboard.playerObject = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerMovement>();
        loadMission(MissionLoader.selectedMission);

        switch (currentMission.faction) {
            case 0: //AirTillery
                enemySpawns = enemySpawnsAT;
                planetEnd.planetSprite.sprite = planets[1];
                break;
            case 1: //Swarm
                enemySpawns = enemySpawnsS;
                planetEnd.planetSprite.sprite = planets[2];
                break;
            case 2: //Watt Supply
                enemySpawns = enemySpawnsWS;
                planetEnd.planetSprite.sprite = planets[3];
                break;
            default: break;
        }

        if(GlobalBlackboard.lastFaction != 0) planetStart.planetSprite.sprite = planets[GlobalBlackboard.lastFaction+1];


        shipCards = GlobalBlackboard.shipDeck;
    }
    private void OnEnable()
    {
    }

    void Update()
    {
        if(missionActive) missionProgressFuncWaveVer();
        turrets = blackboard.turrets;

        //Temp
        playerScrapDisplay.text = "Scrap: " + blackboard.playerScrap;
        playerMoneyDisplay.text = "Money: " + GlobalBlackboard.money;
    }

    public void startNextWave()
    {
        missionActive = true;
        nextWaveButton.SetActive(false);
        totalWaves = currentMission.actions.Length;

        waveProgress = 0;
        waveProgInt = 0;
        enemySpawnIndex = 0;
        debrisSpawnIndex = 0;
        cometSpawnIndex = 0;
        Debug.Log("Wave #" + waveIndex.ToString());
        if (currentMission.actions[waveIndex] != -1)
        {
            if(currentMission.actions[waveIndex+1] != -1) nextMissionText.text = "Wave Complete!";
            else nextMissionText.text = "Wave Complete! Safe Area Ahead!";
            currentWave = MissionLoader.wav.waves[currentMission.actions[waveIndex]];
            missionTimeMultiplier = currentWave.timeMult;
            missionActive = true;
        }
        else
        {
            //Safe Area
            Debug.Log("SafeArea");
            currentWave = MissionLoader.wav.waves[6];
            missionActive = false;
            openSafeAreaMenu();
        }
        waveIndex++;
    }
    private void missionProgressFuncWaveVer()
    {
        waveProgressDisplay.text = "Wave #" + waveIndex + " - " + waveProgInt + "%";
        waveProgress += Time.deltaTime * .01f * missionTimeMultiplier;

        waveProgress = Mathf.Min(1, waveProgress);


        waveProgInt = (int)(waveProgress * 100);
        progress = Mathf.RoundToInt(((float)waveIndex) / (float)totalWaves*100);
        if (waveIndex == 1)
        {
            planetProgress = Mathf.Min(50, waveProgress*100);
        }
        else if (waveIndex == totalWaves)
        {
            planetProgress = Mathf.Max(50, waveProgress * 100);
        }

        if (waveProgInt < 100)
        {
        }
        else
        {
            if (blackboard.enemies.Count == 0)
            {
                if(waveIndex != totalWaves) nextWaveButton.SetActive(true);
                else
                {
                    GlobalBlackboard.lastFaction = currentMission.faction;
                    stopMission("Delivery Successful");
                }
                    Debug.Log("Wave Ended");
            }
        }

        if (currentWave.enemySpawns.Length > 0 && enemySpawnIndex < currentWave.enemySpawns.Length && currentWave.enemySpawns[enemySpawnIndex] == waveProgInt && !blockSpawn)
        {
            blockSpawn = true;
            Debug.Log("Spawn Enemy");
            addEnemies();
            enemySpawnIndex++;
        }
        else if (currentWave.debrisSpawns.Length > 0 && debrisSpawnIndex < currentWave.debrisSpawns.Length && currentWave.debrisSpawns[debrisSpawnIndex] == waveProgInt && !blockSpawn)
        {
            blockSpawn = true;
            debrisSpawnIndex++;
            Debug.Log("Spawn Debris");
            addDebris();
        }
        else if (currentWave.cometSpawns.Length > 0 && cometSpawnIndex < currentWave.cometSpawns.Length && currentWave.cometSpawns[cometSpawnIndex] == waveProgInt && !blockSpawn)
        {
            blockSpawn = true;
            cometSpawnIndex++;
            Debug.Log("Spawn Comet");
            addComet();
        }
        else
        {
            blockSpawn = false;
        }
    }

    public void addEnemies()
    {
        StartCoroutine(enemySpawnCo(1));
    }
    public void addDebris()
    {
        int randomPos = Random.Range(-5, 5);
        int sign = 1;
        if (randomPos != 0)
        {
            sign = randomPos / Mathf.Abs(randomPos);
        }

        float randomAngle = Random.Range(80, 100);
        //randomAngle *= -sign;

        EnemySpawnIndicator indicator = Instantiate(debrisIndicator, new Vector3(11.5f, randomPos,0), Quaternion.identity);

        DebrisScript deb = Instantiate(debrisPrefab,new Vector3(50,randomPos,0), Quaternion.identity);
        blackboard.checkForDebris();
        deb.launchDebris(10, 90);
    }
    public void addComet()
    {
        int randomPos = Random.Range(-5, 5);
        int sign = 1;
        if (randomPos != 0)
        {
            sign = randomPos / Mathf.Abs(randomPos);
        }

        float randomAngle = Random.Range(80, 100);
        //randomAngle *= -sign;

        EnemySpawnIndicator indicator = Instantiate(debrisIndicator, new Vector3(11.5f, randomPos, 0), Quaternion.identity);

        DebrisScript deb = Instantiate(cometPrefab, new Vector3(50, randomPos, 0), Quaternion.identity);
        blackboard.checkForDebris();
        deb.launchDebris(10, 90);
    }
    IEnumerator enemySpawnCo(float warningTime)
    {
        int position = 0;

        if (currentWave.enemyPrefabs[enemySpawnIndex] == -1) position = Random.Range(0, enemySpawns.Length);
        else position = currentWave.enemyPrefabs[enemySpawnIndex];

            float timer = 0;

        if (position > enemySpawns.Length - 1) position = 0; //Fallback for if a wave is loaded for the wrong faction.
        PrefabSpawnScript enemySpawnGroup = enemySpawns[position];


        EnemySpawnIndicator indicator = Instantiate(enemyIndicator, Vector3.zero,Quaternion.identity);
        indicator.timeToDelete = warningTime;
        while(timer < warningTime)
        {
            timer += Time.deltaTime;
            yield return null;
        }

        PrefabSpawnScript prefab = Instantiate(enemySpawnGroup, Vector3.zero, Quaternion.identity);
        foreach (EnemyBaseClass enemy in prefab.enemyList)
        {
            enemies.Add(enemy);
        }
        blackboard.enemies = enemies;
        yield break;
    }
    public void openSafeAreaMenu()
    {
        blackboard.playerObject.switchToAttackMode(new InputAction.CallbackContext());

        //safeAreaCloseButton.Select();
        //safeAreaIndex++;
        //safeAreaMenu.SetActive(true);
        screenTrans.gameObject.SetActive(true);
        //prevTimeScale = Time.timeScale;
        //Time.timeScale = 0;
    }
    public void closeSafeAreaMenu()
    {
        screenTrans.gameObject.SetActive(true);
        //safeAreaMenu.SetActive(false);
        startNextWave();
        //Time.timeScale = prevTimeScale;
    }
    public void safeAreaFunc(bool b)
    {
        safeAreaMenu.SetActive(b);
        launchButton.gameObject.SetActive(b);
    }

    public void loadMission(Mission mission)
    {
        currentMission = mission;
        blackboard.reset();

        enemySpawnIndex = 0;
        debrisSpawnIndex = 0;
        //System.Array.Sort(blackboard.enemySpawnTriggers);
       // System.Array.Sort(blackboard.safeAreaTriggers);
        //System.Array.Sort(blackboard.debrisSpawnTriggers);
        blackboard.playerScrap = currentMission.baseScrap;

        //if(ColorUtility.TryParseHtmlString(currentMission.startPlanetHex, out Color s))
        //{
        //    planetStart.planetSprite.color = s;
        //}
        //if (ColorUtility.TryParseHtmlString(currentMission.endPlanetHex, out Color e))
        //{
        //    planetEnd.planetSprite.color = e;
        //}
        missionNameDisplay.text = "Current Mission: " + currentMission.name;
        //startNextWave();
    }

    //The following functions all deal with player death and mission ending. 
    public void stopMission(string status)
    {
        GlobalBlackboard.cleanShips();
        StartCoroutine(slowMission(status));
    }
    IEnumerator slowMission(string status)
    {
        float timer = 1;
        while (timer > 0)
        {
            if (Time.timeScale - Time.unscaledDeltaTime <= 0 && !triggerSetResults)
            {
                triggerSetResults = true;
                setResults(status);
            }
            timer -= Time.unscaledDeltaTime;
            Time.timeScale = Mathf.Max(0,timer);
            
            yield return null;
        }
    }
    private void OnDestroy()
    {
        Time.timeScale = 1;
    }

    public void setResults(string status)
    {
        resultsMenu.SetActive(true);
        //add money visuals
        progressBox.text = "Progress: " + progress.ToString() +"%";
        scrapBox.text = "Scrap Spent: " + (blackboard.scrapSpent *-1).ToString();
        buildBox.text = "Turrets Placed: "+blackboard.builds.ToString();
        killsBox.text = "Enemies Killed: "+blackboard.kills.ToString();
        statusBox.text = "Status: " + status;
        if(status == "Delivery Successful")
        {
            GlobalBlackboard.money += currentMission.rewardMoney;
            GlobalBlackboard.savedActiveStates[GlobalBlackboard.savedId] = true;
        }
    }
    private int getGraded(string status)
    {
        int grade = 0;


        if (status == "Destroyed") grade *= -1;
        return grade;
    }
    public void restartMission()
    {
        GlobalBlackboard.cleanShips();
        sceneLoader.fsLoadScene("MissionScene");
    }
    public void quitToMenu()
    {
        GlobalBlackboard.cleanShips();
        Random.InitState(GlobalBlackboard.seed);
        sceneLoader.fsLoadScene("MissionSelect");
    }
}
