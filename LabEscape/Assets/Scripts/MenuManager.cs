using UnityEngine;
using UnityEngine.SceneManagement;

// Botões da cena de Menu.
public class MenuManager : MonoBehaviour
{
    public string gameSceneName = "Fase";   // nome exato da cena da fase

    void Awake()
    {
        Time.timeScale = 1f;
    }

    // Botão "Jogar"
    public void Play()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    // Botão "Sair" (só funciona na build; no Editor aparece a mensagem no Console)
    public void Quit()
    {
        Debug.Log("Sair do jogo");
        Application.Quit();
    }
}
