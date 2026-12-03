using UnityEngine;
using UnityEngine.UI;

// Coloque em cada botão: ao clicar, toca o som de clique pelo MusicPlayer,
// que continua existindo mesmo quando o botão troca de cena.
[RequireComponent(typeof(Button))]
public class ButtonClickSound : MonoBehaviour
{
    void Awake()
    {
        GetComponent<Button>().onClick.AddListener(MusicPlayer.PlayClick);
    }
}
