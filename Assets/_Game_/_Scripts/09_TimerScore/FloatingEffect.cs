using TMPro;
using UnityEngine;

public class FloatingEffect : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 50f;
    [SerializeField] private float fadeDuration = 1.5f;
    [SerializeField] private float floatDuration = 2f;

    private TextMeshProUGUI textMesh;
    private float timer;
    private Color startColor;

    private void Awake()
    {
        textMesh = GetComponentInChildren<TextMeshProUGUI>();
        if (textMesh != null)
        {
            startColor = textMesh.color;
        }
    }

    private void Start()
    {
        Destroy(gameObject, floatDuration);
    }

    private void Update()
    {
        timer += Time.deltaTime;

        // Move up
        transform.position += Vector3.up * moveSpeed * Time.deltaTime;

        // Fade out
        if (textMesh != null)
        {
            float alpha = Mathf.Lerp(1, 0, timer / fadeDuration);
            textMesh.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
        }
    }

    public void SetText(string text, Color color)
    {
        if (textMesh == null) textMesh = GetComponentInChildren<TextMeshProUGUI>();
        if (textMesh != null)
        {
            textMesh.text = text;
            textMesh.color = color;
            startColor = color;
        }
    }
}
