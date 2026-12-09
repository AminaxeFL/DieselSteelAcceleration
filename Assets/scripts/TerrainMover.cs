using UnityEngine;
using UnityEngine.Audio; // Добавлено для работы с микшером

public class TerrainMover : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float gravity = 18f;
    [SerializeField] private float bounciness = 0.45f;
    [SerializeField] private float minBounceSpeed = 1.2f;
    [SerializeField] private float slopeSampleOffset = 0.2f;
    [SerializeField] private float rollSpinSpeed = 180f;
    [SerializeField] private bool spinInsteadOfTilt = false;
    [SerializeField] private Sprite[] walkSprites = new Sprite[6];
    [SerializeField] private float walkFps = 8f;
    [SerializeField] private Sprite dieSprite;
    [SerializeField] private Sprite[] goreSprites = new Sprite[4];
    [SerializeField] private float hitGoreChance = 0.35f;
    [SerializeField] private GameObject bloodPrefab;
    [SerializeField] private AudioClip alwaysHitClip;
    [SerializeField] private AudioClip[] randomHitClips = new AudioClip[5];
    [SerializeField] private float hitVolume = 1f;
    [SerializeField] private float dieLaunchSpeed = 11f;
    [SerializeField] private float minDieAngle = 15f;
    [SerializeField] private float maxDieAngle = 40f;
    [SerializeField] private float dieGroundFriction = 18f;
    [SerializeField] private float dieSpinMin = -540f;
    [SerializeField] private float dieSpinMax = -240f;
    [SerializeField] private float dieFadeDelay = 0.5f;
    [SerializeField] private float dieFadeDuration = 0.8f;
    [SerializeField] private float cashReward = 2f;
    [SerializeField] private float carDamageAmount = 25f;
    [SerializeField] private AudioMixerGroup sfxMixerGroup;
    private AudioSource sfxSource;

    private TerrainGenerator terrain;
    private Transform follow;
    private BoxCollider2D boxCollider;
    private SpriteRenderer spriteRenderer;
    private float despawnBehindDistance;
    private float velocityX;
    private float velocityY;
    private float dieSpinSpeed;
    private float deadTimer;
    private float halfHeight;
    private float animTimer;
    private bool dead;

    public void Init(TerrainGenerator terrainGenerator, Transform targetFollow, float despawnDistance)
    {
        terrain = terrainGenerator;
        follow = targetFollow;
        despawnBehindDistance = despawnDistance;
    }

    private void Awake()
    {
        boxCollider = GetComponent<BoxCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        halfHeight = boxCollider.size.y * 0.5f * Mathf.Abs(transform.lossyScale.y);


        sfxSource = GetComponent<AudioSource>();
        sfxSource = gameObject.AddComponent<AudioSource>();

        sfxSource.playOnAwake = false;
        sfxSource.spatialBlend = 0f;
        sfxSource.rolloffMode = AudioRolloffMode.Linear;

            sfxSource.outputAudioMixerGroup = sfxMixerGroup;
    }

    private void Update()
    {
        float dt = Time.deltaTime;

        if (dead)
        {
            UpdateDeadPhysics(dt);
            return;
        }

        Vector3 pos = transform.position;

        float prevGroundY = terrain.HeightAt(pos.x) + halfHeight;
        bool wasGrounded = pos.y <= prevGroundY + 0.02f;

        pos.x -= moveSpeed * dt;

        float nextGroundY = terrain.HeightAt(pos.x) + halfHeight;
        float groundSlope = (nextGroundY - prevGroundY) / Mathf.Max(moveSpeed * dt, 0.0001f);

        if (wasGrounded && velocityY <= 0f)
        {
            float slopeVelY = -moveSpeed * groundSlope;
            if (slopeVelY < velocityY)
                velocityY = slopeVelY;
        }

        velocityY -= gravity * dt;
        pos.y += velocityY * dt;

        if (pos.y <= nextGroundY)
        {
            pos.y = nextGroundY;

            if (-velocityY > minBounceSpeed)
                velocityY = -velocityY * bounciness;
            else
                velocityY = 0f;
        }

        transform.position = pos;

        if (spinInsteadOfTilt)
        {
            transform.Rotate(0f, 0f, rollSpinSpeed * dt);
        }
        else
        {
            float hL = terrain.HeightAt(pos.x - slopeSampleOffset);
            float hR = terrain.HeightAt(pos.x + slopeSampleOffset);
            float angle = Mathf.Atan2(hR - hL, slopeSampleOffset * 2f) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        if (walkSprites.Length > 0)
        {
            animTimer += dt * walkFps;
            int frame = Mathf.FloorToInt(animTimer) % walkSprites.Length;
            spriteRenderer.sprite = walkSprites[frame];
        }

        if (pos.x < follow.position.x - despawnBehindDistance)
            Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!dead && other.transform.root.CompareTag("Player"))
            Kill(other.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!dead && collision.transform.root.CompareTag("Player"))
            Kill(collision.gameObject);
    }

    private void UpdateDeadPhysics(float dt)
    {
        Vector3 pos = transform.position;
        velocityY -= gravity * dt;
        pos.x += velocityX * dt;
        pos.y += velocityY * dt;

        float groundY = terrain.HeightAt(pos.x) + halfHeight;
        bool grounded = pos.y <= groundY;

        if (grounded)
        {
            pos.y = groundY;
            velocityY = -velocityY > minBounceSpeed ? -velocityY * bounciness : 0f;
            velocityX = Mathf.MoveTowards(velocityX, 0f, dieGroundFriction * dt);
        }

        transform.position = pos;

        float spinFactor = grounded ? Mathf.Clamp01(Mathf.Abs(velocityX) / Mathf.Max(dieLaunchSpeed, 0.01f)) : 1f;
        transform.Rotate(0f, 0f, dieSpinSpeed * spinFactor * dt);

        deadTimer += dt;
        if (deadTimer > dieFadeDelay)
        {
            float fadeT = Mathf.Clamp01((deadTimer - dieFadeDelay) / Mathf.Max(dieFadeDuration, 0.01f));
            float alpha = 1f - Mathf.Floor(fadeT * 5f) / 5f;
            Color c = spriteRenderer.color;
            c.a = alpha;
            spriteRenderer.color = c;

            if (fadeT >= 1f)
            {
                Destroy(gameObject);
                return;
            }
        }

        if (pos.x < follow.position.x - despawnBehindDistance)
            Destroy(gameObject);
    }

    private void Kill(GameObject hitObject)
    {
        dead = true;
        deadTimer = 0f;
        boxCollider.enabled = false;
        spriteRenderer.sprite = dieSprite;
        Money.Instance.AddMoney(cashReward);
        CameraFollow.Instance.Shake();

        CarDamage carDamage = hitObject.transform.root.GetComponentInChildren<CarDamage>();
        carDamage.Damage(carDamageAmount);

        if (alwaysHitClip)
            sfxSource.PlayOneShot(alwaysHitClip, hitVolume);

        if (randomHitClips.Length > 0)
        {
            AudioClip clip = randomHitClips[Random.Range(0, randomHitClips.Length)];
            if (clip)
                sfxSource.PlayOneShot(clip, hitVolume);
        }

        GameObject blood = Instantiate(bloodPrefab, transform.position, Quaternion.identity);
        blood.AddComponent<BloodBoomEffect>();

        if (carDamage.hp <= 0f)
        {
            SpawnGore();
            Destroy(gameObject);
            return;
        }

        if (goreSprites.Length > 2 && Random.value < hitGoreChance)
            SpawnGorePiece(goreSprites[2], 2);

        float angleRad = Random.Range(minDieAngle, maxDieAngle) * Mathf.Deg2Rad;
        velocityX = Mathf.Cos(angleRad) * dieLaunchSpeed;
        velocityY = Mathf.Sin(angleRad) * dieLaunchSpeed;
        dieSpinSpeed = Random.Range(dieSpinMin, dieSpinMax);
    }

    private void SpawnGore()
    {
        for (int i = 0; i < goreSprites.Length; i++)
            SpawnGorePiece(goreSprites[i], i);
    }

    private void SpawnGorePiece(Sprite sprite, int index)
    {
        float angleRad = Random.Range(15f, 75f) * Mathf.Deg2Rad;
        float speed = dieLaunchSpeed * Random.Range(0.75f, 1.35f);
        float spin = Random.Range(-640f, 640f);

        GameObject go = new GameObject("Gore_" + index);
        go.transform.position = transform.position;
        GorePiece piece = go.AddComponent<GorePiece>();
        piece.Init(
            terrain,
            sprite,
            spriteRenderer.sortingOrder,
            transform.localScale,
            Mathf.Cos(angleRad) * speed,
            Mathf.Sin(angleRad) * speed,
            spin,
            gravity,
            bounciness,
            minBounceSpeed,
            dieGroundFriction,
            dieFadeDelay,
            dieFadeDuration
        );
    }
}