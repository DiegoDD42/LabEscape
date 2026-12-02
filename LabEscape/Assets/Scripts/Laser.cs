using UnityEngine;

// Laser: dispara um Raycast para frente, desenha o feixe com LineRenderer
// até o primeiro objeto atingido e causa dano se atingir o jogador.
// Como o Raycast para no primeiro collider, uma caixa na frente BLOQUEIA o laser.
[RequireComponent(typeof(LineRenderer))]
public class Laser : MonoBehaviour
{
    public float maxDistance = 20f;
    public int damage = 1;
    public Transform origin;            // ponto de saída do feixe (se vazio, usa este objeto)
    public LayerMask hitLayers = ~0;    // por padrão, atinge tudo

    LineRenderer line;

    void Awake()
    {
        line = GetComponent<LineRenderer>();
        line.positionCount = 2;
        line.useWorldSpace = true;
        if (origin == null) origin = transform;
    }

    void Update()
    {
        Vector3 start = origin.position;
        Vector3 dir = origin.forward;          // seta azul (eixo Z) do objeto
        Vector3 end = start + dir * maxDistance;

        // Ignora triggers (ex.: células de energia) para elas não bloquearem o feixe
        if (Physics.Raycast(start, dir, out RaycastHit hit, maxDistance, hitLayers, QueryTriggerInteraction.Ignore))
        {
            end = hit.point; // o feixe termina no que atingiu: parede, caixa ou jogador

            PlayerHealth player = hit.collider.GetComponentInParent<PlayerHealth>();
            if (player != null)
                player.TakeDamage(damage);
        }

        line.SetPosition(0, start);
        line.SetPosition(1, end);
    }

    // Mostra o alcance do laser na Scene view (só no Editor)
    void OnDrawGizmosSelected()
    {
        Transform o = origin != null ? origin : transform;
        Gizmos.color = Color.red;
        Gizmos.DrawLine(o.position, o.position + o.forward * maxDistance);
    }
}
