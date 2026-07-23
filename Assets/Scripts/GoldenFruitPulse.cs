using UnityEngine;

/// <summary>
/// Membuat buah golden berdenyut (pulsing scale) lembut dan memancarkan kilau emas,
/// sehingga pemain tahu ini buah spesial!
/// </summary>
public class GoldenFruitPulse : MonoBehaviour
{
    public float pulseSpeed = 4f;
    public float pulseAmount = 0.15f;

    private Vector3 baseScale;

    void Start()
    {
        baseScale = transform.localScale;
        
        // Buat sparkle trail emas di belakang buah
        TrailRenderer tr = gameObject.AddComponent<TrailRenderer>();
        tr.time = 0.4f;
        tr.startWidth = 0.4f;
        tr.endWidth = 0.0f;
        tr.minVertexDistance = 0.05f;
        
        // Gunakan material unlit bawaan
        tr.material = new Material(Shader.Find("Sprites/Default"));
        tr.material.color = new Color(1f, 0.85f, 0f);
        
        Gradient grad = new Gradient();
        grad.SetKeys(
            new GradientColorKey[] { new GradientColorKey(new Color(1f, 0.9f, 0f), 0f), new GradientColorKey(Color.white, 1f) },
            new GradientAlphaKey[] { new GradientAlphaKey(0.8f, 0f), new GradientAlphaKey(0f, 1f) }
        );
        tr.colorGradient = grad;
    }

    void Update()
    {
        // Denyut skala
        float scaleMultiplier = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;
        transform.localScale = baseScale * scaleMultiplier;
    }
}
