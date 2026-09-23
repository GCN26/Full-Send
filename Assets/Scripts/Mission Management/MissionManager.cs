using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MissionManager : MonoBehaviour
{
    public Blackboard blackboard;
    [SerializeField]
    private int progress;
    private int enemySpawnNumber;
    private int safeAreaNumber;
    private bool spawnTrigger;
    public GameObject[] enemies;
    public GameObject enemySpawnGroup;
    public Vector2[] enemySpawnPositions;

    public Mission currentMission;

    public bool missionActive;

    public TextMeshProUGUI missionNameDisplay;
    public TextMeshProUGUI playerScrapDisplay;
    public Slider missionProgressBar;

    public TurretBaseClass[] turrets;

    void Start()
    {
        blackboard = GlobalBlackboard.blackboard;
        blackboard.reset();
        blackboard.checkForEnemies();

        spawnTrigger = false;
        blackboard.playerObject = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerMovement>();
        blackboard.safeAreaTriggers = new float[] { 0.3f,0.6f};
        //Move scripts eventually
        blackboard.playerScrap = 1000;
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
        progress = Mathf.Min((int)(blackboard.missionProgress * 100),1);
        missionProgressBar.value = blackboard.missionProgress;

        if ((int)(blackboard.safeAreaTriggers[safeAreaNumber]*100) == progress && !spawnTrigger)
        {
            spawnTrigger = true;
            safeAreaNumber++;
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
        Instantiate(enemySpawnGroup, enemySpawnPositions[Random.Range(0,enemySpawnPositions.Length)],Quaternion.identity);
        blackboard.checkForEnemies();
        enemies = blackboard.enemies;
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
}
