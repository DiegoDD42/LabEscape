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
    public UIManager ui;
    public AudioSource collectSound;   // fica aqui porque a célula é desativada ao ser coletada

    [Header("Derrota")]
    public float loseScreenDelay = 2f;   // tempo para a animação de morte tocar antes da tela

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

    void Start()
    {
        if (ui != null) ui.UpdateCells(CellsCollected, totalCells);   // HUD começa em 0/3
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    // Chamado pela EnergyCell quando o jogador a coleta.
    public void CollectCell()
    {
        if (IsGameOver) return;

        CellsCollected++;
        if (collectSound != null) collectSound.Play();
        if (ui != null) ui.UpdateCells(CellsCollected, totalCells);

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
        if (ui != null) ui.ShowWin();
    }

    // Chamado pelo PlayerHealth quando a vida chega a 0.
    public void Lose()
    {
        if (IsGameOver) return;

        EndGame();
        if (player != null) player.PlayDeath();

        // Espera a animação de morte antes de mostrar a tela de derrota
        Invoke(nameof(ShowLoseScreen), loseScreenDelay);
    }

    void ShowLoseScreen()
    {
        if (ui != null) ui.ShowLose();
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