using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

[ExecuteAlways]
public class CarDamage : MonoBehaviour
{
    public const float SliderMax = 1000f;

    public float maxHp = 1000f;
    public float hp = 1000f;
    public SpriteRenderer sprite;
    public SpriteRenderer kopot;
    public float kopotBrokenAt = 0.2f;
    public float rustAtZero = 1f;
    public float crackAtZero = 1f;
    public float damageBias = 1f;
    [SerializeField] private AudioClip breakClip;
    [SerializeField] private AudioClip breakSecretClip;
    [SerializeField] private float secretChance = 0.05f;
    [SerializeField] private float breakVolume = 1f;
    [SerializeField] private float hitstopDuration = 0.06f;
    [SerializeField] private float slowMoScale = 0.2f;
    [SerializeField] private float slowMoDuration = 1.6f;
    [SerializeField] private float slowMoRecoverTime = 0.6f;
    [SerializeField] private float wheelScatterImpulse = 6f;
    [SerializeField] private float chassisBreakImpulse = 160f;

    [SerializeField] private AudioMixerGroup sfxMixerGroup;

    private HingeJoint2D kopotHinge;
    private FixedJoint2D kopotFixed;
    private WheelJoint2D[] wheelJoints;
    private Collider2D[] chassisColliders;
    private WheelSpinner wheelSpinner;
    private Rigidbody2D chassisBody;
    private AudioSource audioSource;
    private float baseFixedDeltaTime;
    private bool wheelsDetached;

    public float MaxHp => maxHp;
    public float Hp01 => Mathf.Clamp01(hp / Mathf.Max(maxHp, 1f));

    private void Awake()
    {
        kopotHinge = kopot.GetComponent<HingeJoint2D>();
        kopotFixed = kopot.GetComponent<FixedJoint2D>();
        wheelJoints = GetComponentsInChildren<WheelJoint2D>(true);
        chassisColliders = GetComponentsInChildren<Collider2D>(true);
        wheelSpinner = GetComponent<WheelSpinner>();
        chassisBody = GetComponent<Rigidbody2D>();

        if (Application.isPlaying)
        {
            baseFixedDeltaTime = Time.fixedDeltaTime;
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 0f;
            audioSource.outputAudioMixerGroup = sfxMixerGroup;
        }
    }

    private void OnDisable()
    {
        if (Application.isPlaying)
            ResetTimeScale();
    }

    private void ResetTimeScale()
    {
        Time.timeScale = 1f;
        if (baseFixedDeltaTime > 0f)
            Time.fixedDeltaTime = baseFixedDeltaTime;
    }

    private void OnEnable()
    {
        Apply();
    }

    private void Update()
    {
        Apply();
    }

    public void SetHp(float value)
    {
        hp = Mathf.Clamp(value, 0f, maxHp);
        Apply();
    }

    public void Damage(float amount)
    {
        SetHp(hp - amount);
    }

    public void Repair(float amount)
    {
        SetHp(hp + amount);
    }

    public void RepairFull()
    {
        SetHp(maxHp);
    }

    private void Apply()
    {
        float t = DamageLook.Curve(Hp01, damageBias);

        DamageLook.Apply(sprite, DamageLook.RustAt(t, rustAtZero), DamageLook.CrackAt(t, crackAtZero));
        DamageLook.Apply(kopot, DamageLook.RustAt(t, rustAtZero), DamageLook.CrackAt(t, crackAtZero));

        ApplyKopotLimits();

        if (Application.isPlaying)
            ApplyWheelBreak();
    }

    private void ApplyWheelBreak()
    {
        bool shouldDetach = hp <= 0f;
        if (shouldDetach == wheelsDetached)
            return;

        wheelsDetached = shouldDetach;
        wheelSpinner.canGo = !shouldDetach;

        if (shouldDetach)
        {
            AudioClip clip = breakSecretClip && Random.value < secretChance ? breakSecretClip : breakClip;
            if (clip)
                audioSource.PlayOneShot(clip, breakVolume);

            CameraFollow.Instance.TriggerEpicBreak();
            chassisBody.AddForce(new Vector2(0.3f, 1f) * chassisBreakImpulse, ForceMode2D.Impulse);
            chassisBody.AddTorque(Random.Range(-45f, 45f), ForceMode2D.Impulse);

            StopAllCoroutines();
            StartCoroutine(EpicSlowMotion());
        }
        else
        {
            StopAllCoroutines();
            ResetTimeScale();
        }

        for (int i = 0; i < wheelJoints.Length; i++)
        {
            wheelJoints[i].enabled = !shouldDetach;

            if (shouldDetach)
            {
                Rigidbody2D wheelBody = wheelJoints[i].connectedBody;
                float dirX = i == 0 ? -1f : 1f;
                wheelBody.AddForce(new Vector2(dirX * 0.7f, 1f) * wheelScatterImpulse, ForceMode2D.Impulse);
                wheelBody.AddTorque(dirX * -12f, ForceMode2D.Impulse);

                Collider2D[] wheelCols = wheelBody.GetComponentsInChildren<Collider2D>(true);

                for (int w = 0; w < wheelCols.Length; w++)
                {
                    for (int c = 0; c < chassisColliders.Length; c++)
                        Physics2D.IgnoreCollision(chassisColliders[c], wheelCols[w], true);
                }
            }
        }
    }

    private IEnumerator EpicSlowMotion()
    {
        Time.timeScale = 0.04f;
        Time.fixedDeltaTime = baseFixedDeltaTime * Time.timeScale;
        yield return new WaitForSecondsRealtime(hitstopDuration);

        Time.timeScale = slowMoScale;
        Time.fixedDeltaTime = baseFixedDeltaTime * Time.timeScale;
        yield return new WaitForSecondsRealtime(slowMoDuration);

        float elapsed = 0f;
        float duration = Mathf.Max(slowMoRecoverTime, 0.01f);
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            Time.timeScale = Mathf.Lerp(slowMoScale, 1f, Mathf.SmoothStep(0f, 1f, t));
            Time.fixedDeltaTime = baseFixedDeltaTime * Time.timeScale;
            yield return null;
        }

        ResetTimeScale();
    }

    private void ApplyKopotLimits()
    {
        if (Hp01 <= kopotBrokenAt)
        {
            kopotFixed.enabled = false;
            kopotHinge.useLimits = true;
            kopotHinge.limits = new JointAngleLimits2D { min = 283f, max = 359f };
        }
        else
        {
            kopotFixed.enabled = true;
            float angle = kopotHinge.jointAngle;
            kopotHinge.useLimits = true;
            kopotHinge.limits = new JointAngleLimits2D { min = angle, max = angle };
        }
    }
}