using System.Collections;
using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    [Header("Düşman ve Dalga Ayarları")]
    public GameObject[] enemyPrefabs;     
    public int startingEnemies = 5;        
    public int enemyIncreasePerWave = 3;   
    public float spawnInterval = 1.2f;     
    public float timeBetweenWaves = 3f;    

    [Header("Ekran Dışı Payı")]
    public float spawnPadding = 1.5f;     

    private Camera mainCam;
    private int currentWave = 0;
    private int enemiesAlive = 0;
    private bool isSpawning = false;

    void Awake()
    {
        mainCam = Camera.main;
    }

    void Start()
    {
        StartCoroutine(StartNextWaveRoutine());
    }

    void Update()
    {
       
        if (!isSpawning && enemiesAlive <= 0 && currentWave > 0)
        {
            StartCoroutine(StartNextWaveRoutine());
        }
    }

    IEnumerator StartNextWaveRoutine()
    {
        isSpawning = true;
        yield return new WaitForSeconds(timeBetweenWaves);

        currentWave++;
        int enemiesToSpawn = startingEnemies + (currentWave - 1) * enemyIncreasePerWave;

        Debug.Log($"Dalga {currentWave} başladı! Düşman sayısı: {enemiesToSpawn}");

        for (int i = 0; i < enemiesToSpawn; i++)
        {
            SpawnEnemyOutsideScreen();
            yield return new WaitForSeconds(spawnInterval);
        }

        isSpawning = false;
    }

    void SpawnEnemyOutsideScreen()
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0 || mainCam == null)
            return;

        
        float camHeight = mainCam.orthographicSize;
        float camWidth = camHeight * mainCam.aspect;
        Vector3 camPos = mainCam.transform.position;

        
        int side = Random.Range(0, 4);
        Vector2 spawnPos = Vector2.zero;

        switch (side)
        {
            case 0: // Üst
                spawnPos = new Vector2(
                    Random.Range(camPos.x - camWidth - spawnPadding, camPos.x + camWidth + spawnPadding),
                    camPos.y + camHeight + spawnPadding
                );
                break;
            case 1: // Alt
                spawnPos = new Vector2(
                    Random.Range(camPos.x - camWidth - spawnPadding, camPos.x + camWidth + spawnPadding),
                    camPos.y - camHeight - spawnPadding
                );
                break;
            case 2: // Sol
                spawnPos = new Vector2(
                    camPos.x - camWidth - spawnPadding,
                    Random.Range(camPos.y - camHeight - spawnPadding, camPos.y + camHeight + spawnPadding)
                );
                break;
            case 3: // Sağ
                spawnPos = new Vector2(
                    camPos.x + camWidth + spawnPadding,
                    Random.Range(camPos.y - camHeight - spawnPadding, camPos.y + camHeight + spawnPadding)
                );
                break;
        }

        GameObject chosenEnemy = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
        GameObject spawned = Instantiate(chosenEnemy, spawnPos, Quaternion.identity);
        enemiesAlive++;

      
        EnemyTracker tracker = spawned.AddComponent<EnemyTracker>();
        tracker.OnEnemyDestroyed += HandleEnemyDestroyed;
    }

    void HandleEnemyDestroyed()
    {
        enemiesAlive = Mathf.Max(0, enemiesAlive - 1);
    }
}


public class EnemyTracker : MonoBehaviour
{
    public System.Action OnEnemyDestroyed;
    private bool notified = false;

    void OnDestroy()
    {
        if (!notified)
        {
            notified = true;
            OnEnemyDestroyed?.Invoke();
        }
    }
}