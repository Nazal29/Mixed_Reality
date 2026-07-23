using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject startMenuUI;
    public GameObject gameOverUI;
    public GameObject playingUI;

    [Header("UI Elements - Playing")]
    public Text scoreText;
    public Text livesText;
    public Text highscoreText;

    [Header("UI Elements - Game Over")]
    public Text gameOverScoreText;
    public Text gameOverHighscoreText;
    public Text newRecordText;

    [Header("Gameplay Elements")]
    public Spawner spawner;
    public GameObject startFruitPrefab;
    public Transform startFruitSpawnPoint;

    [Header("Score Popup")]
    public GameObject scorePopupPrefab;

    [Header("MISS Popup Prefab")]
    public GameObject missPopupPrefab;

    [Header("Countdown")]
    public CountdownController countdownController;

    [Header("Game State")]
    public int  score    = 0;
    public int  lives    = 3;
    public bool isPlaying = false;

    private GameObject activeStartFruit;
    private float displayedScore = 0f;
    private Coroutine scorePulseCoroutine;

    void Start() => ShowStartMenu();

    void Update()
    {
        if (isPlaying && Mathf.Abs(displayedScore - score) > 0.1f)
        {
            // Lerp skor secara halus (menggunakan unscaledDeltaTime agar stabil saat slow motion)
            displayedScore = Mathf.Lerp(displayedScore, score, Time.unscaledDeltaTime * 10f);
            
            if (Mathf.Abs(score - displayedScore) < 0.5f)
                displayedScore = score;

            if (scoreText != null)
                scoreText.text = $"Skor: {Mathf.RoundToInt(displayedScore)}";
        }
    }


    public void ShowStartMenu()
    {
        isPlaying = false;
        spawner?.StopSpawning();
        ComboManager.Instance?.ResetCombo();

        if (startMenuUI  != null) startMenuUI.SetActive(true);
        if (gameOverUI   != null) gameOverUI.SetActive(false);
        if (playingUI    != null) playingUI.SetActive(false);

        int hs = PlayerPrefs.GetInt("Highscore", 0);
        if (highscoreText != null) highscoreText.text = $"Highscore: {hs}";

        CleanSceneObjects();
        SpawnStartFruit();
    }

    private void SpawnStartFruit()
    {
        if (startFruitPrefab == null || startFruitSpawnPoint == null) return;

        activeStartFruit = Instantiate(startFruitPrefab, startFruitSpawnPoint.position, Quaternion.identity);

        Rigidbody2D rb = activeStartFruit.GetComponent<Rigidbody2D>();
        if (rb != null) { rb.gravityScale = 0; rb.isKinematic = true; }

        activeStartFruit.AddComponent<FruitBobAnimation>();

        Fruit f = activeStartFruit.GetComponent<Fruit>();
        if (f != null) { f.points = 0; f.fruitName = "StartFruit"; }
    }

    // Dipanggil oleh Fruit saat buah START (atau buah biasa) ditebas
    public void OnFruitSliced(int points, Vector3 worldPosition)
    {
        if (!isPlaying)
        {
            // Mulai countdown 3-2-1-GO! alih-alih langsung start
            if (countdownController != null)
                countdownController.StartCountdown();
            else
                StartGame();
            return;
        }

        int multiplier = 1, combo = 0;
        if (ComboManager.Instance != null)
        {
            combo      = ComboManager.Instance.RegisterSlice();
            multiplier = ComboManager.Instance.GetMultiplier();
        }

        int totalPoints = points * multiplier;
        score += totalPoints;
        UpdateScoreText();

        SpawnScorePopup(points, multiplier, combo, worldPosition);

        AudioManager.Instance?.PlaySlice();
        if (ScreenEffects.Instance != null) ScreenEffects.Instance.PlaySliceFlash();
    }

    private Coroutine slowMoCoroutine;

    // Sabetan Golden Fruit: Poin x3, pemicu slow motion beku, sfx mistis
    public void OnGoldenFruitSliced(int basePoints, Vector3 worldPosition)
    {
        // Beri poin x3 dari buah biasa
        OnFruitSliced(basePoints * 3, worldPosition);

        // Suara gemerlap emas prosedural
        AudioManager.Instance?.PlayGoldenSlice();

        // Overlay warna es beku berdenyut di layar
        if (ScreenEffects.Instance != null)
            ScreenEffects.Instance.StartFreezeOverlay(4.5f);

        // Jalankan perlambatan waktu (matrix freeze)
        if (slowMoCoroutine != null) StopCoroutine(slowMoCoroutine);
        slowMoCoroutine = StartCoroutine(SlowMoFreezeRoutine(4.5f));
    }

    private IEnumerator SlowMoFreezeRoutine(float duration)
    {
        // Perlambat fisika dan gerakan sebesar 0.3x (slow motion)
        Time.timeScale = 0.3f;
        Time.fixedDeltaTime = 0.02f * Time.timeScale;

        // Tunggu menggunakan realtime karena scale biasa melambat!
        yield return new WaitForSecondsRealtime(duration);

        // Kembalikan waktu ke normal
        Time.timeScale = 1.0f;
        Time.fixedDeltaTime = 0.02f;
    }


    public void StartGame()
    {
        isPlaying = true;
        score = 0; lives = 3;

        UpdateScoreText();
        UpdateLivesText();

        ComboManager.Instance?.ResetCombo();

        // Pastikan skala waktu normal saat mulai game baru
        Time.timeScale = 1.0f;
        Time.fixedDeltaTime = 0.02f;
        displayedScore = 0f;
        if (scoreText != null) scoreText.text = "Skor: 0";


        if (activeStartFruit != null) Destroy(activeStartFruit);

        if (startMenuUI  != null) startMenuUI.SetActive(false);
        if (gameOverUI   != null) gameOverUI.SetActive(false);
        if (playingUI    != null) playingUI.SetActive(true);

        AudioManager.Instance?.PlayGameStart();
        spawner?.StartSpawning();
    }

    public void OnBombHit()
    {
        if (!isPlaying) return;

        ComboManager.Instance?.ResetCombo();
        AudioManager.Instance?.PlayBoom();
        ScreenEffects.Instance?.PlayBombFlash();

        lives--;
        UpdateLivesText();

        if (lives <= 0) GameOver();
    }

    // Dipanggil oleh Fruit saat jatuh dari bawah layar tanpa ditebas
    public void OnFruitMissed(Vector3 worldPos)
    {
        if (!isPlaying) return;
        SpawnMissPopup(worldPos);
    }

    // ==================== PRIVATE HELPERS ====================

    private void GameOver()
    {
        // Kembalikan waktu normal jika mati saat slow-mo
        Time.timeScale = 1.0f;
        Time.fixedDeltaTime = 0.02f;

        isPlaying = false;
        spawner?.StopSpawning();
        ComboManager.Instance?.ResetCombo();

        if (startMenuUI != null) startMenuUI.SetActive(false);
        if (gameOverUI  != null) gameOverUI.SetActive(true);
        if (playingUI   != null) playingUI.SetActive(false);

        if (gameOverScoreText != null) gameOverScoreText.text = $"Skor Anda: {score}";

        int hs = PlayerPrefs.GetInt("Highscore", 0);
        bool isNew = score > hs;
        if (isNew) { PlayerPrefs.SetInt("Highscore", score); PlayerPrefs.Save(); }

        if (newRecordText != null)
        {
            newRecordText.gameObject.SetActive(isNew);
            if (isNew) newRecordText.text = "🏆 REKOR BARU! 🏆";
        }

        if (gameOverHighscoreText != null)
            gameOverHighscoreText.text = $"Highscore: {PlayerPrefs.GetInt("Highscore", 0)}";

        AudioManager.Instance?.PlayGameOver();
        CleanSceneObjects();
        StartCoroutine(AutoReturnToMenu());
    }

    private System.Collections.IEnumerator AutoReturnToMenu()
    {
        yield return new UnityEngine.WaitForSeconds(3.5f);
        ShowStartMenu();
    }

    private void UpdateScoreText()
    {
        // Pemicu animasi denyut (pulse) teks skor
        if (scoreText != null)
        {
            if (scorePulseCoroutine != null) StopCoroutine(scorePulseCoroutine);
            scorePulseCoroutine = StartCoroutine(PulseScoreText());
        }
    }

    private IEnumerator PulseScoreText()
    {
        float dur = 0.12f;
        float elapsed = 0f;
        Vector3 origScale = Vector3.one;

        while (elapsed < dur)
        {
            elapsed += Time.unscaledDeltaTime;
            float scale = Mathf.Lerp(1f, 1.25f, elapsed / dur);
            if (scoreText != null) scoreText.transform.localScale = origScale * scale;
            yield return null;
        }

        elapsed = 0f;
        while (elapsed < dur)
        {
            elapsed += Time.unscaledDeltaTime;
            float scale = Mathf.Lerp(1.25f, 1f, elapsed / dur);
            if (scoreText != null) scoreText.transform.localScale = origScale * scale;
            yield return null;
        }
        if (scoreText != null) scoreText.transform.localScale = origScale;
    }


    private void UpdateLivesText()
    {
        if (livesText == null) return;
        string hearts = "";
        for (int i = 0; i < 3; i++)
            hearts += (i < lives) ? "❤️ " : "🖤 ";
        livesText.text = hearts.Trim();
    }

    private void SpawnScorePopup(int basePoints, int multiplier, int combo, Vector3 worldPos)
    {
        if (scorePopupPrefab == null) return;
        Vector3 spawnPos = worldPos + new Vector3(UnityEngine.Random.Range(-0.3f, 0.3f), 0.5f, -1f);
        GameObject popup = Instantiate(scorePopupPrefab, spawnPos, Quaternion.identity);
        popup.GetComponent<ScorePopup>()?.Setup(basePoints, multiplier, combo);
    }

    private void SpawnMissPopup(Vector3 worldPos)
    {
        if (missPopupPrefab == null) return;
        Vector3 spawnPos = new Vector3(worldPos.x, -4f, -1f);
        Instantiate(missPopupPrefab, spawnPos, Quaternion.identity);
    }

    private void CleanSceneObjects()
    {
        foreach (Fruit obj in FindObjectsOfType<Fruit>())
            if (obj.gameObject != activeStartFruit)
                Destroy(obj.gameObject);
    }
}
