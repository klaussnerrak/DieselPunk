using UnityEngine;
using UnityEngine.UI;

public class ConectSlider : MonoBehaviour
{
    void Start()
    {
        Slider slider = GetComponent<Slider>();
        if (AudioManager.instance != null)
        { 
            slider.onValueChanged.RemoveAllListeners();
            slider.onValueChanged.AddListener(AudioManager.instance.VolumeChange);
        }
    }
}
