using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class TwinStick8WayShooter : MonoBehaviour
{
    [Header("Hareket Ayarları")]
    public float moveSpeed = 5f;

    [Header("8 Yönlü Ateş Ayarları")]
    public GameObject bulletPrefab;
    public Transform fireOrigin;          // Boş bırakılırsa karakterin merkezi kullanılır
    public float fireOffset = 0.45f;      // Merminin karakterden çıkış mesafesi
    public float fireCooldown = 0.2f;
    public bool allowMouseFallback = true;
    public bool isSpreadShot = false;

    [Header("Ateş Sesi Ayarları")]
    public AudioSource shootAudioSource;
    public AudioClip shootSound;

    private Rigidbody2D rb;
    private Camera mainCam;
    private Vector2 moveInput;
    private float nextFireTime;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true; // Karakter asla dönmez
        mainCam = Camera.main;

        if (shootAudioSource == null)
        {
            shootAudioSource = GetComponent<AudioSource>();
        }
    }

    void Update()
    {
        // 1. Hareket (WASD)
        moveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;

        // 2. Ateş yönünü al (Önce yön tuşları, yoksa fare)
        Vector2 shootDir = GetEightWayShootDirection();

        if (shootDir != Vector2.zero && Time.time >= nextFireTime)
        {
            FireBullet(shootDir);
            nextFireTime = Time.time + fireCooldown;
        }
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + moveInput * moveSpeed * Time.fixedDeltaTime);
    }

    Vector2 GetEightWayShootDirection()
    {
        // Yön tuşları: Sağ/Sol/Yukarı/Aşağı (çaprazlarda otomatik 8 yön olur)
        float aimX = 0f;
        float aimY = 0f;

        if (Input.GetKey(KeyCode.RightArrow)) aimX += 1f;
        if (Input.GetKey(KeyCode.LeftArrow)) aimX -= 1f;
        if (Input.GetKey(KeyCode.UpArrow)) aimY += 1f;
        if (Input.GetKey(KeyCode.DownArrow)) aimY -= 1f;

        Vector2 keyDir = new Vector2(aimX, aimY);
        if (keyDir != Vector2.zero)
        {
            return keyDir.normalized;
        }

        // Yön tuşuna basılmıyorsa ve fare sol tık basılıysa fare yönünü 8 yöne yuvarla
        if (allowMouseFallback && Input.GetMouseButton(0) && mainCam != null)
        {
            Vector3 mouseWorld = mainCam.ScreenToWorldPoint(Input.mousePosition);
            Vector2 rawDir = (Vector2)mouseWorld - rb.position;
            if (rawDir.sqrMagnitude > 0.001f)
            {
                float angle = Mathf.Atan2(rawDir.y, rawDir.x) * Mathf.Rad2Deg;
                float snappedAngle = Mathf.Round(angle / 45f) * 45f;
                float rad = snappedAngle * Mathf.Deg2Rad;
                return new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)).normalized;
            }
        }

        return Vector2.zero;
    }

    void FireBullet(Vector2 direction)
    {
        if (bulletPrefab == null) return;

        // Ateş sesi çal
        if (shootAudioSource != null && shootSound != null)
        {
            shootAudioSource.PlayOneShot(shootSound);
        }

        if (isSpreadShot)
        {
            SpawnSingleBullet(direction);
            SpawnSingleBullet(RotateVector(direction, 15f));
            SpawnSingleBullet(RotateVector(direction, -15f));
        }
        else
        {
            SpawnSingleBullet(direction);
        }
    }

    void SpawnSingleBullet(Vector2 direction)
    {
        Vector3 originPos = fireOrigin != null ? fireOrigin.position : transform.position;
        Vector3 spawnPos = originPos + (Vector3)(direction.normalized * fireOffset);

        GameObject bulletObj = Instantiate(bulletPrefab, spawnPos, Quaternion.identity);
        Bullet bullet = bulletObj.GetComponent<Bullet>();
        if (bullet != null)
        {
            bullet.Initialize(direction);
        }
    }

    Vector2 RotateVector(Vector2 v, float degrees)
    {
        float rad = degrees * Mathf.Deg2Rad;
        float sin = Mathf.Sin(rad);
        float cos = Mathf.Cos(rad);
        return new Vector2(cos * v.x - sin * v.y, sin * v.x + cos * v.y).normalized;
    }
}