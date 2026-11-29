using UnityEngine;

public class GorePiece : MonoBehaviour
{
    private TerrainGenerator terrain;
    private SpriteRenderer spriteRenderer;
    private float velocityX;
    private float velocityY;
    private float spinSpeed;
    private float gravity;
    private float bounciness;
    private float minBounceSpeed;
    private float groundFriction;
    private float fadeDelay;
    private float fadeDuration;
    private float halfHeight;
    private float timer;

    public void Init(
        TerrainGenerator terrainGenerator,
        Sprite sprite,
        int sortingOrder,
        Vector3 scale,
        float velX,
        float velY,
        float spin,
        float grav,
        float bounce,
        float minBounce,
        float friction,
        float delay,
        float fadeTime)
    {
        terrain = terrainGenerator;
        velocityX = velX;
        velocityY = velY;
        spinSpeed = spin;
        gravity = grav;
        bounciness = bounce;
        minBounceSpeed = minBounce;
        groundFriction = friction;
        fadeDelay = delay;
        fadeDuration = fadeTime;

        transform.localScale = scale;
        spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = sprite;
        spriteRenderer.sortingOrder = sortingOrder;
        halfHeight = sprite.bounds.extents.y * Mathf.Abs(scale.y);
    }

    private void Update()
    {
        float dt = Time.deltaTime;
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
            velocityX = Mathf.MoveTowards(velocityX, 0f, groundFriction * dt);
        }

        transform.position = pos;

        float spinFactor = grounded ? Mathf.Clamp01(Mathf.Abs(velocityX) / 8f) : 1f;
        transform.Rotate(0f, 0f, spinSpeed * spinFactor * dt);

        timer += dt;
        if (timer > fadeDelay)
        {
            float fadeT = Mathf.Clamp01((timer - fadeDelay) / Mathf.Max(fadeDuration, 0.01f));
            Color c = spriteRenderer.color;
            c.a = 1f - Mathf.Floor(fadeT * 5f) / 5f;
            spriteRenderer.color = c;

            if (fadeT >= 1f)
                Destroy(gameObject);
        }
    }
}
