using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class VolumeSlider : MonoBehaviour
{
    public Slider volumeSlider;
    public enum VolumeType
    {
        Master,
        SFX,
        Music
    }
    public VolumeType volumeType;
    public TextMeshProUGUI volumeVal;

    private void Start()
    {
        switch (volumeType)
        {
            case VolumeType.Master: volumeSlider.value = VolumeMaster.instance.volMaster; break;
            case VolumeType.SFX: volumeSlider.value = VolumeMaster.instance.volSFX; break;
            case VolumeType.Music: volumeSlider.value = VolumeMaster.instance.volMusic; break;
        }
        changeSliderVal(volumeSlider.value);
    }
    public void changeSliderVal(float vol)
    {
        switch (volumeType)
        {
            case VolumeType.Master: VolumeMaster.instance.saveMasterVol(vol); break;
            case VolumeType.SFX: VolumeMaster.instance.saveSFXVol(vol);break;
            case VolumeType.Music: VolumeMaster.instance.saveMusicVol(vol); break;
        }
        volumeVal.text = Mathf.RoundToInt(vol * 100).ToString();
    }
}
