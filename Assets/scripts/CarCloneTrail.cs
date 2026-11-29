using UnityEngine;
using UnityEngine.SceneManagement;

public class CarCloneTrail : MonoBehaviour
{
    [SerializeField] private float minTrailSpeed = 20f;
    [SerializeField] private float fullTrailSpeed = 55f;
    [SerializeField] private float minSpawnInterval = 0.035f;
    [SerializeField] private float maxSpawnInterval = 0.06f;
    [SerializeField] private float fadeDuration = 0.28f;
    [SerializeField] private float minStartAlpha = 0.25f;
    [SerializeField] private float maxStartAlpha = 0.85f;
    [SerializeField] private int sortingOrderOffset = -10;
    [SerializeField] private int poolSize = 14;

    private struct Ghost
    {
        public GameObject Root;
        public SpriteRenderer[] Renderers;
        public Color[] BaseColors;
        public float Elapsed;
        public bool Active;
    }

    private Ghost[] pool;
    private WheelSpinner car;
    private SpriteRenderer[] sourceRenderers;
    private float spawnTimer;
    private int nextPoolIndex;

    private void Awake()
    {
        car = GetComponent<WheelSpinner>();
        sourceRenderers = transform.root.GetComponentsInChildren<SpriteRenderer>(true);
        InitPool();
    }

    private void InitPool()
    {
        pool = new Ghost[poolSize];

        for (int p = 0; p < poolSize; p++)
            pool[p] = CreateGhostSlot();
    }

    private Ghost CreateGhostSlot()
    {
        GameObject root = new GameObject("CarClone");
        root.SetActive(false);

        SpriteRenderer[] renderers = new SpriteRenderer[sourceRenderers.Length];
        for (int i = 0; i < sourceRenderers.Length; i++)
        {
            string partName = sourceRenderers[i] ? sourceRenderers[i].name : "Part";
            GameObject part = new GameObject(partName);
            part.transform.SetParent(root.transform, false);
            renderers[i] = part.AddComponent<SpriteRenderer>();
        }

        return new Ghost
        {
            Root = root,
            Renderers = renderers,
            BaseColors = new Color[sourceRenderers.Length]
        };
    }

    private void Update()
    {
        UpdateGhosts();

        if (SceneManager.GetActiveScene().name == "garageScene")
            return;

        float speed = car.Chassis.linearVelocity.magnitude;
        if (speed < minTrailSpeed)
        {
            spawnTimer = 0f;
            return;
        }

        float speed01 = Mathf.Clamp01((speed - minTrailSpeed) / (fullTrailSpeed - minTrailSpeed));
        spawnTimer -= Time.deltaTime;
        if (spawnTimer > 0f)
            return;

        spawnTimer = Mathf.Lerp(maxSpawnInterval, minSpawnInterval, speed01);
        SpawnGhost(Mathf.Lerp(minStartAlpha, maxStartAlpha, speed01));
    }

    private void SpawnGhost(float alphaMultiplier)
    {
        int index = nextPoolIndex;
        nextPoolIndex = (nextPoolIndex + 1) % poolSize;

        Ghost ghost = pool[index];
        if (!ghost.Root)
            ghost = CreateGhostSlot();

        ghost.Elapsed = 0f;
        ghost.Active = true;
        ghost.Root.SetActive(true);

        for (int i = 0; i < sourceRenderers.Length; i++)
        {
            SpriteRenderer src = sourceRenderers[i];
            SpriteRenderer dst = ghost.Renderers[i];

            if (!src || !src.enabled || !src.gameObject.activeInHierarchy)
            {
                dst.enabled = false;
                continue;
            }

            dst.enabled = true;
            dst.transform.SetPositionAndRotation(src.transform.position, src.transform.rotation);
            dst.transform.localScale = src.transform.lossyScale;
            dst.sprite = src.sprite;
            dst.flipX = src.flipX;
            dst.flipY = src.flipY;
            dst.sortingLayerID = src.sortingLayerID;
            dst.sortingOrder = src.sortingOrder + sortingOrderOffset;

            Color c = src.color;
            c.a *= alphaMultiplier;
            dst.color = c;
            ghost.BaseColors[i] = c;
        }

        pool[index] = ghost;
    }

    private void UpdateGhosts()
    {
        for (int i = 0; i < pool.Length; i++)
        {
            if (!pool[i].Active)
                continue;

            if (!pool[i].Root)
            {
                pool[i].Active = false;
                continue;
            }

            pool[i].Elapsed += Time.deltaTime;

            if (pool[i].Elapsed >= fadeDuration)
            {
                pool[i].Active = false;
                pool[i].Root.SetActive(false);
                continue;
            }

            float fade = 1f - pool[i].Elapsed / fadeDuration;
            SpriteRenderer[] renderers = pool[i].Renderers;
            Color[] baseColors = pool[i].BaseColors;

            for (int j = 0; j < renderers.Length; j++)
            {
                if (!renderers[j].enabled)
                    continue;

                Color c = baseColors[j];
                c.a *= fade;
                renderers[j].color = c;
            }
        }
    }

    private void OnDestroy()
    {
        for (int i = 0; i < pool.Length; i++)
        {
            if (pool[i].Root)
                Destroy(pool[i].Root);
        }
    }
}
