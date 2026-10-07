using System.Collections;
using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MissionManager : MonoBehaviour
{
    public Blackboard blackboard;
    [SerializeField]
    private int progress;
    public float missionTimeMultiplier = 1;

    //Indexes to keep track of spawns/triggers as mission progresses
    private int enemySpawnIndex;
    private int safeAreaIndex;
    private int debrisSpawnIndex;
    //Boolean to prevent multiple spawns on the same mission percent
    private bool spawnTrigger;

    public List<EnemyBaseClass> enemies;
    [SerializeField]
    private EnemySpawnIndicator enemyIndicator, debrisIndicator;
    //Temp - Change this eventually to always instantiate in center with different setups
    public Vector2[] enemySpawnPositions;
    public PrefabSpawnScript enemySpawnGroupN, enemySpawnGroupE, enemySpawnGroupS, enemySpawnGroupW;

    public DebrisScript debrisPrefab;

    public Mission currentMission;
    public bool missionActive;

    [SerializeField]
    private StartEndBackgrounds planetStart,planetEnd;

    //TEMP HUD STUFF - CHECK TO SEE IF NEEDED LATER
    public TextMeshProUGUI playerScrapDisplay;
    public TextMeshProUGUI missionNameDisplay;
    public TextMeshProUGUI playerTurretDisplay;
    public Slider missionProgressBar;


    public List<TurretBaseClass> turrets;

    private float prevTimeScale;
    [SerializeField]
    private GameObject safeAreaMenu;
    //TEMP
    public Button safeAreaCloseButton;

    void Start()
    {
        blackboard = GlobalBlackboard.blackboard;
        blackboard.reset();
        blackboard.playerObject = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerMovement>();
        loadMission(MissionLoader.selectedMission);
    }
    private void OnEnable()
    {
    }

    void Update()
    {
        if(missionActive) missionProgressFunc();
        turrets = blackboard.turrets;

        //Temp
        playerScrapDisplay.text = "Scrap: " + blackboard.playerScrap;
    }

    //Temporary - Gives mission 100 second timer and spawns enemies every 10 seconds
    private void missionProgressFunc()
    {
        blackboard.missionProgress += Time.deltaTime * .01f * missionTimeMultiplier;
        progress = Mathf.Min((int)(blackboard.missionProgress * 100),100);
        missionProgressBar.value = blackboard.missionProgress;

        bool safeAreaBounds = blackboard.safeAreaTriggers.Length > safeAreaIndex;
        bool enemySpawnBounds = blackboard.enemySpawnTriggers.Length > enemySpawnIndex;
        bool debrisSpawnBounds = blackboard.debrisSpawnTriggers.Length > debrisSpawnIndex;

        if (safeAreaBounds && blackboard.safeAreaTriggers[safeAreaIndex] == progress && !spawnTrigger)
        {
            spawnTrigger = true;
            openSafeAreaMenu();
            Debug.Log("Safe Area");
        }
        else if (enemySpawnBounds && blackboard.enemySpawnTriggers[enemySpawnIndex] == progress && !spawnTrigger)
        {
            spawnTrigger = true;
            enemySpawnIndex++;
            Debug.Log("Spawn Enemy");
            addEnemies();
        }
        else if (debrisSpawnBounds && blackboard.debrisSpawnTriggers[debrisSpawnIndex] == progress && !spawnTrigger)
        {
            spawnTrigger = true;
            debrisSpawnIndex++;
            Debug.Log("Spawn Debris");
            addDebris();
        }
        else
        {
            spawnTrigger = false;
        }
    }

    public void addEnemies()
    {
        StartCoroutine(enemySpawnCo(1));
    }
    public void addDebris()
    {
        int randomPos = Random.Range(-8, 8);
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
    IEnumerator enemySpawnCo(float warningTime)
    {
        int position = Random.Range(0, enemySpawnPositions.Length);
        float timer = 0;
        PrefabSpawnScript enemySpawnGroup = null;
        //Change to random and instantiate at center
        switch (position)
        {
                case 0: enemySpawnGroup = enemySpawnGroupN; break;
                case 1: enemySpawnGroup = enemySpawnGroupS; break;
                case 2: enemySpawnGroup = enemySpawnGroupW; break;
                case 3: enemySpawnGroup = enemySpawnGroupE; break;
        }

        EnemySpawnIndicator indicator = Instantiate(enemyIndicator, enemySpawnPositions[position], Quaternion.identity);
        indicator.timeToDelete = warningTime;
        while(timer < warningTime)
        {
            timer += Time.deltaTime;
            yield return null;
        }

        PrefabSpawnScript prefab = Instantiate(enemySpawnGroup, enemySpawnPositions[position], Quaternion.identity);
        foreach (EnemyBaseClass enemy in prefab.enemyList)
        {
            enemies.Add(enemy);
        }
        blackboard.enemies = enemies;
        yield break;
    }
    public void openSafeAreaMenu()
    {
        safeAreaCloseButton.Select();
        safeAreaIndex++;
        safeAreaMenu.SetActive(true);
        prevTimeScale = Time.timeScale;
        Time.timeScale = 0;
    }
    public void closeSafeAreaMenu()
    {
        safeAreaMenu.SetActive(false);
        Time.timeScale = prevTimeScale;
    }

    public void loadMission(Mission mission)
    {
        spawnTrigger = false;

        currentMission = mission;
        blackboard.reset();

        safeAreaIndex = 0;
        enemySpawnIndex = 0;
        blackboard.enemySpawnTriggers = currentMission.enemySpawns;
        System.Array.Sort(blackboard.enemySpawnTriggers);
        blackboard.safeAreaTriggers = currentMission.safePoints;
        System.Array.Sort(blackboard.safeAreaTriggers);
        blackboard.debrisSpawnTriggers = currentMission.debrisSpawns;
        System.Array.Sort(blackboard.debrisSpawnTriggers);
        blackboard.playerScrap = currentMission.baseScrap;

        missionTimeMultiplier = currentMission.timeMultiplier;
        if(ColorUtility.TryParseHtmlString(currentMission.startPlanetHex, out Color s))
        {
            planetStart.planetSprite.color = s;
        }
        if (ColorUtility.TryParseHtmlString(currentMission.endPlanetHex, out Color e))
        {
            planetEnd.planetSprite.color = e;
        }
        missionActive = true;
        missionNameDisplay.text = "Current Mission: " + currentMission.name;
    }
    //When player dies
    public void stopMission()
    {
        StartCoroutine(slowMission());
    }
    IEnumerator slowMission()
    {
        float timer = 1;
        prevTimeScale = Time.timeScale;
        while (timer > 0)
        {
            timer -= Time.unscaledDeltaTime;
            Time.timeScale = timer;
            yield return null;
        }
        timer = 0;
    }
    private void OnDestroy()
    {
        //should probably use prevTimeScale but I don't want to mess anything up with menus rn
        Time.timeScale = 1;
    }
}
