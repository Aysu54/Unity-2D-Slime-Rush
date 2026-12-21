using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI; // Slider için gerekli

public class Health : MonoBehaviour
{
    [Header("Can Ayarları")]
    public int maxHealth = 3;
    public float destroyDelay = 1.5f; // Ölme animasyonunun oynama süresi (saniye)
    public Slider healthSlider; // İsteğe bağlı can göstergesi
    public UnityEvent onDamaged;
    public UnityEvent onDied;

    private int currentHealth;
    private Animator anim;

    void Awake()
    {
        currentHealth = maxHealth;
        anim = GetComponent<Animator>();

        // Slider atanmışsa başlangıç ayarlarını yap
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
    }

    public void TakeDamage(int amount)
    {
        if (currentHealth <= 0 || amount <= 0) return;

        currentHealth -= amount;
        if (currentHealth < 0) currentHealth = 0;

        // Slider atanmışsa yeni can değerini yansıt
        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }

        onDamaged?.Invoke();

        if (currentHealth <= 0)
        {
            onDied?.Invoke();
            GetComponent<LootDropper>()?.DropLoot();

            // Sadece ölen bu düşmanın hareketini ve çarpışmasını kapat
            var enemyFollow = GetComponent<EnemyFollowAndDamage>();
            if (enemyFollow != null) enemyFollow.enabled = false;

            var col = GetComponent<Collider2D>();
            if (col != null) col.enabled = false;

            if (anim != null)
            {
                anim.SetTrigger("Die");
                Destroy(gameObject, destroyDelay); // Animasyon bitince yok et
            }
            else
            {
                Destroy(gameObject); // Animator yoksa anında yok et
            }
        }
    }
    public void Heal(int amount)
    {
        if (currentHealth <= 0 || amount <= 0) return;

        currentHealth += amount;
        if (currentHealth > maxHealth) currentHealth = maxHealth;

        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }
    }
}