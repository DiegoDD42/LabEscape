using UnityEngine;

// Controle do robô: movimento relativo à câmera, pulo, gravidade,
// animação e empurrar caixas com Rigidbody.
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movimento")]
    public float moveSpeed = 5f;
    public float rotationSpeed = 720f;   // graus por segundo
    public float jumpHeight = 1.2f;
    public float gravity = -20f;

    [Header("Empurrar caixas")]
    public float pushForce = 40f;        // ajuste no Inspector até ficar bom

    [Header("Referências")]
    public Animator animator;            // Animator do modelo (filho)
    public Transform cameraTransform;    // se vazio, usa a Main Camera

    CharacterController controller;
    float verticalVelocity;
    bool canMove = true;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    void Update()
    {
        // 1) Ler o teclado (WASD / setas)
        Vector3 input = Vector3.zero;
        if (canMove)
            input = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical"));
        input = Vector3.ClampMagnitude(input, 1f);

        // 2) Converter para a direção da câmera (frente = para onde a câmera olha)
        Vector3 forward = cameraTransform.forward; forward.y = 0f; forward.Normalize();
        Vector3 right = cameraTransform.right;     right.y = 0f;   right.Normalize();
        Vector3 move = forward * input.z + right * input.x;

        // 3) Girar o robô para a direção do movimento
        if (move.sqrMagnitude > 0.01f)
        {
            Quaternion target = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, target, rotationSpeed * Time.deltaTime);
        }

        // 4) Gravidade e pulo
        bool grounded = controller.isGrounded;
        if (grounded && verticalVelocity < 0f)
            verticalVelocity = -2f; // mantém o robô "colado" no chão

        if (canMove && grounded && Input.GetButtonDown("Jump"))
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);

        verticalVelocity += gravity * Time.deltaTime;

        // 5) Mover
        Vector3 velocity = move * moveSpeed + Vector3.up * verticalVelocity;
        controller.Move(velocity * Time.deltaTime);
        // Bateu a cabeça no teto: começa a cair na hora
        if ((controller.collisionFlags & CollisionFlags.Above) != 0 && verticalVelocity > 0f)
            verticalVelocity = 0f;

        // 6) Animação
        if (animator != null)
        {
            animator.SetFloat("Speed", move.magnitude);
            animator.SetBool("Grounded", controller.isGrounded);
        }
    }

    // Chamado pelo CharacterController quando encosta em algum collider.
    // Se for um objeto com Rigidbody (a caixa), aplica força para empurrá-lo.
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody rb = hit.collider.attachedRigidbody;
        if (rb == null || rb.isKinematic) return;
        if (hit.moveDirection.y < -0.3f) return; // está em cima da caixa: não empurra

        Vector3 pushDir = new Vector3(hit.moveDirection.x, 0f, hit.moveDirection.z);
        rb.AddForce(pushDir * pushForce, ForceMode.Force);
    }

    // O GameManager chama isto para travar o jogador na vitória/derrota.
    public void SetCanMove(bool value)
    {
        canMove = value;
    }
}