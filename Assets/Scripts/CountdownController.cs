using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Countdown 3 - 2 - 1 - GO! dengan animasi bounce dan audio beep.
/// Dipanggil saat pemain menebas buah START, sebelum game benar-benar mulai.
/// </summary>
public class CountdownController : MonoBehaviour
{
    public Text countdownText;
    public GameManager gameManager;

    private static readonly string[] Steps  = { "3", "2", "1", "GO!" };
    private static readonly Color[]  Colors =
    {
        Color.white,
        new Color(1f, 0.7f, 0f),   // Orange
        new Color(1f, 0.2f, 0.2f), // Merah
        new Color(0.3f, 1f, 0.4f)  // Hijau - GO!
    };

    public void StartCountdown()
    {
        if (countdownText == null || gameObject == null) { gameManager?.StartGame(); return; }
        StartCoroutine(CountdownRoutine());
    }

    private IEnumerator CountdownRoutine()
    {
        countdownText.gameObject.SetActive(true);

        for (int i = 0; i < Steps.Length; i++)
        {
            countdownText.text     = Steps[i];
            countdownText.color    = Colors[i];
            countdownText.fontSize = (i == 3) ? 96 : 76;

            // Audio
            if (AudioManager.Instance != null)
            {
                if (i == 3) AudioManager.Instance.PlayCountdownGo();
                else        AudioManager.Instance.PlayCountdownBeep();
            }

            // Efek bounce masuk
            yield return StartCoroutine(BounceIn(i == 3 ? 0.55f : 0.75f));
        }

        countdownText.gameObject.SetActive(false);
        gameManager?.StartGame();
    }

    private IEnumerator BounceIn(float holdDuration)
    {
        float dur   = 0.18f;
        float t     = 0f;

        // Scale 0 → overshoot → settle
        while (t < dur)
        {
            t += Time.deltaTime;
            float p = t / dur;
            float scale = p < 0.6f ? Mathf.Lerp(0f, 1.25f, p / 0.6f)
                                   : Mathf.Lerp(1.25f, 1f, (p - 0.6f) / 0.4f);
            if (countdownText != null)
                countdownText.transform.localScale = Vector3.one * scale;
            yield return null;
        }

        yield return new WaitForSeconds(holdDuration);

        // Scale out cepat
        t = 0f; float outDur = 0.12f;
        while (t < outDur)
        {
            t += Time.deltaTime;
            float scale = Mathf.Lerp(1f, 0f, t / outDur);
            if (countdownText != null)
                countdownText.transform.localScale = Vector3.one * scale;
            yield return null;
        }

        if (countdownText != null) countdownText.transform.localScale = Vector3.one;
    }
}
