using UnityEngine;

// Célula de energia coletável. Precisa de um Collider com "Is Trigger" marcado.
public class EnergyCell : MonoBehaviour
{
    public float rotateSpeed = 90f;   // giro só para chamar atenção

    bool collected = false;

    void Update()
    {
        transform.Rotate(0f, rotateSpeed * Time.deltaTime, 0f, Space.World);
    }

    void OnTriggerEnter(Collider other)
    {
        if (collected) return;                      // impede contar duas vezes
        if (!other.CompareTag("Player")) return;    // só o jogador coleta

        collected = true;
        GameManager.Instance.CollectCell();
        gameObject.SetActive(false);                // some da cena na hora
    }
}
