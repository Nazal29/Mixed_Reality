using UnityEngine;

public class BioSliceUI : MonoBehaviour
{
    public TextMesh textMesh;
    public float floatSpeed = 1.5f;
    public float fadeDuration = 1.5f;

    private Color startColor;
    private float timer = 0f;

    void Start()
    {
        if (textMesh == null) textMesh = GetComponent<TextMesh>();
        if (textMesh != null)
        {
            startColor = textMesh.color;
        }
        
        // Sedikit geser acak agar efek tumpukan tulisan tidak bertumpuk pas
        transform.position += new Vector3(Random.Range(-0.5f, 0.5f), Random.Range(-0.2f, 0.2f), 0);
    }

    void Update()
    {
        // Melayang ke atas
        transform.Translate(Vector3.up * floatSpeed * Time.deltaTime);

        // Memudar
        timer += Time.deltaTime;
        if (textMesh != null)
        {
            float alpha = Mathf.Lerp(1f, 0f, timer / fadeDuration);
            textMesh.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
        }

        if (timer >= fadeDuration)
        {
            Destroy(gameObject);
        }
    }

    public void SetText(string text)
    {
        if (textMesh == null) textMesh = GetComponent<TextMesh>();
        if (textMesh != null)
        {
            textMesh.text = text;
        }
    }
}
