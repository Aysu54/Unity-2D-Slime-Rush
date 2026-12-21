using UnityEngine;

public class PowerUpPickup : MonoBehaviour
{
    public PowerUpType powerUpType;
    public float lifeTime = 8f; // Yerde kalma süresi
    public float blinkStartTime = 2f; // Son 2 saniye yanıp sönsün

    private SpriteRenderer spriteRenderer;
    private float timer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        timer = lifeTime;
    }

    void Update()
    {
        timer -= Time.deltaTime;

        // Süre azaldığında yanıp sönme efekti
        if (timer <= blinkStartTime && timer > 0)
        {
            float alpha = Mathf.PingPong(Time.time * 10f, 1f);
            Color c = spriteRenderer.color;
            c.a = alpha;
            spriteRenderer.color = c;
        }

        if (timer <= 0)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Karakterdeki güçlendirme yöneticisine eriş
            PlayerPowerUpManager playerManager = collision.GetComponent<PlayerPowerUpManager>();

            if (playerManager != null)
            {
                playerManager.ActivatePowerUp(powerUpType);
            }

            // (İsteğe bağlı) Burada bir ses efekti çalabilirsin
            Destroy(gameObject); // Eşyayı sahneden sil
        }
    }
}