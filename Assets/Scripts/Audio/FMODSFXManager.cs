using FMODUnity;
using UnityEngine;
using FMOD.Studio;

public class FMODSFXManager : MonoBehaviour
{
    public static FMODSFXManager instance
    {
        get; private set;
    }
    //public float sfxVol = 0.5f;

    private string sfxVCAPath = "vca:/SFX";
    private VCA sfxVCA; 
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Debug.LogWarning("Theres two FMOD SFX managers");
        }
    }
    private void Start()
    {
        sfxVCA = RuntimeManager.GetVCA(sfxVCAPath);
    }
    public void Update()
    {
        sfxVCA.setVolume(VolumeMaster.instance.getSFXVol());
    }
    public void PlayOneShot(EventReference sound, Vector3 position)
    {
        //Removing position for now for testing.
        RuntimeManager.PlayOneShot(sound, new Vector3(0,-1.5f,-10));
    }
}
