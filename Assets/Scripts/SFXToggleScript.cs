using UnityEngine;
using UnityEngine.UI;

public class ConectSFXButton : MonoBehaviour
{
    void Start()
    {
        Toggle botao = GetComponent<Toggle>();

        if (AudioManager.instance != null)
        {
            botao.onValueChanged.RemoveAllListeners();
            botao.onValueChanged.AddListener(AudioManager.instance.ButtonSFXPressed);
        }        
    }
}

