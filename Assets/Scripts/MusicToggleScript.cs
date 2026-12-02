using UnityEngine;
using UnityEngine.UI;

public class ConectMusicButton : MonoBehaviour
{
    void Start()
    {
        Toggle botao = GetComponent<Toggle>();

        if (AudioManager.instance != null)
        {
            if (AudioManager.instance.playActive)
            {
                botao.isOn = true;
            }else
            {
                botao.isOn = false;
            }
            botao.onValueChanged.RemoveAllListeners();
            botao.onValueChanged.AddListener(AudioManager.instance.ButtonMusicPressed);
        }        
    }
}

