using System.Collections;
using UnityEngine;

public class PlayerPowerUpManager : MonoBehaviour
{
    [Header("Mevcut Durumlar")]
    public int coins = 0;

    [Header("UI İkonları (İsteğe Bağlı)")]
    public GameObject SpeedBoostImage;
    public GameObject RapidFireImage;
    public GameObject SpreadShotImage;

    // Karakterdeki diğer script referansları
    private TwinStick8WayShooter twinStick;
    private CharControl charControl;
    private WeaponShooter weaponShooter;
    private Health healthScript;

    // Orijinal değerleri saklamak için
    private float defaultTwinSpeed;
    private float defaultTwinFireCooldown;
    private float defaultCharSpeed;
    private float defaultCharFireCooldown;
    private float defaultWeaponFireInterval;

    void Awake()
    {
        twinStick = GetComponent<TwinStick8WayShooter>();
        charControl = GetComponent<CharControl>();
        weaponShooter = GetComponent<WeaponShooter>();
        healthScript = GetComponent<Health>();
    }

    void Start()
    {
        if (twinStick != null)
        {
            defaultTwinSpeed = twinStick.moveSpeed;
            defaultTwinFireCooldown = twinStick.fireCooldown;
        }
        if (charControl != null)
        {
            defaultCharSpeed = charControl.moveSpeed;
            defaultCharFireCooldown = charControl.fireCooldown;
        }
        if (weaponShooter != null)
        {
            defaultWeaponFireInterval = weaponShooter.fireInterval;
        }

        if (SpeedBoostImage != null) SpeedBoostImage.SetActive(false);
        if (RapidFireImage != null) RapidFireImage.SetActive(false);
        if (SpreadShotImage != null) SpreadShotImage.SetActive(false);
    }

    public void ActivatePowerUp(PowerUpType type)
    {
        switch (type)
        {
            case PowerUpType.Coin:
                coins++;
                break;

            case PowerUpType.ExtraLife:
                if (healthScript != null)
                {
                    healthScript.Heal(1);
                }
                break;

            case PowerUpType.SpeedBoost:
                StopCoroutine(nameof(SpeedBoostRoutine));
                StartCoroutine(SpeedBoostRoutine(5f)); // 5 saniye hızlan
                break;

            case PowerUpType.RapidFire:
                StopCoroutine(nameof(RapidFireRoutine));
                StartCoroutine(RapidFireRoutine(6f)); // 6 saniye hızlı ateş
                break;

            case PowerUpType.SpreadShot:
                StopCoroutine(nameof(SpreadShotRoutine));
                StartCoroutine(SpreadShotRoutine(6f)); // 6 saniye 3'lü atış
                break;

            case PowerUpType.Nuke:
                KillAllEnemies();
                break;
        }
    }

    IEnumerator SpeedBoostRoutine(float duration)
    {
        if (twinStick != null) twinStick.moveSpeed = defaultTwinSpeed * 1.6f;
        if (charControl != null) charControl.moveSpeed = defaultCharSpeed * 1.6f;
        if (SpeedBoostImage != null) SpeedBoostImage.SetActive(true);

        yield return new WaitForSeconds(duration);

        if (twinStick != null) twinStick.moveSpeed = defaultTwinSpeed;
        if (charControl != null) charControl.moveSpeed = defaultCharSpeed;
        if (SpeedBoostImage != null) SpeedBoostImage.SetActive(false);
    }

    IEnumerator RapidFireRoutine(float duration)
    {
        if (twinStick != null) twinStick.fireCooldown = defaultTwinFireCooldown * 0.4f;
        if (charControl != null) charControl.fireCooldown = defaultCharFireCooldown * 0.4f;
        if (weaponShooter != null) weaponShooter.fireInterval = defaultWeaponFireInterval * 0.4f;
        if (RapidFireImage != null) RapidFireImage.SetActive(true);

        yield return new WaitForSeconds(duration);

        if (twinStick != null) twinStick.fireCooldown = defaultTwinFireCooldown;
        if (charControl != null) charControl.fireCooldown = defaultCharFireCooldown;
        if (weaponShooter != null) weaponShooter.fireInterval = defaultWeaponFireInterval;
        if (RapidFireImage != null) RapidFireImage.SetActive(false);
    }

    IEnumerator SpreadShotRoutine(float duration)
    {
        if (twinStick != null) twinStick.isSpreadShot = true;
        if (SpreadShotImage != null) SpreadShotImage.SetActive(true);

        yield return new WaitForSeconds(duration);

        if (twinStick != null) twinStick.isSpreadShot = false;
        if (SpreadShotImage != null) SpreadShotImage.SetActive(false);
    }

    void KillAllEnemies()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject enemy in enemies)
        {
            if (enemy != null && enemy.TryGetComponent<Health>(out var enemyHealth))
            {
                enemyHealth.TakeDamage(999); // Ölme animasyonu ve loot ile birlikte öldür
            }
            else
            {
                Destroy(enemy);
            }
        }
    }
}