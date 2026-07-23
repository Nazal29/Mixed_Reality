using UnityEngine;

/// <summary>
/// Animasi melayang naik-turun (bobbing) untuk buah START di menu utama.
/// Juga menambahkan rotasi perlahan agar terlihat hidup.
/// </summary>
public class FruitBobAnimation : MonoBehaviour
{
    [Header("Bob Settings")]
    public float bobHeight = 0.3f;
    public float bobSpeed = 1.5f;

    [Header("Rotation Settings")]
    public float rotationSpeed = 30f;

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        // Gerakan naik-turun halus menggunakan sine wave
        float newY = startPos.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = new Vector3(startPos.x, newY, startPos.z);

        // Rotasi perlahan seperti melayang
        transform.Rotate(0f, 0f, rotationSpeed * Time.deltaTime);
    }
}
