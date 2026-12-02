using UnityEngine;

// Porta de saída. O GameManager chama Open() quando todas as células são coletadas.
// O Animator da porta precisa de um parâmetro Trigger chamado "Open".
public class ExitDoor : MonoBehaviour
{
    public Animator animator;
    public Collider doorCollider;          // collider que bloqueia a passagem
    public float disableColliderDelay = 0.5f; // espera a porta abrir um pouco antes de liberar
    public AudioSource openSound;          // opcional

    public bool IsOpen { get; private set; }

    public void Open()
    {
        Debug.Log("ExitDoor.Open() chamado");
        if (IsOpen) return;
        IsOpen = true;

        if (animator != null) animator.SetTrigger("Open");
        if (openSound != null) openSound.Play();

        // A animação move a malha, mas não move o collider: por isso o desligamos.
        Invoke(nameof(DisableCollider), disableColliderDelay);
    }

    void DisableCollider()
    {
        if (doorCollider != null) doorCollider.enabled = false;
    }
}