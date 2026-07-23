using UnityEngine;

public class Fruit : MonoBehaviour
{
    public enum ObjectType { Fruit, Bomb, Golden }

    [Header("General Settings")]
    public ObjectType type        = ObjectType.Fruit;
    public string     fruitName   = "Watermelon";
    public int        points      = 10;
    public string     nutritionFact = "Vitamin C +10!";
    public Color      splashColor = Color.red;

    [Header("Sliced Prefabs (For Fruit only)")]
    public GameObject slicedPrefab;

    [Header("VFX Prefabs")]
    public GameObject sliceParticlePrefab;
    public GameObject explosionParticlePrefab;
    public GameObject bioSlicePrefab;

    private Rigidbody2D rb;
    private GameManager gameManager;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        // Cache sekali, bukan FindObjectOfType tiap frame (fix performa!)
        gameManager = FindObjectOfType<GameManager>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<Blade>() != null) Slice();
    }

    private void Slice()
    {
        if (type == ObjectType.Bomb)
        {
            if (explosionParticlePrefab != null)
                Instantiate(explosionParticlePrefab, transform.position, Quaternion.identity);

            CameraShake shaker = Camera.main.GetComponent<CameraShake>();
            if (shaker != null) shaker.TriggerShake(0.8f, 0.4f);

            gameManager?.OnBombHit();
            Destroy(gameObject);
        }
        else if (type == ObjectType.Golden)
        {
            // Spawn belahan buah dengan gaya terpisah
            if (slicedPrefab != null)
            {
                GameObject slicedInstance = Instantiate(slicedPrefab, transform.position, transform.rotation);
                Rigidbody2D[] slices = slicedInstance.GetComponentsInChildren<Rigidbody2D>();
                foreach (Rigidbody2D sliceRb in slices)
                {
                    float randomDirX = Random.Range(-3f, 3f);
                    float forceY     = Random.Range(1f, 3f);
                    if (rb != null && !rb.isKinematic) sliceRb.velocity = rb.velocity;
                    sliceRb.AddForce(new Vector2(randomDirX, forceY), ForceMode2D.Impulse);
                    sliceRb.AddTorque(Random.Range(-10f, 10f), ForceMode2D.Impulse);
                    Destroy(sliceRb.gameObject, 3f);
                }
                Destroy(slicedInstance, 3f);
            }

            // Partikel jus berwarna emas berkilau!
            if (sliceParticlePrefab != null)
            {
                GameObject splash = Instantiate(sliceParticlePrefab, transform.position, Quaternion.identity);
                var mainModule = splash.GetComponent<ParticleSystem>()?.main;
                if (mainModule.HasValue)
                {
                    var m = mainModule.Value;
                    m.startColor = new Color(1f, 0.85f, 0f); // Emas
                }
                Destroy(splash, 2f);
            }

            // Hologram info nutrisi emas
            if (bioSlicePrefab != null)
            {
                GameObject bio = Instantiate(bioSlicePrefab, transform.position, Quaternion.identity);
                bio.GetComponent<BioSliceUI>()?.SetText("★ GOLDEN FREEZE ★");
            }

            gameManager?.OnGoldenFruitSliced(points, transform.position);
            Destroy(gameObject);
        }
        else
        {
            // Spawn belahan buah dengan gaya terpisah
            if (slicedPrefab != null)
            {
                GameObject slicedInstance = Instantiate(slicedPrefab, transform.position, transform.rotation);
                Rigidbody2D[] slices = slicedInstance.GetComponentsInChildren<Rigidbody2D>();
                foreach (Rigidbody2D sliceRb in slices)
                {
                    float randomDirX = Random.Range(-3f, 3f);
                    float forceY     = Random.Range(1f, 3f);
                    // Guard: hanya warisi velocity jika rb tidak kinematik
                    if (rb != null && !rb.isKinematic) sliceRb.velocity = rb.velocity;
                    sliceRb.AddForce(new Vector2(randomDirX, forceY), ForceMode2D.Impulse);
                    sliceRb.AddTorque(Random.Range(-10f, 10f), ForceMode2D.Impulse);
                    Destroy(sliceRb.gameObject, 3f);
                }
                Destroy(slicedInstance, 3f);
            }

            // Partikel jus berwarna
            if (sliceParticlePrefab != null)
            {
                GameObject splash = Instantiate(sliceParticlePrefab, transform.position, Quaternion.identity);
                var mainModule = splash.GetComponent<ParticleSystem>()?.main;
                if (mainModule.HasValue)
                {
                    var m = mainModule.Value;
                    m.startColor = splashColor;
                }
                Destroy(splash, 2f);
            }

            // Hologram info nutrisi
            if (bioSlicePrefab != null)
            {
                GameObject bio = Instantiate(bioSlicePrefab, transform.position, Quaternion.identity);
                bio.GetComponent<BioSliceUI>()?.SetText(nutritionFact);
            }

            gameManager?.OnFruitSliced(points, transform.position);
            Destroy(gameObject);
        }
    }

    void Update()
    {
        // Hapus objek jika jatuh di bawah layar
        if (transform.position.y < -7f)
        {
            // Feedback MISS saat buah nyata jatuh tanpa ditebas
            if (type == ObjectType.Fruit && gameManager != null && gameManager.isPlaying
                && fruitName != "StartFruit")
            {
                gameManager.OnFruitMissed(transform.position);
            }
            Destroy(gameObject);
        }
    }
}
