using System.Collections;
using UnityEngine;

public class Blade : MonoBehaviour
{
    [Header("Blade Settings")]
    public float minSliceVelocity = 0.1f; // Sangat responsif! Tebasan lambat pun bisa memotong (sebelumnya 0.4)

    [Header("Components")]
    public Collider2D bladeCollider;
    public AudioSource audioSource;
    public AudioClip whooshSound;

    [Header("Slash Splash")]
    public ParticleSystem slashSplash; // Diisi otomatis saat Setup Project

    private Vector3 previousPosition;
    private bool isSlicing = false;
    private TrailRenderer[] allTrails; // Core trail + Glow trail

    // Cooldown agar splash tidak trigger terlalu sering (setiap 0.06 detik)
    private float slashCooldown = 0f;
    private const float SLASH_INTERVAL = 0.06f;

    void Start()
    {
        previousPosition = transform.position;
        if (bladeCollider != null) bladeCollider.enabled = false;

        // Auto-temukan semua TrailRenderer di object ini dan children-nya
        allTrails = GetComponentsInChildren<TrailRenderer>();
        foreach (var t in allTrails)
        {
            t.emitting = true;
            t.Clear();
        }

        // Auto-temukan SlashSplash jika belum diassign
        if (slashSplash == null)
        {
            Transform slashT = transform.Find("SlashSplash");
            if (slashT != null) slashSplash = slashT.GetComponent<ParticleSystem>();
        }
    }

    void Update()
    {
        if (slashCooldown > 0f) slashCooldown -= Time.deltaTime;
        UpdateSlicingState();
    }

    private void UpdateSlicingState()
    {
        Vector3 currentPosition = transform.position;
        float velocity = (currentPosition - previousPosition).magnitude / Time.deltaTime;

        if (velocity > minSliceVelocity)
        {
            if (!isSlicing)
            {
                isSlicing = true;
                if (bladeCollider != null) bladeCollider.enabled = true;
                if (audioSource != null && whooshSound != null)
                    audioSource.PlayOneShot(whooshSound);
            }

            // Trigger slash splash saat bergerak cepat (min velocity 1.5 unit/s)
            if (slashSplash != null && velocity > 1.5f && slashCooldown <= 0f)
            {
                // Arahkan partikel sesuai arah gerakan tangan
                Vector3 moveDir = (currentPosition - previousPosition).normalized;
                if (moveDir != Vector3.zero)
                    slashSplash.transform.rotation = Quaternion.LookRotation(moveDir, Vector3.forward);

                slashSplash.Play();
                slashCooldown = SLASH_INTERVAL; // Jeda 60ms sebelum burst berikutnya
            }
        }
        else
        {
            if (isSlicing)
            {
                isSlicing = false;
                if (bladeCollider != null) bladeCollider.enabled = false;
            }
        }

        previousPosition = currentPosition;
    }

    // Dipanggil dari ARBridgeClient saat tangan keluar/masuk
    public void ClearAllTrails()
    {
        if (allTrails == null) return;
        foreach (var t in allTrails)
            if (t != null) t.Clear();
    }
}
