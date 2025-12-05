using UnityEngine;

public class BulletComportamiento : MonoBehaviour
{
    // Configurables (ajustar en el inspector)
    public float horizontalSpeed = 5f;
    public float initialUpVelocity = 0f; // cambiado a 0 para que vaya al frente
    public float gravity = -20f;
    [Range(0f, 1f)] public float bounceFactor = 0.6f;
    public LayerMask groundLayer;
    public float lifetime = 6f;

    private Vector2 velocity;
    private float lifeTimer = 0f;
    private int direction = 1; // 1 = derecha, -1 = izquierda
    private float minBounceVelocity = 1f; // si vy después del rebote es menor, destruir

    // nuevo: Rigidbody2D si está presente en el prefab
    private Rigidbody2D rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // inicio: mueve hacia la dirección por defecto (derecha) con impulso vertical (ahora 0)
        velocity = new Vector2(horizontalSpeed * direction, initialUpVelocity);
        // si queremos ir estrictamente horizontal desde el inicio:
        velocity.y = 0f;

        rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            // usar físicas cuando existe Rigidbody2D
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.freezeRotation = true;
            rb.gravityScale = 0f; // manejamos gravedad manualmente sobre velocity para consistencia
            rb.linearVelocity = velocity;
        }

        // evitar colisión con el jugador
        Collider2D myCol = GetComponent<Collider2D>();
        PlayerController player = FindObjectOfType<PlayerController>();
        if (myCol != null && player != null)
        {
            foreach (var pc in player.GetComponentsInChildren<Collider2D>())
            {
                Physics2D.IgnoreCollision(myCol, pc, true);
            }
        }
    }
    // Update is called once per frame
    void Update()
    {
        float dt = Time.deltaTime;

        // aplicar gravedad a la velocidad
        velocity.y += gravity * dt;

        if (rb != null)
        {
            // si usamos Rigidbody2D, actualizar su velocity en vez de mover transform directamente
            rb.linearVelocity = velocity;
        }
        else
        {
            // fallback: movimiento por transform (puede provocar tunneling si speed es alto)
            Vector2 newPos = (Vector2)transform.position + velocity * dt;

            // comprobar colisión con suelo mediante raycast hacia abajo desde la posición siguiente
            RaycastHit2D hitDown = Physics2D.Raycast((Vector2)transform.position, Vector2.down, Mathf.Abs(velocity.y * dt) + 0.1f, groundLayer);
            if (hitDown.collider != null && velocity.y <= 0f)
            {
                // colocar justo encima del punto de contacto
                newPos.y = hitDown.point.y + 0.01f;
                // invertir y aplicar factor de rebote
                velocity.y = -velocity.y * bounceFactor;

                // si el rebote es muy pequeño, destruir bala (comportamiento tipo SMB1 cuando se apaga)
                if (Mathf.Abs(velocity.y) < minBounceVelocity)
                {
                    Destroy(gameObject);
                    return;
                }
            }

            // comprobar colisión horizontal (pared) y rebotar horizontalmente
            Vector2 dirHorizontal = new Vector2(Mathf.Sign(velocity.x), 0f);
            RaycastHit2D hitHoriz = Physics2D.Raycast((Vector2)transform.position, dirHorizontal, Mathf.Abs(velocity.x * dt) + 0.1f, groundLayer);
            if (hitHoriz.collider != null)
            {
                // invertir dirección horizontal
                velocity.x = -velocity.x;
                direction = (int)Mathf.Sign(velocity.x);
                // ajustar posición para no quedar dentro de la pared
                newPos.x = hitHoriz.point.x + 0.01f * Mathf.Sign(-velocity.x);
            }

            // aplicar nueva posición
            transform.position = newPos;
        }

        // vida y destrucción por tiempo
        lifeTimer += dt;
        if (lifeTimer >= lifetime)
        {
            Destroy(gameObject);
        }
    }

    // opción: llamar después de Instantiate para disparar hacia la izquierda o derecha
    public void SetDirection(int dir)
    {
        direction = dir >= 0 ? 1 : -1;
        velocity.x = horizontalSpeed * direction;
        velocity.y = 0f; // asegurar movimiento horizontal
        // opcionalmente voltear sprite
        Vector3 s = transform.localScale;
        s.x = Mathf.Abs(s.x) * direction;
        transform.localScale = s;

        if (rb != null)
            rb.linearVelocity = velocity;
    }
}
