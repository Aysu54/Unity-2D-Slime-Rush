using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyFollowAndDamage : MonoBehaviour
{
    [Header("Hareket Ayarları")]
    public float moveSpeed = 2.5f;
    public Transform target;

    [Header("Temas Hasarı")]
    public int contactDamage = 1;
    public float damageCooldown = 1f;

    [Header("Slime Yürüyüş Sesi")]
    public AudioSource moveAudioSource;
    public AudioClip moveSound;
    public float moveSoundInterval = 0.6f; // Her adım/zıplama sesi arası süre

    private Rigidbody2D rb;
    private float nextDamageTime;
    private float moveSoundTimer = 0f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        if (moveAudioSource == null)
        {
            moveAudioSource = GetComponent<AudioSource>();
        }
    }

    void Start()
    {
        if (target == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                target = playerObj.transform;
            }
        }
    }

    void FixedUpdate()
    {
        if (target == null)
        {
            Debug.LogWarning("Slime hedef (Player) bulamıyor!");
            return;
        }

        Vector2 direction = ((Vector2)target.position - rb.position).normalized;
        rb.MovePosition(rb.position + direction * moveSpeed * Time.fixedDeltaTime);

        // Slime hareket ederken yürüyüş sesi çal
        moveSoundTimer -= Time.fixedDeltaTime;
        if (moveSoundTimer <= 0f)
        {
            if (moveAudioSource == null)
            {
                Debug.LogError("Slime üzerinde Audio Source eksik!");
            }
            else if (moveSound == null)
            {
                Debug.LogError("EnemyFollowAndDamage içinde Move Sound kutusu boş!");
            }
            else
            {
                moveAudioSource.PlayOneShot(moveSound);
                Debug.Log("Slime ses çaldı: " + moveSound.name);
            }

            moveSoundTimer = moveSoundInterval;
        }
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        TryDealDamage(collision.gameObject);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        TryDealDamage(other.gameObject);
    }

    void TryDealDamage(GameObject hitObject)
    {
        if (Time.time < nextDamageTime) return;

        if (!hitObject.CompareTag("Player")) return;

        Health playerHealth = hitObject.GetComponent<Health>();
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(contactDamage);
            nextDamageTime = Time.time + damageCooldown;
        }
    }
}