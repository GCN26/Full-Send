using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;

public class MissionManager : MonoBehaviour
{
    public Blackboard blackboard;
    [SerializeField]
    private int progress;
    private int enemySpawnNumber;
    private int safeAreaNumber;
    private bool spawnTrigger;

    public List<EnemyBaseClass> enemies;
    public PrefabSpawnScript enemySpawnGroup;
    public EnemySpawnIndicator enemyIndicator;
    public Vector2[] enemySpawnPositions;

    public Mission currentMission;

    public bool missionActive;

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

        spawnTrigger = false;
        blackboard.playerObject = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerMovement>();
        blackboard.safeAreaTriggers = new float[] { 0.3f,0.6f};
        //Move scripts eventually
        blackboard.playerScrap = 10000;
        safeAreaNumber = 0;
        enemySpawnNumber = 0;
    }
    private void OnEnable()
    {
    }

    void Update()
    {
        if(missionActive) missionProgressFunc();
        turrets = blackboard.turrets;
    }

    //Temporary - Gives mission 100 second timer and spawns enemies every 10 seconds
    private void missionProgressFunc()
    {
        blackboard.missionProgress += Time.deltaTime * .01f;
        progress = Mathf.Min((int)(blackboard.missionProgress * 100),100);
        missionProgressBar.value = blackboard.missionProgress;

        if ((int)(blackboard.safeAreaTriggers[safeAreaNumber]*100) == progress && !spawnTrigger)
        {
            spawnTrigger = true;
            openSafeAreaMenu();
            Debug.Log("Safe Area");
        }
        else if ((int)(blackboard.enemySpawnTriggers[enemySpawnNumber]*100) == progress && !spawnTrigger)
        {
            spawnTrigger = true;
            enemySpawnNumber++;
            Debug.Log("Spawn Enemy");
            addEnemies();
        }
        else if((int)blackboard.enemySpawnTriggers[enemySpawnNumber] * 100 != progress && (int)(blackboard.safeAreaTriggers[safeAreaNumber] * 100) != progress)
        {
            spawnTrigger = false;
        }
    }

    public void addEnemies()
    {
        StartCoroutine(enemySpawnCo(1));
    }
    IEnumerator enemySpawnCo(float warningTime)
    {
        int position = Random.Range(0, enemySpawnPositions.Length);
        float timer = 0;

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
    public void changeMission()
    {
        spawnTrigger = false;
        missionActive = true;
        blackboard.missionProgress = 0;
        safeAreaNumber = 0;
        enemySpawnNumber = 0;
        blackboard.enemySpawnTriggers = currentMission.enemyPercents;
        blackboard.safeAreaTriggers = currentMission.safeAreaPercents;

        //Temp
        missionNameDisplay.text = "Current Mission: " + currentMission.missionName;
    }

    public void openSafeAreaMenu()
    {
        safeAreaCloseButton.Select();
        safeAreaNumber++;
        safeAreaMenu.SetActive(true);
        prevTimeScale = Time.timeScale;
        Time.timeScale = 0;
    }
    public void closeSafeAreaMenu()
    {
        safeAreaMenu.SetActive(false);
        Time.timeScale = prevTimeScale;
    }
}
