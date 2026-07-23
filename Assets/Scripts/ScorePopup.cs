using System.Collections;
using UnityEngine;

/// <summary>
/// Score popup menggunakan TextMesh (World Space) agar posisi tampil tepat di atas buah.
/// </summary>
public class ScorePopup : MonoBehaviour
{
    public TextMesh textMesh;
    public float floatSpeed = 3f;
    public float lifetime = 1.2f;

    void Start()
    {
        if (textMesh == null) textMesh = GetComponent<TextMesh>();
        StartCoroutine(AnimateAndDestroy());
    }

    public void Setup(int basePoints, int multiplier, int combo)
    {
        if (textMesh == null) return;

        int totalPoints = basePoints * multiplier;

        if (combo >= 3 && multiplier > 1)
            textMesh.text = $"+{totalPoints}\nCOMBO x{multiplier}!";
        else
            textMesh.text = $"+{totalPoints}";

        if (multiplier >= 5)      { textMesh.fontSize = 48; textMesh.color = new Color(1f, 0.2f, 0.8f); }
        else if (multiplier >= 4) { textMesh.fontSize = 42; textMesh.color = new Color(1f, 0.4f, 0f); }
        else if (multiplier >= 3) { textMesh.fontSize = 36; textMesh.color = Color.yellow; }
        else if (multiplier >= 2) { textMesh.fontSize = 32; textMesh.color = Color.cyan; }
        else                      { textMesh.fontSize = 26; textMesh.color = Color.white; }
    }

    private IEnumerator AnimateAndDestroy()
    {
        float elapsed = 0f;
        Color startColor = textMesh != null ? textMesh.color : Color.white;

        while (elapsed < lifetime)
        {
            elapsed += Time.deltaTime;
            transform.position += Vector3.up * floatSpeed * Time.deltaTime;

            // Memudar di 50% terakhir lifetime
            float fadeStart = lifetime * 0.5f;
            if (elapsed > fadeStart && textMesh != null)
            {
                float alpha = Mathf.Lerp(1f, 0f, (elapsed - fadeStart) / (lifetime - fadeStart));
                textMesh.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
            }
            yield return null;
        }
        Destroy(gameObject);
    }
}
