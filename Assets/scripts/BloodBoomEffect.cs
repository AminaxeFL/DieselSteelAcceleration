using UnityEngine;

public class BloodBoomEffect : MonoBehaviour
{
    [SerializeField] private float duration = 0.45f;
    [SerializeField] private float progressStep = 0.2f;

    private static readonly int ProgressId = Shader.PropertyToID("_Progress");
    private static readonly int SeedId = Shader.PropertyToID("_Seed");

    private SpriteRenderer spriteRenderer;
    private MaterialPropertyBlock block;
    private float elapsed;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        block = new MaterialPropertyBlock();

        spriteRenderer.GetPropertyBlock(block);
        block.SetFloat(ProgressId, 0f);
        block.SetFloat(SeedId, Random.Range(1f, 1000f));
        spriteRenderer.SetPropertyBlock(block);
    }

    private void Update()
    {
        elapsed += Time.deltaTime;
        float rawProgress = Mathf.Clamp01(elapsed / Mathf.Max(duration, 0.01f));
        float steppedProgress = Mathf.Floor(rawProgress / progressStep) * progressStep;

        spriteRenderer.GetPropertyBlock(block);
        block.SetFloat(ProgressId, steppedProgress);
        spriteRenderer.SetPropertyBlock(block);

        if (rawProgress >= 1f)
            Destroy(gameObject);
    }
}
