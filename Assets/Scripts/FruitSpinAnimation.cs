using System.Collections;
using UnityEngine;

/// <summary>
/// Animasi PREMIUM untuk buah:
/// - Pop-in dengan elastic overshoot saat spawn
/// - Spinning di udara dengan kecepatan random
/// - Slight wobble/squish saat terkena gravity
/// </summary>
public class FruitSpinAnimation : MonoBehaviour
{
    [Header("Spin")]
    public float minSpin = 120f;
    public float maxSpin = 280f;
    private float spinSpeed;

    [Header("Pop-In")]
    public float popDuration = 0.22f;

    void Start()
    {
        // Random spin direction dan kecepatan
        spinSpeed = Random.Range(minSpin, maxSpin) * (Random.value > 0.5f ? 1f : -1f);

        // Pop-in elastic: 0 -> 1.35 -> 0.9 -> 1.0 (bouncy!)
        transform.localScale = Vector3.zero;
        StartCoroutine(ElasticPopIn());
    }

    void Update()
    {
        transform.Rotate(0f, 0f, spinSpeed * Time.deltaTime);
    }

    private IEnumerator ElasticPopIn()
    {
        float t = 0f;
        while (t < popDuration)
        {
            t += Time.deltaTime;
            float p = t / popDuration;

            // Elastic overshoot curve
            float scale;
            if (p < 0.55f)
                scale = Mathf.Lerp(0f, 1.35f, p / 0.55f);   // Tumbuh cepat, overshoot
            else if (p < 0.80f)
                scale = Mathf.Lerp(1.35f, 0.9f, (p - 0.55f) / 0.25f); // Koreksi balik
            else
                scale = Mathf.Lerp(0.9f, 1.0f, (p - 0.80f) / 0.20f);  // Settle

            transform.localScale = Vector3.one * scale;
            yield return null;
        }
        transform.localScale = Vector3.one;
    }
}
