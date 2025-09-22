using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class WaveManager : MonoBehaviour
{
    public EnemyWave[] waves;
    public Transform[] pathPoints;
    public ObjectPool enemy1Pool;
    public ObjectPool enemy2Pool;
    public ObjectPool enemy3Pool;
    public float waveInterval = 30f;
    public Text waveTimerText;

    private int currentWave = 0;
    private bool spawning = false;
    private float waveTimer;

    [System.Serializable]
    public class EnemySpawnInfo
    {
        public GameObject enemyPrefab;
        public int count;
        public float spawnInterval = 0.5f;
    }

    [System.Serializable]
    public class EnemyWave
    {
        public EnemySpawnInfo[] enemies;
    }

    void Start()
    {
        waveTimer = waveInterval;
        StartCoroutine(SpawnWave(currentWave));
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && !spawning)
        {
            StartNextWave();
        }

        if (!spawning && currentWave < waves.Length)
        {
            waveTimer -= Time.deltaTime;
            if (waveTimer <= 0f)
            {
                StartNextWave();
            }
        }
        UpdateUI();
    }

    void StartNextWave()
    {
        if (currentWave < waves.Length)
        {
            StartCoroutine(SpawnWave(currentWave));
            waveTimer = waveInterval;
        }
    }

    IEnumerator SpawnWave(int waveIndex)
    {
        if (waveIndex >= waves.Length) yield break;
        spawning = true;
        EnemyWave wave = waves[waveIndex];

        foreach (EnemySpawnInfo enemyInfo in wave.enemies)
        {
            ObjectPool pool;
            if (enemyInfo.enemyPrefab == enemy1Pool.prefab)
            {
                pool = enemy1Pool;
            }
            else if (enemyInfo.enemyPrefab == enemy2Pool.prefab)
            {
                pool = enemy2Pool;
            }
            else if (enemyInfo.enemyPrefab == enemy3Pool.prefab)
            {
                pool = enemy3Pool;
            }
            else
            {
                Debug.LogWarning("Tanýmsýz düþman prefab'i: " + enemyInfo.enemyPrefab.name + ". Havuz atanmadý.");
                continue; // Bir sonraki düþman bilgisine geç
            }

            for (int i = 0; i < enemyInfo.count; i++)
            {
                GameObject enemyObj = pool.GetFromPool();
                if (enemyObj != null)
                {
                    enemyObj.transform.position = pathPoints[0].position;
                    Enemy enemy = enemyObj.GetComponent<Enemy>();
                    if (enemy != null)
                    {
                        enemy.path = pathPoints;
                        enemy.ResetEnemy();
                        enemy.SetPool(pool);
                    }
                    else
                    {
                        Debug.LogWarning("Havuzdan alýnan objede Enemy bileþeni bulunamadý.");
                        pool.ReturnToPool(enemyObj); // Geri havuza döndür
                    }
                }
                else
                {
                    Debug.LogWarning("Havuzdan düþman alýnamadý.");
                }
                yield return new WaitForSeconds(enemyInfo.spawnInterval);
            }
        }
        spawning = false;
        currentWave++;

        if (currentWave < waves.Length)
        {
            waveTimer = waveInterval;
        }
    }

    void UpdateUI()
    {
        if (waveTimerText != null)
        {
            if (spawning)
            {
                waveTimerText.text = "Wave Active";
            }
            else if (currentWave >= waves.Length)
            {
                waveTimerText.text = "Complete";
            }
            else
            {
                int minutes = Mathf.FloorToInt(waveTimer / 60f);
                int seconds = Mathf.FloorToInt(waveTimer % 60f);
                waveTimerText.text = $"Next Wave: {minutes:00}:{seconds:00}";
            }
        }
    }
}