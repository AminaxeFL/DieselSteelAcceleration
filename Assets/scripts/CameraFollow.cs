using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public static CameraFollow Instance { get; private set; }

    [SerializeField] private Transform target;
    [SerializeField] private Vector2 offset = new Vector2(0f, 0.7f);
    [SerializeField] private float frequency = 2.2f;
    [SerializeField] private float dampingRatio = 0.65f;
    [SerializeField] private float maxSpeed = 1000000f;
    [SerializeField] private float lookAheadDistance = 2.5f;
    [SerializeField] private float lookAheadSpeed = 12f;
    [SerializeField] private float baseSize = 0f;
    [SerializeField] private float zoomOut = 2f;
    [SerializeField] private float zoomSpeed = 5f;
    [SerializeField] private float zoomSmoothTime = 0.35f;
    [SerializeField] private float rotationFollow = 0f;
    [SerializeField] private float rotationSmoothTime = 1.5f;
    [SerializeField] private float introOffsetX = 15f;
    [SerializeField] private float introOffsetY = 0f;
    [SerializeField] private float introHoldTime = 0.6f;
    [SerializeField] private float introBlendTime = 1f;
    [SerializeField] private float introDownTime = 1.6f;
    [SerializeField] private float introZoomIn = 1.5f;
    [SerializeField] private float introZoomOutTime = 1.6f;
    [SerializeField] private float defaultShakeAmount = 0.18f;
    [SerializeField] private float defaultShakeDuration = 0.16f;
    [SerializeField] private float epicShakeAmount = 0.65f;
    [SerializeField] private float epicShakeDuration = 0.6f;
    [SerializeField] private float epicZoomIn = 2.0f;
    [SerializeField] private float epicTiltAngle = 7f;
    [SerializeField] private float epicDuration = 2.2f;

    private Camera cam;
    private Rigidbody2D targetBody;
    private Vector2 velocity;
    private float sizeVelocity;
    private float rotationVelocity;
    private float introTimer;
    private float introStartY;
    private float shakeTimer;
    private float shakeDuration;
    private float shakeAmount;
    private Vector2 lastShakeOffset;
    private float epicTimer;
    private float epicTiltSign = 1f;

    private void Start()
    {
        Instance = this;
        GameObject player = GameObject.FindGameObjectWithTag("Target");
        target = player.transform;

        cam = GetComponent<Camera>();

        if (baseSize <= 0f)
            baseSize = cam.orthographicSize;

        cam.orthographicSize = Mathf.Max(0.1f, baseSize - introZoomIn);
        targetBody = target.GetComponent<Rigidbody2D>();

        Vector2 startGoal = DesiredPosition();
        introStartY = startGoal.y;
        transform.position = startGoal + new Vector2(introOffsetX, introOffsetY);
        transform.rotation = Quaternion.Euler(0f, 0f, DesiredAngle());
    }

    private void LateUpdate()
    {
        introTimer += Time.deltaTime;
        float downT = Mathf.Clamp01(introTimer / Mathf.Max(introDownTime, 0.01f));
        float yOffset = Mathf.SmoothStep(introOffsetY, 0f, downT);

        float zoomT = Mathf.Clamp01(introTimer / Mathf.Max(introZoomOutTime, 0.01f));
        float zoomEase = 1f - Mathf.Pow(1f - zoomT, 3f);
        float introZoomOffset = Mathf.Lerp(-introZoomIn, 0f, zoomEase);

        if (introTimer < introHoldTime)
        {
            cam.orthographicSize = Mathf.Max(0.1f, baseSize + introZoomOffset);
            transform.position = new Vector3(transform.position.x, introStartY + yOffset, 0f);
            return;
        }

        float blend = Mathf.Clamp01((introTimer - introHoldTime) / Mathf.Max(introBlendTime, 0.01f));
        float activeFrequency = Mathf.Lerp(0.4f, frequency, Mathf.SmoothStep(0f, 1f, blend));

        float epicZoomOffset = 0f;
        float epicTilt = 0f;
        if (epicTimer > 0f)
        {
            epicTimer = Mathf.Max(0f, epicTimer - Time.unscaledDeltaTime);
            float epicT = 1f - epicTimer / Mathf.Max(epicDuration, 0.01f);
            float bell = Mathf.Sin(epicT * Mathf.PI);
            epicZoomOffset = -epicZoomIn * bell;
            epicTilt = epicTiltAngle * epicTiltSign * bell;
        }

        ApplyZoom(introZoomOffset + epicZoomOffset);
        ApplyRotation(epicTilt);

        Vector2 goal = DesiredPosition() + Vector2.up * yOffset;
        Vector2 unshakenPos = (Vector2)transform.position - lastShakeOffset;
        Vector2 deviation = unshakenPos - goal;

        float omega = activeFrequency * 2f * Mathf.PI;
        float decay = dampingRatio * omega;
        float w0Sq = omega * omega;
        float wd = Mathf.Sqrt(w0Sq - decay * decay);

        Vector2 v0 = velocity;
        float decayFactor = Mathf.Exp(-decay * Time.deltaTime);
        float cos = Mathf.Cos(wd * Time.deltaTime);
        float sin = Mathf.Sin(wd * Time.deltaTime);

        Vector2 b = (v0 + decay * deviation) / wd;
        velocity = decayFactor * (v0 * cos - (w0Sq * deviation + decay * v0) / wd * sin);
        Vector2 offsetNow = decayFactor * (deviation * cos + b * sin);

        if (velocity.sqrMagnitude > maxSpeed * maxSpeed)
            velocity = velocity.normalized * maxSpeed;

        lastShakeOffset = UpdateShakeOffset();
        transform.position = goal + offsetNow + lastShakeOffset;
    }

    public void Shake()
    {
        Shake(defaultShakeAmount, defaultShakeDuration);
    }

    public void Shake(float amount, float duration)
    {
        shakeAmount = amount;
        shakeDuration = duration;
        shakeTimer = duration;
    }

    public void TriggerEpicBreak()
    {
        epicTimer = epicDuration;
        epicTiltSign = Random.value < 0.5f ? -1f : 1f;
        Shake(epicShakeAmount, epicShakeDuration);
    }

    private Vector2 UpdateShakeOffset()
    {
        if (shakeTimer <= 0f)
            return Vector2.zero;

        shakeTimer -= Time.unscaledDeltaTime;
        float t = Mathf.Clamp01(shakeTimer / Mathf.Max(shakeDuration, 0.01f));
        return Random.insideUnitCircle * (shakeAmount * t);
    }

    private void ApplyRotation(float extraTilt)
    {
        if (rotationFollow <= 0f && Mathf.Abs(extraTilt) < 0.001f)
            return;

        float wanted = DesiredAngle() + extraTilt;

        transform.rotation = Quaternion.Euler(
            0f,
            0f,
            Mathf.SmoothDampAngle(transform.eulerAngles.z, wanted, ref rotationVelocity, rotationSmoothTime, float.PositiveInfinity, Time.unscaledDeltaTime)
        );
    }

    private float DesiredAngle()
    {
        return Mathf.DeltaAngle(0f, target.eulerAngles.z) * rotationFollow;
    }

    private void ApplyZoom(float introZoomOffset)
    {
        float speedZoom = 0f;
        if (zoomOut > 0f)
        {
            float speed = targetBody.linearVelocity.magnitude;
            float t = Mathf.Clamp01(speed / Mathf.Max(zoomSpeed, 0.01f));
            speedZoom = zoomOut * t;
        }

        float wanted = Mathf.Max(0.1f, baseSize + speedZoom + introZoomOffset);
        cam.orthographicSize = Mathf.SmoothDamp(cam.orthographicSize, wanted, ref sizeVelocity, zoomSmoothTime, float.PositiveInfinity, Time.unscaledDeltaTime);
    }

    private Vector2 DesiredPosition()
    {
        return (Vector2)target.position + offset + LookAheadOffset();
    }

    private Vector2 LookAheadOffset()
    {
        if (lookAheadDistance <= 0f)
            return Vector2.zero;

        Vector2 v = targetBody.linearVelocity;
        float speed = v.magnitude;

        if (speed < 0.01f)
            return Vector2.zero;

        float t = Mathf.Clamp01(speed / Mathf.Max(lookAheadSpeed, 0.01f));
        return v / speed * lookAheadDistance * t;
    }
}
