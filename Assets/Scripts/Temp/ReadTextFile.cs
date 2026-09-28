using UnityEngine;

public class ReadTextFile : MonoBehaviour
{
    public TextAsset file;
    [System.Serializable]
    public class Mission
    {
        public string name;
        public float[] enemySpawns;
        public float[] safePoints;
        public float timeMultiplier;
    }
    [System.Serializable]
    public class Missions
    {
        public Mission[] missions;
    }
    public Missions mis;
    void Start()
    {
        file = Resources.Load("TestMissionFile") as TextAsset;
        mis = JsonUtility.FromJson<Missions>(file.text);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
