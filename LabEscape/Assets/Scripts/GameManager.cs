using UnityEngine;
using UnityEngine.SceneManagement;

// Controla o estado da partida: células coletadas, vitória, derrota e reinício.
// Existe um GameManager por cena de fase. NÃO usa DontDestroyOnLoad:
// ao recarregar a cena, tudo é criado de novo e volta ao estado inicial.
public class GameManager : MonoBehaviour
{
    // Acesso global: GameManager.Instance.CollectCell(), etc.
    public static GameManager Instance { get; private set; }

    [Header("Regras")]
    public int totalCells = 3;

    [Header("Referências")]
    public PlayerController player;
    public ExitDoor exitDoor;
    public AudioSource collectSound;   // fica aqui porque a célula é desativada ao ser coletada

    [Header("Cenas")]
    public string menuSceneName = "Menu";

    public int CellsCollected { get; private set; }
    public bool IsGameOver { get; private set; }

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;      // garante que o tempo volte ao normal após reiniciar
        CellsCollected = 0;
        IsGameOver = false;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void Update()
    {
        // TESTE: enquanto a UI não existe, aperte R para reiniciar após vitória/derrota.
        if (IsGameOver && Input.GetKeyDown(KeyCode.R))
            Restart();
    }

    // Chamado pela EnergyCell quando o jogador a coleta.
    public void CollectCell()
    {
        if (IsGameOver) return;

        CellsCollected++;
        if (collectSound != null) collectSound.Play();
        Debug.Log("Células: " + CellsCollected + "/" + totalCells);
        // PESSOA 4: atualizar o HUD aqui, ex.: ui.UpdateCells(CellsCollected, totalCells);

        if (CellsCollected >= totalCells && exitDoor != null)
        {
            exitDoor.Open();
        }
    }

    // Chamado pela ExitZone quando o jogador entra na saída.
    public void Win()
    {
        if (IsGameOver) return;
        if (CellsCollected < totalCells) return;   // só vence com todas as células

        EndGame();
        Debug.Log("VITÓRIA!");
        // PESSOA 4: mostrar tela de vitória, ex.: ui.ShowWin();
    }

    // Chamado pelo PlayerHealth quando a vida chega a 0.
    public void Lose()
    {
        if (IsGameOver) return;

        EndGame();
        Debug.Log("DERROTA!");
        // PESSOA 4: mostrar tela de derrota, ex.: ui.ShowLose();
    }

    void EndGame()
    {
        IsGameOver = true;
        if (player != null) player.SetCanMove(false);
    }

    // Botão "Tentar de novo": recarrega a fase atual.
    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Botão "Menu".
    public void GoToMenu()
    {
        SceneManager.LoadScene(menuSceneName);
    }
}
