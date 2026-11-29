using UnityEngine;

public class SpriteFloat : MonoBehaviour
{
    [SerializeField] private float moveAmount = 0.08f;
    [SerializeField] private float moveSpeed = 0.6f;
    [SerializeField] private float rotateAmount = 3f;
    [SerializeField] private float rotateSpeed = 0.5f;

    private Vector3 startPosition;
    private Quaternion startRotation;
    private float seedX;
    private float seedY;
    private float seedRot;

    private void Awake()
    {
        startPosition = transform.localPosition;
        startRotation = transform.localRotation;
        seedX = Random.Range(0f, 100f);
        seedY = Random.Range(0f, 100f);
        seedRot = Random.Range(0f, 100f);
    }

    private void Update()
    {
        float moveTime = Time.unscaledTime * moveSpeed;
        float offsetX = (Mathf.PerlinNoise(seedX, moveTime) * 2f - 1f) * moveAmount;
        float offsetY = (Mathf.PerlinNoise(seedY, moveTime) * 2f - 1f) * moveAmount;

        float rotTime = Time.unscaledTime * rotateSpeed;
        float rotZ = (Mathf.PerlinNoise(seedRot, rotTime) * 2f - 1f) * rotateAmount;

        transform.localPosition = startPosition + new Vector3(offsetX, offsetY, 0f);
        transform.localRotation = startRotation * Quaternion.Euler(0f, 0f, rotZ);
    }
}
