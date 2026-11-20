using UnityEngine;

public class VolumeMaster : MonoBehaviour
{
    public static VolumeMaster instance;
    public float volMaster, volSFX, volMusic;
    private void Start()
    {
        if(instance == null)
        {
            instance = this;
        }
        if (PlayerPrefs.HasKey("volMaster")) volMaster = PlayerPrefs.GetFloat("volMaster");
        else
        {
            volMaster = 1f;
            saveMasterVol(volMaster);
        }

        if (PlayerPrefs.HasKey("volSFX")) volSFX = PlayerPrefs.GetFloat("volSFX");
        else
        {
            volSFX = 0.5f;
            saveSFXVol(volSFX);
        }

        if (PlayerPrefs.HasKey("volMusic")) volMusic = PlayerPrefs.GetFloat("volMusic");
        else
        {
            volMusic = 0.5f;
            saveMusicVol(volMusic);
        }
    }
    private void OnDestroy()
    {
        saveAllVolumes();
    }
    public float getMusicVol()
    {
        return volMusic * volMaster;
    }
    public float getSFXVol()
    {
        return volSFX * volMaster;
    }

    public void saveMasterVol(float vol)
    {
        volMaster = vol;
        PlayerPrefs.SetFloat("volMaster", vol);
        PlayerPrefs.Save();
    }
    public void saveSFXVol(float vol)
    {
        volSFX = vol;
        PlayerPrefs.SetFloat("volSFX", vol);
        PlayerPrefs.Save();
    }
    public void saveMusicVol(float vol)
    {
        volMusic = vol;
        PlayerPrefs.SetFloat("volMusic", vol);
        PlayerPrefs.Save();
    }
    public void saveAllVolumes()
    {
        saveMasterVol(volMaster);
        saveSFXVol(volSFX);
        saveMusicVol(volMusic);
    }
}
