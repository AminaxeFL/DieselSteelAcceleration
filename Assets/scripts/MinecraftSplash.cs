using TMPro;
using UnityEngine;

public class MinecraftSplash : MonoBehaviour
{
    [SerializeField] private TMP_Text splashText;
    [SerializeField] private string[] texts = new string[0];
    [SerializeField] private float minScale = 1f;
    [SerializeField] private float maxScale = 1.12f;
    [SerializeField] private float speed = 4f;
    [SerializeField] private float tiltAngle = -20f;
    [SerializeField] private bool keepStartRotation = false;
    [SerializeField] private float floatAmount = 0.06f;
    [SerializeField] private float floatSpeed = 0.7f;
    [SerializeField] private float swayAngle = 2.5f;

    private Vector3 baseScale;
    private Vector3 startPosition;
    private Quaternion baseRotation;
    private float seedX;
    private float seedY;
    private float seedRot;

    private void Awake()
    {
        if (!splashText)
            splashText = GetComponent<TMP_Text>();

        if (texts.Length > 0)
            splashText.text = texts[Random.Range(0, texts.Length)];

        baseScale = transform.localScale;
        startPosition = transform.localPosition;
        baseRotation = keepStartRotation ? transform.localRotation : Quaternion.Euler(0f, 0f, tiltAngle);
        transform.localRotation = baseRotation;

        seedX = Random.Range(0f, 100f);
        seedY = Random.Range(0f, 100f);
        seedRot = Random.Range(0f, 100f);
    }

    private void Update()
    {
        float t = Mathf.Abs(Mathf.Sin(Time.unscaledTime * speed));
        transform.localScale = baseScale * Mathf.Lerp(minScale, maxScale, t);

        float floatTime = Time.unscaledTime * floatSpeed;
        float offsetX = (Mathf.PerlinNoise(seedX, floatTime) * 2f - 1f) * floatAmount;
        float offsetY = (Mathf.PerlinNoise(seedY, floatTime) * 2f - 1f) * floatAmount;
        float sway = (Mathf.PerlinNoise(seedRot, floatTime) * 2f - 1f) * swayAngle;

        transform.localPosition = startPosition + new Vector3(offsetX, offsetY, 0f);
        transform.localRotation = baseRotation * Quaternion.Euler(0f, 0f, sway);
    }
}
