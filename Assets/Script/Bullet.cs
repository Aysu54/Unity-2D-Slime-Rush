using UnityEngine;



[RequireComponent(typeof(Rigidbody2D))]
public class Bullet : MonoBehaviour
{
    [Header("Mermi Ayarları")]
    public float speed = 12f;
    public int damage = 1;
    public float lifeTime = 2.5f;

    private Rigidbody2D rb;
    private Vector2 moveDirection = Vector2.right;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
    }

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    public void Initialize(Vector2 direction)
    {
        if (direction.sqrMagnitude > 0.001f)
        {
            moveDirection = direction.normalized;
        }

        // Merminin görselini hareket yönüne çevir (oyuncu objesinden bağımsız)
        float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        if (rb != null)
        {
            rb.linearVelocity = moveDirection * speed;
        }
    }

    void FixedUpdate()
    {
        // Bazı Unity sürümlerinde veya özel durumlarda hızın korunmasını sağlar
        if (rb != null && rb.linearVelocity.sqrMagnitude < 0.01f)
        {
            rb.linearVelocity = moveDirection * speed;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        HandleHit(other.gameObject);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        HandleHit(collision.gameObject);
    }

    void HandleHit(GameObject hitObject)
    {
        // Kendi oyuncuna veya başka mermilere çarpmayı yok say
        if (hitObject.CompareTag("Player") || hitObject.GetComponent<Bullet>() != null)
            return;

        if (hitObject.CompareTag("Enemy"))
        {
            Health enemyHealth = hitObject.GetComponent<Health>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
            }

            Destroy(gameObject);
            return;
        }

        // Duvar veya engel varsa (Enemy değilse ama katı bir engelse) mermiyi yok et
        if (!hitObject.isStatic)
        {
            Destroy(gameObject);
        }
    }
}