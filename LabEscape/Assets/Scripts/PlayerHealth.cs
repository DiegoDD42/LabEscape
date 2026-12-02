using UnityEngine;

// Vida do jogador. Quando chega a 0, avisa o GameManager (derrota).
public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 3;
    public float invulnerableTime = 1f;   // tempo sem levar dano após ser atingido
    public AudioSource damageSound;       // efeito sonoro de dano

    public int CurrentHealth { get; private set; }

    float lastDamageTime = -999f;

    void Awake()
    {
        CurrentHealth = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        if (CurrentHealth <= 0) return;                                            // já perdeu
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return; // partida acabou
        if (Time.time - lastDamageTime < invulnerableTime) return;                // ainda invulnerável

        lastDamageTime = Time.time;
        CurrentHealth = Mathf.Max(CurrentHealth - amount, 0);

        if (damageSound != null) damageSound.Play();
        Debug.Log("Vida: " + CurrentHealth);
        // PESSOA 4: atualizar a barra de vida aqui, ex.: ui.UpdateHealth(CurrentHealth, maxHealth);

        if (CurrentHealth == 0 && GameManager.Instance != null)
            GameManager.Instance.Lose();
    }
}
