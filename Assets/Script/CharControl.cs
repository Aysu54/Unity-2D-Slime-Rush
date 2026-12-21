using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Animator))]
public class CharControl : MonoBehaviour
{
    [Header("Hareket Ayarları")]
    public float moveSpeed = 5f;

    [Header("Harita Sınırları")]
    public float minX = -8f;
    public float maxX = 8f;
    public float minY = -4.5f;
    public float maxY = 4.5f;

    [Header("Animasyon Ayarları")]
    public string walkParamName = "isWalk";

    [Header("Ateş Ayarları")]
    public Transform firePoint;
    public GameObject bulletPrefab;
    public float fireCooldown = 0.2f;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private Vector2 moveInput;
    private float nextFireTime;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

        rb.gravityScale = 0f;
        rb.freezeRotation = true; // Karakterin çarpışmalarda dönmesini tamamen kilitler
    }

    void Update()
    {
        // WASD / Yön tuşları ile hareket girdisi al
        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");
        moveInput.Normalize();

        // Walk / Idle animasyon geçişi
        bool isWalking = moveInput.sqrMagnitude > 0.001f;
        animator.SetBool(walkParamName, isWalking);

        // Walk animasyonu sola baktığı için sağa gidişte flipX aktif, sola gidişte pasif
        if (moveInput.x > 0.01f)
        {
            spriteRenderer.flipX = true;
        }
        else if (moveInput.x < -0.01f)
        {
            spriteRenderer.flipX = false;
        }

        // Ateş etme
        if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireCooldown;
        }
    }

    void FixedUpdate()
    {
        // Rotasyona dokunmadan sınırlı pozisyon güncellemesi
        Vector2 targetPos = rb.position + moveInput * moveSpeed * Time.fixedDeltaTime;
        targetPos.x = Mathf.Clamp(targetPos.x, minX, maxX);
        targetPos.y = Mathf.Clamp(targetPos.y, minY, maxY);

        rb.MovePosition(targetPos);
    }

    void Shoot()
    {
        if (bulletPrefab == null || firePoint == null) return;
        Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
    }
}