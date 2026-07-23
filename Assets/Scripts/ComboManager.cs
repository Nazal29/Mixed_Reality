using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Sistem COMBO berantai - tebas buah berturut-turut untuk multiplier x2, x3... x10!
/// Plus teks ANNOUNCER dramatis: "NICE!", "GREAT!", "AMAZING!", "INSANE!", "LEGENDARY!"
/// </summary>
public class ComboManager : MonoBehaviour
{
    public static ComboManager Instance { get; private set; }

    [Header("Combo HUD")]
    public Text comboText;
    public Text comboMultiplierText;

    [Header("Combo Announcer (Center Screen)")]
    public Text announcerText;

    [Header("Settings")]
    public float comboResetTime = 1.5f;
    public int   maxCombo       = 20;

    private int   currentCombo  = 0;
    private float lastSliceTime = 0f;
    private Coroutine pulseCoroutine;
    private Coroutine announcerCoroutine;

    private static readonly (int combo, string label, Color color)[] Milestones =
    {
        (5,  "NICE! \U0001f3af",       new Color(0.3f, 1f,   0.6f)),   // Hijau
        (7,  "GREAT! \U0001f525",      new Color(1f,   0.9f, 0f)),      // Kuning
        (10, "AMAZING! \u26a1",        new Color(1f,   0.5f, 0f)),      // Orange
        (15, "INSANE! \U0001f4a5",     new Color(1f,   0.1f, 0.3f)),    // Merah
        (20, "LEGENDARY! \U0001f31f",  new Color(0.8f, 0.2f, 1f)),      // Ungu
    };

    void Awake() => Instance = this;

    void Update()
    {
        if (currentCombo > 0 && Time.time - lastSliceTime > comboResetTime)
            ResetCombo();
    }

    public int RegisterSlice()
    {
        lastSliceTime = Time.time;
        int prevCombo  = currentCombo;
        currentCombo   = Mathf.Min(currentCombo + 1, maxCombo);

        // Audio nada naik sesuai combo level
        AudioManager.Instance?.PlayComboTone(currentCombo);

        // Cek milestone untuk announcer + screen pulse
        foreach (var m in Milestones)
        {
            if (currentCombo == m.combo)
            {
                ShowAnnouncer(m.label, m.color);
                ScreenEffects.Instance?.PlayComboPulse(currentCombo);
                break;
            }
        }

        UpdateComboUI();
        return GetMultiplier();
    }

    public int GetMultiplier()
    {
        if (currentCombo >= 15) return 5;
        if (currentCombo >= 10) return 4;
        if (currentCombo >=  7) return 3;
        if (currentCombo >=  4) return 2;
        return 1;
    }

    public int GetCurrentCombo() => currentCombo;

    // ==================== UI ====================

    private void UpdateComboUI()
    {
        if (comboText == null) return;

        if (currentCombo >= 3)
        {
            comboText.gameObject.SetActive(true);
            comboText.text = $"COMBO  x{currentCombo}";

            int mult = GetMultiplier();
            if (comboMultiplierText != null)
            {
                comboMultiplierText.gameObject.SetActive(mult > 1);
                comboMultiplierText.text = $"x{mult} BONUS!";
            }

            // Warna berubah sesuai level
            Color c;
            if      (currentCombo >= 15) c = new Color(0.8f, 0.2f, 1f);
            else if (currentCombo >= 10) c = new Color(1f,   0.1f, 0.3f);
            else if (currentCombo >=  7) c = new Color(1f,   0.5f, 0f);
            else if (currentCombo >=  5) c = Color.yellow;
            else                         c = Color.cyan;

            comboText.color = c;

            if (pulseCoroutine != null) StopCoroutine(pulseCoroutine);
            pulseCoroutine = StartCoroutine(PulseScale(comboText.transform));
        }
        else
        {
            comboText.gameObject.SetActive(false);
            if (comboMultiplierText != null) comboMultiplierText.gameObject.SetActive(false);
        }
    }

    private IEnumerator PulseScale(Transform t)
    {
        float dur = 0.12f, big = 1.35f, elapsed = 0f;
        while (elapsed < dur * 2f)
        {
            elapsed += Time.deltaTime;
            float p     = elapsed / dur;
            float scale = p < 1f ? Mathf.Lerp(1f, big, p) : Mathf.Lerp(big, 1f, p - 1f);
            t.localScale = Vector3.one * scale;
            yield return null;
        }
        t.localScale = Vector3.one;
    }

    // ==================== ANNOUNCER ====================

    private void ShowAnnouncer(string label, Color color)
    {
        if (announcerText == null) return;
        if (announcerCoroutine != null) StopCoroutine(announcerCoroutine);
        announcerCoroutine = StartCoroutine(AnnouncerRoutine(label, color));
    }

    private IEnumerator AnnouncerRoutine(string label, Color color)
    {
        announcerText.gameObject.SetActive(true);
        announcerText.text  = label;
        announcerText.color = new Color(color.r, color.g, color.b, 1f);
        announcerText.transform.localScale = Vector3.zero;

        // Scale in elastic
        float dur = 0.22f, t = 0f;
        while (t < dur)
        {
            t += Time.deltaTime;
            float p = t / dur;
            float s = p < 0.65f ? Mathf.Lerp(0f, 1.3f, p / 0.65f)
                                 : Mathf.Lerp(1.3f, 1f, (p - 0.65f) / 0.35f);
            announcerText.transform.localScale = Vector3.one * s;
            yield return null;
        }

        yield return new WaitForSeconds(1.0f);

        // Fade out naik
        float fadeDur = 0.4f; t = 0f;
        Color startColor = announcerText.color;
        Vector3 startPos = announcerText.transform.localPosition;
        while (t < fadeDur)
        {
            t += Time.deltaTime;
            float a = Mathf.Lerp(1f, 0f, t / fadeDur);
            announcerText.color = new Color(startColor.r, startColor.g, startColor.b, a);
            announcerText.transform.localPosition = startPos + Vector3.up * (t / fadeDur) * 40f;
            yield return null;
        }
        announcerText.transform.localPosition = startPos;
        announcerText.gameObject.SetActive(false);
    }

    public void ResetCombo()
    {
        currentCombo = 0;
        if (comboText != null) comboText.gameObject.SetActive(false);
        if (comboMultiplierText != null) comboMultiplierText.gameObject.SetActive(false);
    }
}
