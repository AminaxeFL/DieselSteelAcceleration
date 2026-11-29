using UnityEngine;
using UnityEngine.SceneManagement;

public class EngineLoop : MonoBehaviour
{
    public static EngineLoop ActiveCar { get; private set; }

    [SerializeField] private AudioSource source;
    [SerializeField] private WheelSpinner car;

    public float volume = 1f;
    public float gainFromSpeed = 1.5f;
    public float speedForMaxGain = 40f;
    public float volumeSmoothTime = 0.3f;
    public float pitchGain = 0.4f;
    public float pitchSmoothTime = 0.1f;
    [SerializeField] private bool persistAcrossScenes = true;

    private float volumeVelocity;
    private float pitchVelocity;
    private float fuelFadeTimer;
    private bool wasRunning;
    private bool forceFadeOut;
    private Rigidbody2D[] bodies;
    private Vector3[] initialLocalPositions;
    private Quaternion[] initialLocalRotations;

    private const string GarageSceneName = "garageScene";
    private const string MainSceneName = "mainScene";
    private const float MainSceneSpawnX = 20f;
    private static readonly float[] SpawnHeightsAboveTerrain = { 0.65f, 1.05f, 0.65f };
    private static readonly Vector3 GarageSpawnPosition = new Vector3(0.90000004f, -0.91f, 0f);

    private void Awake()
    {
        if (ActiveCar && ActiveCar != this)
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
            return;
        }

        ActiveCar = this;

        if (persistAcrossScenes)
            DontDestroyOnLoad(gameObject);

        CacheBodyTransforms();
        SetupSource();
        source.volume = 0f;

        if (SceneManager.GetActiveScene().name != GarageSceneName)
            Play();
    }

    public static void ClearActiveCar()
    {
        ActiveCar = null;
    }

    private void OnDestroy()
    {
        if (ActiveCar == this)
        {
            ActiveCar = null;
            CarUpgrade.ResetSavedLevels();
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void CacheBodyTransforms()
    {
        bodies = GetComponentsInChildren<Rigidbody2D>(true);
        initialLocalPositions = new Vector3[bodies.Length];
        initialLocalRotations = new Quaternion[bodies.Length];

        for (int i = 0; i < bodies.Length; i++)
        {
            initialLocalPositions[i] = bodies[i].transform.localPosition;
            initialLocalRotations[i] = bodies[i].transform.localRotation;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (this != ActiveCar)
            return;

        if (scene.name == MainSceneName)
        {
            forceFadeOut = false;
            TerrainGenerator terrain = FindAnyObjectByType<TerrainGenerator>();
            float spawnY = terrain.HeightAt(MainSceneSpawnX) + SpawnHeightsAboveTerrain[CarUpgrade.SelectedCarIndex];
            ResetCarAt(new Vector3(MainSceneSpawnX, spawnY, 0f));
        }
        else if (scene.name == GarageSceneName)
        {
            ResetCarAt(CarUpgrade.GetGarageSpawnPosition());
        }
    }

    private void ResetCarAt(Vector3 position)
    {
        transform.position = position;
        transform.rotation = Quaternion.identity;

        for (int i = 0; i < bodies.Length; i++)
        {
            Rigidbody2D rb = bodies[i];
            rb.transform.localPosition = initialLocalPositions[i];
            rb.transform.localRotation = initialLocalRotations[i];
            rb.position = rb.transform.position;
            rb.rotation = rb.transform.eulerAngles.z;
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        Physics2D.SyncTransforms();
        car.GetComponent<CarDamage>().RepairFull();
    }

    private void SetupSource()
    {
        source.loop = true;
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        source.pitch = 1f;
    }

    public void Play()
    {
        SetupSource();
        if (SceneManager.GetActiveScene().name == GarageSceneName)
            return;

        if (!source.isPlaying)
            source.Play();
    }

    private float CurrentSpeed()
    {
        return car.Chassis.linearVelocity.magnitude;
    }

    public void FadeOut()
    {
        forceFadeOut = true;
    }

    private void Update()
    {
        bool inGarage = SceneManager.GetActiveScene().name == GarageSceneName && !GarageDrive.EngineStarted;

        if (inGarage && source.volume <= 0.01f && !wasRunning)
        {
            if (source.isPlaying)
                source.Stop();

            source.volume = 0f;
            fuelFadeTimer = 0f;
            return;
        }

        if (!inGarage && !forceFadeOut && !source.isPlaying)
            source.Play();

        float t = Mathf.Clamp01(CurrentSpeed() / Mathf.Max(speedForMaxGain, 0.01f));
        float peak = Mathf.Clamp01(volume);
        float gain = Mathf.Max(gainFromSpeed, 0f);
        float idle = peak / (1f + gain);

        bool hasFuel = car.Fuel01 > 0.001f;
        bool running = hasFuel && car.canGo && !inGarage && !forceFadeOut;

        if (running)
        {
            fuelFadeTimer = 0f;
            wasRunning = true;

            source.volume = Mathf.SmoothDamp(
                source.volume,
                Mathf.Lerp(idle, peak, t),
                ref volumeVelocity,
                Mathf.Max(volumeSmoothTime, 0.01f));

            source.pitch = Mathf.SmoothDamp(
                source.pitch,
                1f + Mathf.Max(pitchGain, 0f) * t,
                ref pitchVelocity,
                Mathf.Max(pitchSmoothTime, 0.01f));
        }
        else
        {
            if (wasRunning)
            {
                fuelFadeTimer = 0f;
                wasRunning = false;
            }

            fuelFadeTimer += Time.deltaTime;
            float fadeTime = (inGarage || forceFadeOut) ? 1.2f : 3f;
            float fade = 1f - Mathf.Clamp01(fuelFadeTimer / fadeTime);

            source.volume = Mathf.SmoothDamp(
                source.volume,
                Mathf.Lerp(0f, Mathf.Lerp(idle, peak, t), fade),
                ref volumeVelocity,
                Mathf.Max(volumeSmoothTime, 0.01f));

            source.pitch = Mathf.SmoothDamp(
                source.pitch,
                Mathf.Lerp(0.6f, 1f + Mathf.Max(pitchGain, 0f) * t, fade),
                ref pitchVelocity,
                Mathf.Max(pitchSmoothTime, 0.01f));

            if (fade <= 0f && source.volume < 0.01f)
                source.Pause();
        }
    }
}
