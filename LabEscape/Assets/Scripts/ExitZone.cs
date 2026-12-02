using UnityEngine;

// Zona de saída atrás da porta. Precisa de um Collider com "Is Trigger" marcado.
public class ExitZone : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            GameManager.Instance.Win();   // o GameManager confere se tem 3/3 células
    }
}
