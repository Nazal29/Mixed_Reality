using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    private Vector3 originalPos;

    void Start()
    {
        // Catat posisi awal kamera (biasanya 0, 0, -10)
        originalPos = transform.localPosition;
    }

    public void TriggerShake(float duration = 0.5f, float magnitude = 0.3f)
    {
        // Hentikan getaran sebelumnya jika sedang berjalan
        StopAllCoroutines();
        StartCoroutine(ShakeRoutine(duration, magnitude));
    }

    private IEnumerator ShakeRoutine(float duration, float magnitude)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            // Ambil offset acak untuk efek gempa bumi
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;

            // Terapkan getaran pada posisi kamera
            transform.localPosition = new Vector3(originalPos.x + x, originalPos.y + y, originalPos.z);

            elapsed += Time.deltaTime;

            // Perlahan kurangi kekuatan getaran seiring waktu (efek mereda)
            float damps = 1.0f - (elapsed / duration);
            magnitude *= damps;

            yield return null;
        }

        // Kembalikan kamera ke posisi semula setelah gempa selesai
        transform.localPosition = originalPos;
    }
}
