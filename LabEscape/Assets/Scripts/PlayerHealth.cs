using UnityEngine;

// Vida do jogador. Quando chega a 0, avisa o GameManager (derrota).
public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 3;
    public float invulnerableTime = 1f;   // tempo sem levar dano após ser atingido
    public AudioSource damageSound;       // efeito sonoro de dano
    public UIManager ui;                  // para atualizar a barra de vida

    public int CurrentHealth { get; private set; }

    float lastDamageTime = -999f;

    void Awake()
    {
        CurrentHealth = maxHealth;
    }

    void Start()
    {
        if (ui != null) ui.UpdateHealth(CurrentHealth, maxHealth);   // barra começa cheia
    }

    public void TakeDamage(int amount)
    {
        if (CurrentHealth <= 0) return;                                              // já perdeu
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return; // partida acabou
        if (Time.time - lastDamageTime < invulnerableTime) return;                  // ainda invulnerável

        lastDamageTime = Time.time;
        CurrentHealth = Mathf.Max(CurrentHealth - amount, 0);

        if (damageSound != null) damageSound.Play();
        if (ui != null) ui.UpdateHealth(CurrentHealth, maxHealth);

        if (CurrentHealth == 0 && GameManager.Instance != null)
            GameManager.Instance.Lose();
    }
}