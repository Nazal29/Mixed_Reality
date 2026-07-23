using System.Collections;
using UnityEngine;

/// <summary>
/// Spawner PREMIUM dengan sistem difficulty scaling otomatis.
/// Makin tinggi skor → makin cepat spawn, makin kencang lemparan, makin banyak bom.
/// Kadang melempar 2-3 buah sekaligus untuk wave yang dramatis!
/// </summary>
public class Spawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject[] fruitPrefabs;
    public GameObject bombPrefab;
    [Range(0f, 1f)] public float bombProbability = 0.12f;
    [Range(0f, 1f)] public float goldenFruitProbability = 0.08f; // Peluang 8% muncul buah emas


    [Header("Spawn Physics")]
    public float minSpawnDelay = 1.2f;      // Jeda lebih lama antar spawn (sebelumnya 0.6)
    public float maxSpawnDelay = 2.5f;      // Jeda lebih lama antar spawn (sebelumnya 1.8)
    public float minForce = 9.5f;           // Lemparan lebih lembut (sebelumnya 13)
    public float maxForce = 12.5f;          // Lemparan lebih lembut (sebelumnya 17)
    public float maxGravityScale = 0.65f;   // Gravitasi sangat rendah (sebelumnya 1.2) - buah melayang perlahan
    public float spawnAngleRange = 20f;


    [Header("Difficulty Scaling")]
    public float difficultyRampInterval = 15f; // Setiap 15 detik naik level
    public int maxDifficultyLevel = 8;

    private Coroutine spawnCoroutine;
    private bool isSpawning = false;
    private float gameTimer = 0f;
    private int currentDifficulty = 0;

    private float screenLeftX  = -5.5f;
    private float screenRightX =  5.5f;

    // Properties yang berubah seiring difficulty
    private float CurrentMinDelay   => Mathf.Max(0.25f, minSpawnDelay  - currentDifficulty * 0.05f);
    private float CurrentMaxDelay   => Mathf.Max(0.5f,  maxSpawnDelay  - currentDifficulty * 0.12f);
    private float CurrentMinForce   => minForce + currentDifficulty * 0.8f;
    private float CurrentMaxForce   => maxForce + currentDifficulty * 0.8f;
    private float CurrentBombProb   => Mathf.Min(0.30f, bombProbability + currentDifficulty * 0.02f);

    public void StartSpawning()
    {
        if (!isSpawning)
        {
            isSpawning = true;
            gameTimer = 0f;
            currentDifficulty = 0;
            spawnCoroutine = StartCoroutine(SpawnRoutine());
        }
    }

    public void StopSpawning()
    {
        if (isSpawning)
        {
            isSpawning = false;
            if (spawnCoroutine != null) StopCoroutine(spawnCoroutine);
        }
    }

    private IEnumerator SpawnRoutine()
    {
        yield return new WaitForSeconds(0.8f); // Jeda singkat di awal

        while (isSpawning)
        {
            // Update timer dan difficulty
            gameTimer += Time.deltaTime;
            int newDiff = Mathf.Min(maxDifficultyLevel, (int)(gameTimer / difficultyRampInterval));
            if (newDiff > currentDifficulty)
            {
                currentDifficulty = newDiff;
                Debug.Log($"[Spawner] Difficulty naik ke level {currentDifficulty}! 🔥");
            }

            float delay = Random.Range(CurrentMinDelay, CurrentMaxDelay);
            yield return new WaitForSeconds(delay);

            // Wave dramatis: di difficulty 3+, kadang lempar 2-3 buah sekaligus!
            if (currentDifficulty >= 3 && Random.value < 0.25f)
                yield return StartCoroutine(SpawnWave());
            else
                SpawnObject(false);
        }
    }

    private IEnumerator SpawnWave()
    {
        int count = currentDifficulty >= 6 ? 3 : 2;
        for (int i = 0; i < count; i++)
        {
            SpawnObject(false);
            yield return new WaitForSeconds(0.08f); // Sedikit jeda antar buah wave
        }
    }

    private void SpawnObject(bool isBomb)
    {
        bool spawnAsGolden = false;
        GameObject prefabToSpawn;

        if (isBomb || (Random.value < CurrentBombProb && bombPrefab != null))
            prefabToSpawn = bombPrefab;
        else
        {
            if (fruitPrefabs == null || fruitPrefabs.Length == 0) return;
            prefabToSpawn = fruitPrefabs[Random.Range(0, fruitPrefabs.Length)];
            spawnAsGolden = Random.value < goldenFruitProbability;
        }

        float spawnX = Random.Range(screenLeftX, screenRightX);
        Vector3 spawnPosition = new Vector3(spawnX, -5.8f, 0f);

        GameObject spawned = Instantiate(prefabToSpawn, spawnPosition, Quaternion.identity);

        if (spawnAsGolden)
        {
            Fruit fruitScript = spawned.GetComponent<Fruit>();
            if (fruitScript != null)
            {
                fruitScript.type = Fruit.ObjectType.Golden;
                fruitScript.points = 30; // Skor lebih tinggi untuk buah golden
            }

            // Warnai sprite menjadi emas berkilau
            SpriteRenderer sr = spawned.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.color = new Color(1f, 0.85f, 0.1f); // Warna emas glowing
            }

            // Tambahkan komponen denyut skala + sparkling trail
            spawned.AddComponent<GoldenFruitPulse>();
        }

        Rigidbody2D rb = spawned.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.gravityScale = Random.Range(0.4f, maxGravityScale);

            float forceMagnitude = Random.Range(CurrentMinForce, CurrentMaxForce);
            float angleOffset = Random.Range(-spawnAngleRange, spawnAngleRange);
            float targetAngle = 90f;

            if      (spawnX < -2f) targetAngle += Random.Range(5f,  spawnAngleRange);
            else if (spawnX >  2f) targetAngle -= Random.Range(5f,  spawnAngleRange);
            else                   targetAngle += angleOffset;

            Vector2 dir = Quaternion.Euler(0, 0, targetAngle) * Vector2.right;
            rb.AddForce(dir * forceMagnitude, ForceMode2D.Impulse);
            rb.AddTorque(Random.Range(-8f, 8f), ForceMode2D.Impulse);
        }
    }

    public int GetDifficultyLevel() => currentDifficulty;
}
