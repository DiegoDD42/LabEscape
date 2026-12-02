using UnityEngine;
using UnityEngine.UI;
using TMPro;

// HUD (células e vida) e telas de vitória/derrota da fase.
public class UIManager : MonoBehaviour
{
    [Header("HUD")]
    public TMP_Text cellsText;     // ex.: "Células: 0/3"
    public Slider healthBar;       // barra de vida

    [Header("Telas finais")]
    public GameObject winPanel;
    public GameObject losePanel;

    void Awake()
    {
        // Garante que as telas finais começam escondidas
        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);
    }

    public void UpdateCells(int collected, int total)
    {
        cellsText.text = "Células: " + collected + "/" + total;
    }

    public void UpdateHealth(int current, int max)
    {
        healthBar.maxValue = max;
        healthBar.value = current;
    }

    public void ShowWin()
    {
        winPanel.SetActive(true);
    }

    public void ShowLose()
    {
        losePanel.SetActive(true);
    }
}
