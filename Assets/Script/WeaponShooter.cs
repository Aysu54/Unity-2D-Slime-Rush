using UnityEngine;

public class WeaponShooter : MonoBehaviour
{
    [Header("Mermi ve Çıkış Ayarları")]
    public GameObject bulletPrefab;       // Bullet.cs ekli mermi prefab'ı (ZORUNLU)
    public Transform firePoint;           // Boş bırakılabilir
    public float fireOffset = 0.5f;       // Merminin karakterden çıkış mesafesi

    [Header("Atış Hızı")]
    public float fireInterval = 0.2f;     // İki mermi arası bekleme süresi
    public bool snapTo8Directions = true; // 8 yöne kilitleme

    private float nextFireTime;
    private Camera mainCam;

    void Awake()
    {
        mainCam = Camera.main;
        if (mainCam == null)
        {
            Debug.LogWarning("WeaponShooter: Sahnede 'MainCamera' tag'ine sahip kamera bulunamadı!");
        }
    }

    void Update()
    {
        if (Time.time < nextFireTime) return;

        Vector2 shootDir = GetShootDirection();
        if (shootDir != Vector2.zero)
        {
            Fire(shootDir);
            nextFireTime = Time.time + fireInterval;
        }
    }

    private Vector2 GetShootDirection()
    {
        // 1. Önce Yön Tuşlarını kontrol et (Çayır Kralı tarzı)
        float x = 0f;
        float y = 0f;
        if (Input.GetKey(KeyCode.RightArrow)) x += 1f;
        if (Input.GetKey(KeyCode.LeftArrow)) x -= 1f;
        if (Input.GetKey(KeyCode.UpArrow)) y += 1f;
        if (Input.GetKey(KeyCode.DownArrow)) y -= 1f;

        Vector2 keyDir = new Vector2(x, y);
        if (keyDir != Vector2.zero)
        {
            return keyDir.normalized;
        }

        // 2. Yön tuşuna basılmıyorsa Sol Fare Tuşunu kontrol et
        if (Input.GetMouseButton(0) && mainCam != null)
        {
            Vector3 mouseScreen = Input.mousePosition;
            // Kamera orthographic ise z mesafesini ayarla
            mouseScreen.z = Mathf.Abs(mainCam.transform.position.z - transform.position.z);

            Vector3 mouseWorld = mainCam.ScreenToWorldPoint(mouseScreen);
            Vector2 rawDir = (Vector2)mouseWorld - (Vector2)transform.position;

            if (rawDir.sqrMagnitude < 0.0001f)
                return Vector2.right;

            if (!snapTo8Directions)
                return rawDir.normalized;

            float angle = Mathf.Atan2(rawDir.y, rawDir.x) * Mathf.Rad2Deg;
            float snappedAngle = Mathf.Round(angle / 45f) * 45f;
            float rad = snappedAngle * Mathf.Deg2Rad;

            return new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)).normalized;
        }

        return Vector2.zero;
    }

    private void Fire(Vector2 direction)
    {
        if (bulletPrefab == null)
        {
            Debug.LogWarning("WeaponShooter: 'Bullet Prefab' alanı boş! Mermi prefab'ını sürükle.");
            return;
        }

        Vector3 basePos = firePoint != null ? firePoint.position : transform.position;
        Vector3 spawnPos = basePos + (Vector3)(direction.normalized * fireOffset);

        GameObject bulletObj = Instantiate(bulletPrefab, spawnPos, Quaternion.identity);

        Bullet bullet = bulletObj.GetComponent<Bullet>();
        if (bullet != null)
        {
            bullet.Initialize(direction);
        }
        else
        {
            Rigidbody2D bulletRb = bulletObj.GetComponent<Rigidbody2D>();
            if (bulletRb != null)
            {
                bulletRb.linearVelocity = direction * 12f;
            }
        }
    }
}