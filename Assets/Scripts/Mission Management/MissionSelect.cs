using UnityEngine;

public class MissionSelect : MonoBehaviour
{
    [SerializeField]
    private MissionManager missionManager;

    //Make a text file
    private static float[] enemyPercentsA = { 0.1f, 0.2f, 0.3f, 0.4f, 0.6f, 0.7f, 0.8f, 0.85f, 0.9f };
    private static float[] enemyPercentsB = { 0.1f, 0.15f, 0.2f, 0.25f, 0.4f, 0.45f, 0.5f, 0.55f, 0.7f, 0.75f, 0.8f, 0.85f, 0.9f };
    private static float[] enemyPercentsC = { 0.1f, 0.15f, 0.2f, 0.25f, 0.4f, 0.45f, 0.5f, 0.55f, 0.7f, 0.75f, 0.8f, 0.85f, 0.9f };

    private static float[] safeAreaPercentsA = { 0.5f, 1f };
    private static float[] safeAreaPercentsB = { 0.3f, 0.6f,1f };
    private static float[] safeAreaPercentsC = { 1f };

    private static float[] emptyFloatArr = new float[0];

    public Mission missionA = new("Mission A", enemyPercentsA, safeAreaPercentsA);
    public Mission missionB = new("Mission B", enemyPercentsB, safeAreaPercentsB);
    public Mission missionC = new("Mission C",enemyPercentsC, safeAreaPercentsC);

    public void selectMission(int index)
    {
        switch (index)
        {
            case 0: missionManager.currentMission = missionA; break;
            case 1: missionManager.currentMission = missionB; break;
            case 2: missionManager.currentMission = missionC; break;
        }
        missionManager.changeMission();
    }
}

public class Mission
{
    public string missionName;
    public float[] enemyPercents;
    public float[] safeAreaPercents;

    public Mission(string name, float[] enemyPercents, float[] safeAreaPercents)
    {
        this.missionName = name;
        this.enemyPercents = enemyPercents;
        this.safeAreaPercents = safeAreaPercents;
    }
}