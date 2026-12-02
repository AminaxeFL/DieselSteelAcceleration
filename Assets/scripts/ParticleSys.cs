using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using System.Collections.Generic;

public class ParticleSys : MonoBehaviour
{
    private const float MinRate = 0.01f;
    private const float MinLifetime = 0.01f;
    private const string ShaderName = "Diesel/Smoke2D";
    private static readonly int PixelSizeId = Shader.PropertyToID("_PixelSize");
    [SerializeField] private Material smokeMaterialAsset;

    public float partRate = 2.5f;
    public int partMax = 2000;
    public float startSpeed = 1.7f;
    public float drag = 3f;
    public float lifetime = 0.3f;
    public float sizeX = 0.025f;
    public float sizeY = 0.025f;
    public Color startColor = new Color(0.18867922f, 0.18867922f, 0.18867922f, 0.047058824f);
    public Color endColor = new Color(0.20125782f, 0.20125782f, 0.20125782f, 0f);
    public int fadeSteps = 16;
    public float colorJitter = 0.6f;
    public float spawnRadius = 0.025f;
    public float spreadUp = 25f;
    public float spreadSide = 20f;
    public float spreadExp = 8f;
    public float spreadExpMax = 8f;
    public int pixelSize = 4;
    public Vector3 baseDirection = new Vector3(-1f, 0f, 0f);
    public float alphaAtRest = 1f;
    public float alphaAtMaxSpeed = 0f;
    public float speedForMinAlpha = 40f;

    private struct Particle
    {
        public Vector3 position;
        public Vector3 velocity;
        public float life;
        public Color from;
        public Color to;
        public Color color;
    }

    private Particle[] particles = new Particle[0];
    private int activeCount;
    private int pooledMax;
    private float partTimer;
    private float spreadScale = 1f;
    private float speedAlpha = 1f;
    private Vector3 prevEmitterPos;

    private Material squareMaterial;
    private bool pixelSizeSupported;
    private int lastPixelSize = -1;

    private Mesh mesh;
    private MeshRenderer meshRenderer;
    private GameObject meshGO;

    private List<Vector3> verts = new List<Vector3>();
    private List<Vector2> uvs = new List<Vector2>();
    private List<Color> cols = new List<Color>();
    private List<int> triList = new List<int>();

    private CarSorting sorting;
    private int smokeOrder;
    private WheelSpinner car;
    private bool inGarage;

    private Vector3 cachedBaseDir;
    private Quaternion cachedRot = Quaternion.identity;
    private bool rotValid;

    private static readonly Vector2 UV00 = new Vector2(0f, 0f);
    private static readonly Vector2 UV10 = new Vector2(1f, 0f);
    private static readonly Vector2 UV01 = new Vector2(0f, 1f);
    private static readonly Vector2 UV11 = new Vector2(1f, 1f);

    private void Start()
    {
        sorting = transform.parent != null ? transform.parent.GetComponent<CarSorting>() : null;
        car = transform.parent != null ? transform.parent.GetComponent<WheelSpinner>() : null;
        smokeOrder = sorting != null ? sorting.SmokeSortingOrder : 0;
        inGarage = SceneManager.GetActiveScene().name == "garageScene";

        CreateMaterial();
        if (squareMaterial == null) return;

        CreateMeshRenderer();
        EnsurePool();

        prevEmitterPos = transform.position;
        speedAlpha = alphaAtRest;
    }

    private void Update()
    {
        if (squareMaterial == null || mesh == null || meshRenderer == null) return;

        EnsurePool();

        float life = Mathf.Max(lifetime, MinLifetime);
        float dt = Time.deltaTime;
        Vector3 emitterPos = transform.position;
        if (pixelSizeSupported && pixelSize != lastPixelSize)
        {
            squareMaterial.SetFloat(PixelSizeId, pixelSize);
            lastPixelSize = pixelSize;
        }

        if ((emitterPos - prevEmitterPos).sqrMagnitude > 1e4f)
            prevEmitterPos = emitterPos;

        float step = Mathf.Max(dt, 1e-6f);
        float emitterSpeed = (emitterPos - prevEmitterPos).magnitude / step;

        spreadScale = Mathf.Clamp(Mathf.Exp(spreadExp * emitterSpeed), 1f, spreadExpMax);
        speedAlpha = Mathf.Lerp(alphaAtRest, alphaAtMaxSpeed,
            Mathf.Clamp01(emitterSpeed / Mathf.Max(speedForMinAlpha, 0.01f)));

        bool canEmit = car != null && car.Fuel01 > 0.001f && (!inGarage || GarageDrive.EngineStarted);
        if (canEmit)
        {
            float rate = Mathf.Max(partRate, MinRate);
            float interval = 1f / rate;
            float start = partTimer;
            partTimer += dt;
            float next = interval;

            while (partTimer >= next)
            {
                float frac = Mathf.Clamp01((next - start) / step);
                SpawnOne(life, Vector3.Lerp(prevEmitterPos, emitterPos, frac));
                next += interval;
            }
            partTimer -= next - interval;
        }
        else
        {
            partTimer = 0f;
        }

        UpdateParticles(life, dt);
        BuildMesh();
        prevEmitterPos = emitterPos;
    }

    private void UpdateParticles(float life, float dt)
    {
        float dragFactor = Mathf.Max(0f, 1f - drag * dt);
        int steps = Mathf.Max(fadeSteps, 1);
        float invLife = 1f / life;

        int i = 0;
        while (i < activeCount)
        {
            float nl = particles[i].life - dt;
            if (nl <= 0f)
            {
                activeCount--;
                particles[i] = particles[activeCount];
                continue;
            }

            ref Particle p = ref particles[i];
            p.life = nl;

            Vector3 flat = new Vector3(p.velocity.x, p.velocity.y, 0f);
            if (flat.sqrMagnitude > 1e-6f)
            {
                Vector3 along = flat.normalized;
                Vector3 side = new Vector3(-along.y, along.x, 0f);
                p.velocity += side * (Random.Range(-spreadUp, spreadUp) * spreadScale * dt);
                p.velocity += along * (Random.Range(-spreadSide, spreadSide) * spreadScale * dt);
            }

            p.velocity *= dragFactor;
            p.position += p.velocity * dt;

            float progress = Mathf.Clamp01(1f - nl * invLife);
            float t = steps > 1
                ? Mathf.Clamp01(Mathf.Floor(progress * steps) / (steps - 1f))
                : progress;
            Color c = Color.LerpUnclamped(p.from, p.to, t);
            c.a *= speedAlpha;
            p.color = c;

            i++;
        }
    }

    private void SpawnOne(float life, Vector3 spawnPos)
    {
        if (activeCount >= particles.Length)
            return;
        if (!rotValid || baseDirection != cachedBaseDir)
        {
            cachedBaseDir = baseDirection;
            Vector3 dir = baseDirection.sqrMagnitude > 1e-8f ? baseDirection.normalized : Vector3.forward;
            cachedRot = Quaternion.FromToRotation(Vector3.forward, dir);
            rotValid = true;
        }

        float aRad = Random.Range(4f, 5.5f) * Mathf.Deg2Rad;
        float rRad = Random.Range(0f, 360f) * Mathf.Deg2Rad;
        float sa = Mathf.Sin(aRad);
        Vector3 localOffset = new Vector3(sa * Mathf.Cos(rRad), sa * Mathf.Sin(rRad), Mathf.Cos(aRad));
        Vector3 worldDir = (cachedRot * localOffset).normalized;

        Color from = Jitter(startColor);
        Color c = from; c.a *= speedAlpha;

        particles[activeCount++] = new Particle
        {
            position = spawnPos + Perpendicular(worldDir) * Random.Range(-spawnRadius, spawnRadius),
            velocity = worldDir * startSpeed,
            life = life,
            from = from,
            to = Jitter(endColor),
            color = c
        };
    }

    private void BuildMesh()
    {
        if (activeCount == 0)
        {
            if (meshRenderer.enabled) meshRenderer.enabled = false;
            return;
        }

        verts.Clear(); uvs.Clear(); cols.Clear(); triList.Clear();

        Vector3 hr = Vector3.right * (sizeX * 0.5f);
        Vector3 hu = Vector3.up * (sizeY * 0.5f);
        Vector3 o0 = -hr - hu, o1 = hr - hu, o2 = -hr + hu, o3 = hr + hu;

        for (int i = 0; i < activeCount; i++)
        {
            Vector3 pos = particles[i].position;
            Color c = particles[i].color;

            verts.Add(pos + o0); verts.Add(pos + o1);
            verts.Add(pos + o2); verts.Add(pos + o3);
            uvs.Add(UV00); uvs.Add(UV10); uvs.Add(UV01); uvs.Add(UV11);
            cols.Add(c); cols.Add(c); cols.Add(c); cols.Add(c);

            int v = i * 4;
            triList.Add(v); triList.Add(v + 2); triList.Add(v + 1);
            triList.Add(v + 1); triList.Add(v + 2); triList.Add(v + 3);
        }
        mesh.SetVertices(verts);
        mesh.SetUVs(0, uvs);
        mesh.SetColors(cols);
        mesh.SetTriangles(triList, 0, true);

        if (!meshRenderer.enabled) meshRenderer.enabled = true;
    }

    private static Vector3 Perpendicular(Vector3 dir)
    {
        Vector3 side = Vector3.Cross(dir, Vector3.up);
        if (side.sqrMagnitude < 1e-6f)
            side = Vector3.Cross(dir, Vector3.right);
        side.Normalize();
        return Vector3.Cross(side, dir).normalized;
    }

    private Color Jitter(Color c)
    {
        if (colorJitter <= 0f)
            return c;
        float k = 1f + Random.Range(-colorJitter, colorJitter);
        return new Color(Mathf.Clamp01(c.r * k), Mathf.Clamp01(c.g * k), Mathf.Clamp01(c.b * k), c.a);
    }

    private void EnsurePool()
    {
        int wanted = Mathf.Max(partMax, 0);
        if (pooledMax == wanted)
            return;

        activeCount = 0;
        particles = new Particle[wanted];
        verts = new List<Vector3>(wanted * 4);
        uvs = new List<Vector2>(wanted * 4);
        cols = new List<Color>(wanted * 4);
        triList = new List<int>(wanted * 6);

        pooledMax = wanted;
        partTimer = 0f;
    }

    private void CreateMaterial()
    {
        if (smokeMaterialAsset != null && smokeMaterialAsset.shader != null)
        {
            squareMaterial = new Material(smokeMaterialAsset);
        }
        else
        {
            Shader shader = Shader.Find(ShaderName);
            squareMaterial = new Material(shader);
        }

        pixelSizeSupported = squareMaterial.HasProperty(PixelSizeId);
    }

    private void CreateMeshRenderer()
    {
        meshGO = new GameObject("SmokeMesh");
        meshGO.hideFlags = HideFlags.HideInHierarchy;
        meshGO.transform.position = Vector3.zero;

        mesh = new Mesh { name = "SmokeMesh" };
        mesh.MarkDynamic();

        var mf = meshGO.AddComponent<MeshFilter>();
        mf.sharedMesh = mesh;

        meshRenderer = meshGO.AddComponent<MeshRenderer>();
        meshRenderer.sharedMaterial = squareMaterial;
        meshRenderer.sortingOrder = smokeOrder;
        meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
        meshRenderer.receiveShadows = false;
        meshRenderer.lightProbeUsage = LightProbeUsage.Off;
        meshRenderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
        meshRenderer.enabled = false;
    }

    private void OnDisable()
    {
        if (meshRenderer != null) meshRenderer.enabled = false;
    }

    private void OnDestroy()
    {
        ReleaseObject(meshGO);
        ReleaseObject(mesh);
        ReleaseObject(squareMaterial);
    }

    private static void ReleaseObject(Object obj)
    {
        if (obj == null) return;
        if (Application.isPlaying) Destroy(obj);
        else DestroyImmediate(obj);
    }
}