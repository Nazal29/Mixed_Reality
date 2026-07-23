using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Efek visual layar premium:
/// - Flash hijau saat tebas buah
/// - Flash merah + vignette bergetar saat kena bom
/// - Pulse warna saat combo tinggi (5, 7, 10)
/// - Fade in/out smooth
/// </summary>
public class ScreenEffects : MonoBehaviour
{
    public static ScreenEffects Instance { get; private set; }

    [Header("Overlay Images (Full Screen)")]
    public Image flashOverlay;
    public Image vignetteOverlay;

    void Awake()
    {
        Instance = this;
        if (flashOverlay != null)  flashOverlay.color  = new Color(0, 0, 0, 0);
        if (vignetteOverlay != null) vignetteOverlay.color = new Color(0, 0, 0, 0);
    }

    // Flash hijau saat buah ditebas (kepuasan!)
    public void PlaySliceFlash()
    {
        if (flashOverlay == null) return;
        StopAllCoroutines();
        StartCoroutine(FlashRoutine(new Color(0f, 1f, 0.3f, 0.20f), 0.10f));
    }

    // Flash merah + vignette saat kena bom (bahaya!)
    public void PlayBombFlash()
    {
        if (flashOverlay == null) return;
        StopAllCoroutines();
        StartCoroutine(FlashRoutine(new Color(1f, 0f, 0f, 0.55f), 0.45f));
        if (vignetteOverlay != null)
            StartCoroutine(VignetteRoutine(new Color(1f, 0f, 0f, 0.65f), 1.3f));
    }

    // Pulse warna saat combo tinggi — warna berubah sesuai level combo
    public void PlayComboPulse(int combo)
    {
        if (flashOverlay == null) return;
        Color pulseColor;
        if      (combo >= 10) pulseColor = new Color(1f, 0.1f, 0.7f, 0.25f); // Magenta
        else if (combo >= 7)  pulseColor = new Color(1f, 0.4f, 0f,   0.20f); // Orange
        else                  pulseColor = new Color(1f, 0.9f, 0f,   0.15f); // Kuning

        StartCoroutine(FlashRoutine(pulseColor, 0.35f));
    }

    private IEnumerator FlashRoutine(Color flashColor, float duration)
    {
        flashOverlay.color = flashColor;
        yield return null;

        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float a = Mathf.Lerp(flashColor.a, 0f, t / duration);
            flashOverlay.color = new Color(flashColor.r, flashColor.g, flashColor.b, a);
            yield return null;
        }
        flashOverlay.color = new Color(0, 0, 0, 0);
    }

    private IEnumerator VignetteRoutine(Color vigColor, float duration)
    {
        vignetteOverlay.color = vigColor;
        yield return null;

        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float a = Mathf.Lerp(vigColor.a, 0f, t / duration);
            vignetteOverlay.color = new Color(vigColor.r, vigColor.g, vigColor.b, a);
            yield return null;
        }
        vignetteOverlay.color = new Color(0, 0, 0, 0);
    }

    // Efek slow-mo freeze: warna biru es membeku di tepi layar dengan pulse lembut
    public void StartFreezeOverlay(float duration)
    {
        if (vignetteOverlay == null) return;
        StartCoroutine(FreezeOverlayRoutine(duration));
    }

    private IEnumerator FreezeOverlayRoutine(float duration)
    {
        // Flash transisi putih-biru
        if (flashOverlay != null)
            StartCoroutine(FlashRoutine(new Color(0.6f, 0.9f, 1f, 0.45f), 0.35f));

        Color freezeBlue = new Color(0.1f, 0.65f, 1f, 0.5f);
        
        // Tampilkan vignette biru beku yang berdenyut lembut
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float pulse = 0.35f + Mathf.PingPong(Time.time * 1.5f, 0.15f);
            vignetteOverlay.color = new Color(freezeBlue.r, freezeBlue.g, freezeBlue.b, pulse);
            yield return null;
        }

        // Fade out beku secara perlahan
        float fadeOut = 0.6f;
        elapsed = 0f;
        while (elapsed < fadeOut)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(0.5f, 0f, elapsed / fadeOut);
            vignetteOverlay.color = new Color(freezeBlue.r, freezeBlue.g, freezeBlue.b, alpha);
            yield return null;
        }
        vignetteOverlay.color = new Color(0, 0, 0, 0);
    }
}
