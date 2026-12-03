using UnityEngine;

// Zona logo depois da porta entre salas. Precisa de um Collider com "Is Trigger" marcado.
// Quando o jogador entra, avisa o GameManager que ele chegou na sala seguinte.
public class RoomEntry : MonoBehaviour
{
    public int roomIndex = 1;   // 0 = Sala 1, 1 = Sala 2...

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            GameManager.Instance.EnterRoom(roomIndex);
    }
}
