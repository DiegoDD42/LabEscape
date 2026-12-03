using UnityEngine;
using UnityEngine.SceneManagement;

// Controla o estado da partida: salas, células coletadas, vitória, derrota e reinício.
// Cada sala tem sua própria meta de células e sua própria porta.
// Ao entrar na sala seguinte, a contagem de células recomeça do zero.
// NÃO usa DontDestroyOnLoad: ao recarregar a cena, tudo volta ao estado inicial.
public class GameManager : MonoBehaviour
{
    // Dados de uma sala, editáveis no Inspector
    [System.Serializable]
    public class Room
    {
        public string name = "Sala";
        public int cellsRequired = 2;   // células necessárias nesta sala
        public ExitDoor door;           // porta que abre ao completar esta sala
    }

    // Acesso global: GameManager.Instance.CollectCell(), etc.
    public static GameManager Instance { get; private set; }

    [Header("Salas (em ordem: Sala 1, Sala 2...)")]
    public Room[] rooms;

    [Header("Referências")]
    public PlayerController player;
    public UIManager ui;
    public AudioSource collectSound;   // fica aqui porque a célula é desativada ao ser coletada

    [Header("Derrota")]
    public float loseScreenDelay = 2f;   // tempo para a animação de morte tocar antes da tela

    [Header("Cenas")]
    public string menuSceneName = "Menu";

    public int CurrentRoom { get; private set; }
    public int CellsCollected { get; private set; }
    public bool IsGameOver { get; private set; }

    // Meta de células da sala atual
    int CellsRequired => rooms[CurrentRoom].cellsRequired;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;      // garante que o tempo volte ao normal após reiniciar
        CurrentRoom = 0;
        CellsCollected = 0;
        IsGameOver = false;
    }

    void Start()
    {
        UpdateHUD();   // HUD começa em 0/meta da Sala 1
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
        UpdateHUD();

        // Completou a sala atual: abre a porta dela
        if (CellsCollected >= CellsRequired && rooms[CurrentRoom].door != null)
        {
            rooms[CurrentRoom].door.Open();
        }
    }

    // Chamado pelo RoomEntry quando o jogador passa pela porta e entra na sala seguinte.
    public void EnterRoom(int roomIndex)
    {
        if (IsGameOver) return;
        if (roomIndex <= CurrentRoom) return;       // só avança: voltar não reseta a contagem
        if (roomIndex >= rooms.Length) return;      // índice inválido

        CurrentRoom = roomIndex;
        CellsCollected = 0;                         // contagem recomeça na sala nova
        UpdateHUD();
    }

    // Chamado pela ExitZone quando o jogador entra na saída.
    public void Win()
    {
        if (IsGameOver) return;
        if (CurrentRoom != rooms.Length - 1) return;   // precisa estar na última sala
        if (CellsCollected < CellsRequired) return;    // e ter coletado as células dela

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

    void UpdateHUD()
    {
        if (ui != null) ui.UpdateCells(CellsCollected, CellsRequired);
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