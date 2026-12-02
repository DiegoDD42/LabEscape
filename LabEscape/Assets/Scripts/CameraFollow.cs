using UnityEngine;

// Câmera em terceira pessoa controlada pelo mouse, que orbita o jogador
// e se aproxima automaticamente quando uma parede fica entre ela e o jogador.
public class CameraFollow : MonoBehaviour
{
    [Header("Alvo")]
    public Transform target;              // arraste o Player aqui
    public float targetHeight = 1.5f;     // altura do ponto que a câmera olha (cabeça do robô)

    [Header("Mouse")]
    public float mouseSensitivity = 3f;
    public float minPitch = -20f;         // limite olhando para cima
    public float maxPitch = 70f;          // limite olhando para baixo
    public bool invertY = false;

    [Header("Distância")]
    public float distance = 6f;           // distância normal até o jogador
    public float minDistance = 0.8f;      // o mais perto que a câmera chega

    [Header("Colisão com paredes")]
    public LayerMask collisionLayers = ~0; // camadas que bloqueiam a câmera (tire a camada Player)
    public float cameraRadius = 0.25f;    // "tamanho" da câmera no teste de colisão
    public float wallPadding = 0.1f;      // folga para não encostar na parede
    public float returnSpeed = 5f;        // velocidade para voltar à distância normal

    float yaw;
    float pitch = 25f;
    float currentDistance;

    void Start()
    {
        if (target != null) yaw = target.eulerAngles.y;   // começa atrás do jogador
        currentDistance = distance;
        LockCursor(true);
    }

    void LateUpdate()
    {
        if (target == null) return;

        // 1) Mouse gira a câmera; na vitória/derrota libera o cursor para clicar nos botões
        bool gameOver = GameManager.Instance != null && GameManager.Instance.IsGameOver;
        if (gameOver)
        {
            LockCursor(false);
        }
        else
        {
            yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
            pitch += invertY ? mouseY : -mouseY;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }

        // 2) Calcula para onde a câmera quer ir
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 pivot = target.position + Vector3.up * targetHeight;
        Vector3 direction = rotation * Vector3.back;   // para trás do ponto de mira

        // 3) Colisão: lança uma esfera do jogador até a câmera; se bater numa parede, aproxima
        float wantedDistance = distance;
        if (Physics.SphereCast(pivot, cameraRadius, direction, out RaycastHit hit, distance,
                               collisionLayers, QueryTriggerInteraction.Ignore))
        {
            wantedDistance = Mathf.Max(hit.distance - wallPadding, minDistance);
        }

        // Aproxima na hora (para nunca atravessar a parede) e se afasta suavemente
        if (wantedDistance < currentDistance)
            currentDistance = wantedDistance;
        else
            currentDistance = Mathf.Lerp(currentDistance, wantedDistance, returnSpeed * Time.deltaTime);

        // 4) Posiciona e orienta a câmera
        transform.position = pivot + direction * currentDistance;
        transform.rotation = rotation;
    }

    void LockCursor(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }

    // Ao sair da cena (ex.: voltar ao menu), devolve o cursor
    void OnDestroy()
    {
        LockCursor(false);
    }
}