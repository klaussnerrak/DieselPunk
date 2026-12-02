using UnityEngine;
using UnityEngine.UI;

public class ConectSlider : MonoBehaviour
{
    void Start()
    {
        Slider slider = GetComponent<Slider>();
        if (AudioManager.instance != null)
        { 
            slider.value = AudioManager.instance.volume;

            slider.onValueChanged.RemoveAllListeners();
            slider.onValueChanged.AddListener(AudioManager.instance.VolumeChange);
        }
    }
}
