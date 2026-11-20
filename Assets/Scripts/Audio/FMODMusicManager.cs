using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class FMODMusicManager : MonoBehaviour
{
    public static FMODMusicManager instance
    { get; private set; }
   // public float musicVol = 0.5f;
    public int enemyCount;

    private string musicVCAPath = "vca:/Music";
    private VCA musicVCA;
    
    public StudioEventEmitter eventEmitter;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Debug.LogWarning("Theres two FMOD Music managers");
        }
    }
    private void Start()
    {
        musicVCA = RuntimeManager.GetVCA(musicVCAPath);
    }

    public void Update()
    {
        enemyCount = GlobalBlackboard.blackboard.enemies.Count;
        //eventEmitter.EventInstance.setVolume(musicVol);
        musicVCA.setVolume(VolumeMaster.instance.getMusicVol());
        if (enemyCount > 0) eventEmitter.SetParameter("Volume", 1);
        else eventEmitter.SetParameter("Volume", 0);
    }
}
