using UnityEngine;
using UnityEngine.UI;

public class VolumeControl : MonoBehaviour
{
    public Slider slider;

    void Start(){
        //load saved, default = 1
        float savedVolume = PlayerPrefs.GetFloat("Volume", 1f);

        slider.value = savedVolume;
        AudioListener.volume = savedVolume;
    }

    public void SetVolume(float value){
        AudioListener.volume = value;

        //saving
        PlayerPrefs.SetFloat("Volume", value);
        PlayerPrefs.Save(); // optional but safe
    }
}