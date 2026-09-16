using UnityEngine;

public class MissionManager : MonoBehaviour
{
    public Blackboard blackboard = new();
    [SerializeField]
    private int progress;
    private int safeAreaNumber;
    private bool spawnTrigger;
    public GameObject[] enemies;
    public GameObject enemySpawnGroup;
    public Vector2[] enemySpawnPositions;

    void Start()
    {
        blackboard.playerObject = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerMovement>();
        blackboard.safeAreaTriggers = new float[] { 0.3f,0.6f};
        safeAreaNumber = 0;
    }

    void Update()
    {
        missionProgressFunc();
    }

    //Temporary - Gives mission 100 second timer and spawns enemies every 10 seconds
    private void missionProgressFunc()
    {
        blackboard.missionProgress += Time.deltaTime * .01f;
        progress = (int)(blackboard.missionProgress * 100);

        if ((int)(blackboard.safeAreaTriggers[safeAreaNumber]*100) == progress && !spawnTrigger)
        {
            spawnTrigger = true;
            safeAreaNumber++;
            Debug.Log("Safe Area");
        }
        else if (progress != 0 && progress != 100 && progress % 10 == 0 && !spawnTrigger)
        {
            spawnTrigger = true;
            Debug.Log("Spawn Enemy");
            addEnemies();
        }
        else if (progress % 10 != 0)
        {
            spawnTrigger = false;
        }
    }

    public void addEnemies()
    {
        Instantiate(enemySpawnGroup, enemySpawnPositions[Random.Range(0,enemySpawnPositions.Length)],Quaternion.identity);
        blackboard.addEnemiesToArray();
        enemies = blackboard.enemies;
    }
}
