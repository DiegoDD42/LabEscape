using UnityEngine;

// Câmera em terceira pessoa com ângulo fixo que segue o jogador suavemente.
public class CameraFollow : MonoBehaviour
{
    public Transform target;                           // arraste o Player aqui
    public Vector3 offset = new Vector3(0f, 6f, -7f);  // posição relativa ao jogador
    public float smooth = 8f;

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desired = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, desired, smooth * Time.deltaTime);
        transform.LookAt(target.position + Vector3.up * 1f);
    }
}
