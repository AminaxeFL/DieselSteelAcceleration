using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Audio;

public class CarUpgrade : MonoBehaviour
{
    [SerializeField] private float upgradeEnginePerLevel = 50f;
    [SerializeField] private float upgradeFuelTankPerLevel = 20f;
    [SerializeField] private float upgradeCarBodyPerLevel = 200f;
    [SerializeField] private float upgradePodveskaPerLevel = 1f;
    [SerializeField] private float upgradeBounceForce = 1200f;
    [SerializeField] private float upgradeBounceTorque = 60f;
    [SerializeField] private float upgradeBounceDuration = 0.25f;
    [SerializeField] private float wheelStaggerDelay = 0.08f;
    [SerializeField] private float baseUpgradeCost = 100f;
    [SerializeField] private float costMultiplier = 1.2f;
    [SerializeField] private int maxLevel = 101;
    [SerializeField] private Sprite[] upgradeLineSprites = new Sprite[4];
    [SerializeField] private SpriteRenderer engineLine;
    [SerializeField] private SpriteRenderer fuelLine;
    [SerializeField] private SpriteRenderer lifeLine;
    [SerializeField] private SpriteRenderer springLine;
    [SerializeField] private TMP_Text speedXText;
    [SerializeField] private TMP_Text fuelXText;
    [SerializeField] private TMP_Text lifeXText;
    [SerializeField] private TMP_Text springXText;
    [SerializeField] private GameObject howMuchCosts;
    [SerializeField] private TMP_Text howMuchCostsText;
    [SerializeField] private Vector2 howMuchCostsOffset = new Vector2(0.9f, 0.45f);
    [SerializeField] private SpriteButton engineButton;
    [SerializeField] private SpriteButton fuelButton;
    [SerializeField] private SpriteButton lifeButton;
    [SerializeField] private SpriteButton springButton;
    [SerializeField] private SpriteButton driveButton;
    [SerializeField] private SpriteButton colorButton;
    [SerializeField] private AudioClip upgradeClip;
    [SerializeField] private AudioClip colorClip;
    [SerializeField] private AudioMixerGroup sfxMixerGroup;
    [SerializeField] private float upgradeVolume = 1f;
    [SerializeField] private float minPitch = 0.92f;
    [SerializeField] private float maxPitch = 1.08f;
    [SerializeField] private GameObject[] carPrefabs = new GameObject[3];
    [SerializeField] private Vector3 carSpawnPosition = new Vector3(0.90000004f, -0.91f, 0f);
    [SerializeField] private float[] carSpawnY = { -0.91f, -0.579387665f, -0.575092256f };
    [SerializeField] private Vector3 carSpawnScale = new Vector3(3f, 3f, 3f);
    [SerializeField] private TMP_Text carNameText;
    [SerializeField] private string[] carNames = { "SportCar", "Jeep", "Buggy" };
    [SerializeField] private SpriteRenderer lockSprite;
    [SerializeField] private TMP_Text carCashText;
    [SerializeField] private float[] carPrices = { 0f, 1000f, 2500f };

    public int engineLevel = 1;
    public int fuelTankLevel = 1;
    public int carBodyLevel = 1;
    public int podveskaLevel = 1;

    private static readonly int[] SavedEngineLevels = { 1, 1, 1 };
    private static readonly int[] SavedFuelTankLevels = { 1, 1, 1 };
    private static readonly int[] SavedCarBodyLevels = { 1, 1, 1 };
    private static readonly int[] SavedPodveskaLevels = { 1, 1, 1 };
    private static readonly bool[] UnlockedCars = { true, false, false };
    private static readonly Color[] SavedCarColors = new Color[3];
    private static readonly bool[] HasSavedCarColor = new bool[3];
    private static readonly int[] SavedColorIndices = { -1, -1, -1 };
    private static readonly Color[] CarPalette =
    {
        new Color(0.90f, 0.20f, 0.20f),
        new Color(0.95f, 0.45f, 0.15f),
        new Color(0.95f, 0.78f, 0.15f),
        new Color(0.55f, 0.85f, 0.20f),
        new Color(0.18f, 0.72f, 0.30f),
        new Color(0.15f, 0.75f, 0.68f),
        new Color(0.18f, 0.55f, 0.92f),
        new Color(0.22f, 0.30f, 0.85f),
        new Color(0.52f, 0.25f, 0.85f),
        new Color(0.85f, 0.22f, 0.62f),
        new Color(0.95f, 0.95f, 0.95f),
        new Color(0.62f, 0.65f, 0.68f),
        new Color(0.24f, 0.26f, 0.28f),
        new Color(0.45f, 0.28f, 0.16f),
        new Color(0.42f, 0.48f, 0.26f),
        new Color(0.60f, 0.14f, 0.18f)
    };
    private static readonly Key[] SecretUpgradeKeys = { Key.U, Key.P, Key.G, Key.R, Key.A, Key.D, Key.E };
    private static readonly float[] DefaultGarageSpawnY = { -0.91f, -0.579387665f, -0.575092256f };
    public static int SelectedCarIndex { get; private set; }

    public static bool IsCarUnlocked(int index)
    {
        return UnlockedCars[index];
    }

    public static Vector3 GetGarageSpawnPosition()
    {
        return new Vector3(0.90000004f, DefaultGarageSpawnY[SelectedCarIndex], 0f);
    }

    private CarDamage carDamage;
    private WheelSpinner wheelSpinner;
    private WheelJoint2D[] wheels;

    private float upgradedEngine;
    private float upgradedCarBody;
    private float upgradedFuelTank;
    private JointSuspension2D upgradedPodveska;
    private AudioSource audioSource;
    private int secretUpgradeIndex;

    private void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
        audioSource.outputAudioMixerGroup = sfxMixerGroup;

        GameObject car = GameObject.FindGameObjectWithTag("Target");
        BindCar(car, false);
    }

    private void BindCar(GameObject car, bool applySavedLevels)
    {
        carDamage = car.GetComponent<CarDamage>();
        wheelSpinner = car.GetComponent<WheelSpinner>();
        wheels = car.GetComponentsInChildren<WheelJoint2D>(true);

        engineLevel = SavedEngineLevels[SelectedCarIndex];
        fuelTankLevel = SavedFuelTankLevels[SelectedCarIndex];
        carBodyLevel = SavedCarBodyLevels[SelectedCarIndex];
        podveskaLevel = SavedPodveskaLevels[SelectedCarIndex];

        upgradedEngine = wheelSpinner.maxSpeed;
        upgradedFuelTank = wheelSpinner.maxFuel;
        upgradedCarBody = carDamage.maxHp;
        upgradedPodveska = wheels[0].suspension;

        if (applySavedLevels)
        {
            upgradedEngine += (engineLevel - 1) * upgradeEnginePerLevel;
            upgradedFuelTank += (fuelTankLevel - 1) * upgradeFuelTankPerLevel;
            upgradedCarBody += (carBodyLevel - 1) * upgradeCarBodyPerLevel;
            upgradedPodveska.frequency += (podveskaLevel - 1) * upgradePodveskaPerLevel;

            for (int i = 0; i < wheels.Length; i++)
                wheels[i].suspension = upgradedPodveska;

            wheelSpinner.maxSpeed = upgradedEngine;
            wheelSpinner.maxFuel = upgradedFuelTank;
            carDamage.maxHp = upgradedCarBody;
        }

        wheelSpinner.fuel = upgradedFuelTank;
        carDamage.hp = upgradedCarBody;

        if (!UnlockedCars[SelectedCarIndex])
            ApplyLockedBlack(car.transform.root.gameObject);
        else if (HasSavedCarColor[SelectedCarIndex])
            ApplyCarColor(SavedCarColors[SelectedCarIndex]);

        UpdateLines();
    }

    private void Update()
    {
        CheckUpgradeSecretCode();
        UpdateLineEffects();
        UpdateCostTooltip();

        if (UnlockedCars[SelectedCarIndex])
            return;

        Pointer pointer = Pointer.current;
        if (!pointer.press.wasPressedThisFrame)
            return;

        if (IsPointerOverCarOrLock(pointer.position.ReadValue()))
            TryBuyCurrentCar();
    }

    private bool IsPointerOverCarOrLock(Vector2 screenPos)
    {
        Camera cam = Camera.main;
        Ray ray = cam.ScreenPointToRay(screenPos);
        RaycastHit2D hit = Physics2D.GetRayIntersection(ray);

        if (hit.collider && hit.collider.transform.IsChildOf(EngineLoop.ActiveCar.transform))
            return true;

        Plane lockPlane = new Plane(-lockSprite.transform.forward, lockSprite.transform.position);
        if (!lockPlane.Raycast(ray, out float distance))
            return false;

        Vector3 localPoint = lockSprite.transform.InverseTransformPoint(ray.GetPoint(distance));
        localPoint.z = lockSprite.localBounds.center.z;
        return lockSprite.localBounds.Contains(localPoint);
    }

    private void TryBuyCurrentCar()
    {
        float price = carPrices[SelectedCarIndex];
        if (!Money.SpendSaved(price))
            return;

        UnlockedCars[SelectedCarIndex] = true;
        SwitchCar(SelectedCarIndex);
        PlayUpgradeSound();
        BounceCar();
    }

    private void ApplyLockedBlack(GameObject carRoot)
    {
        CarShade shade = carDamage.GetComponent<CarShade>();
        foreach (SpriteRenderer r in carRoot.GetComponentsInChildren<SpriteRenderer>(true))
        {
            Color black = new Color(0f, 0f, 0f, r.color.a);
            r.color = black;
            shade.SetPartBaseColor(r, black);
        }
    }

    public void RandomizeCarColor()
    {
        if (!UnlockedCars[SelectedCarIndex])
            return;

        int index = Random.Range(0, CarPalette.Length);
        if (index == SavedColorIndices[SelectedCarIndex])
            index = (index + Random.Range(1, CarPalette.Length)) % CarPalette.Length;

        SavedColorIndices[SelectedCarIndex] = index;
        Color color = CarPalette[index];
        SavedCarColors[SelectedCarIndex] = color;
        HasSavedCarColor[SelectedCarIndex] = true;
        ApplyCarColor(color);
        audioSource.pitch = Random.Range(minPitch, maxPitch);
        audioSource.PlayOneShot(colorClip, upgradeVolume);
    }

    private void ApplyCarColor(Color color)
    {
        carDamage.sprite.color = color;
        carDamage.kopot.color = color;

        CarShade shade = carDamage.GetComponent<CarShade>();
        shade.SetPartBaseColor(carDamage.sprite, color);
        shade.SetPartBaseColor(carDamage.kopot, color);
    }

    public void NextCar()
    {
        SwitchCar((SelectedCarIndex + 1) % carPrefabs.Length);
    }

    public void PreviousCar()
    {
        SwitchCar((SelectedCarIndex - 1 + carPrefabs.Length) % carPrefabs.Length);
    }

    private void SwitchCar(int index)
    {
        SelectedCarIndex = index;

        GameObject oldCar = EngineLoop.ActiveCar.gameObject;
        EngineLoop.ClearActiveCar();
        oldCar.SetActive(false);
        Destroy(oldCar);

        Vector3 spawnPos = new Vector3(carSpawnPosition.x, carSpawnY[index], carSpawnPosition.z);
        GameObject newCar = Instantiate(carPrefabs[index], spawnPos, Quaternion.identity);
        newCar.transform.localScale = carSpawnScale;

        GameObject targetObj = newCar.GetComponentInChildren<WheelSpinner>(true).gameObject;
        BindCar(targetObj, true);
    }

    private void ApplyUpgrades()
    {
        SavedEngineLevels[SelectedCarIndex] = engineLevel;
        SavedFuelTankLevels[SelectedCarIndex] = fuelTankLevel;
        SavedCarBodyLevels[SelectedCarIndex] = carBodyLevel;
        SavedPodveskaLevels[SelectedCarIndex] = podveskaLevel;

        for (int i = 0; i < wheels.Length; i++)
            wheels[i].suspension = upgradedPodveska;

        wheelSpinner.maxSpeed = upgradedEngine;
        wheelSpinner.maxFuel = upgradedFuelTank;
        wheelSpinner.fuel = upgradedFuelTank;
        carDamage.maxHp = upgradedCarBody;
        carDamage.hp = upgradedCarBody;

        UpdateLines();
        BounceCar();
        PlayUpgradeSound();
    }

    private void PlayUpgradeSound()
    {
        audioSource.pitch = Random.Range(minPitch, maxPitch);
        audioSource.PlayOneShot(upgradeClip, upgradeVolume);
    }

    private void BounceCar()
    {
        StopAllCoroutines();
        StartCoroutine(SuspensionPush());
    }

    private IEnumerator SuspensionPush()
    {
        Rigidbody2D chassis = wheelSpinner.Chassis;
        float perWheelForce = upgradeBounceForce / wheels.Length;
        float torque = Random.Range(-upgradeBounceTorque, upgradeBounceTorque);
        int firstWheel = Random.Range(0, wheels.Length);
        float totalDuration = upgradeBounceDuration + wheelStaggerDelay;
        float elapsed = 0f;

        while (elapsed < totalDuration)
        {
            for (int i = 0; i < wheels.Length; i++)
            {
                float delay = i == firstWheel ? 0f : wheelStaggerDelay;
                float localElapsed = elapsed - delay;

                if (localElapsed < 0f || localElapsed >= upgradeBounceDuration)
                    continue;

                float curve = Mathf.Sin((localElapsed / upgradeBounceDuration) * Mathf.PI);
                Rigidbody2D wheelBody = wheels[i].connectedBody;
                wheelBody.AddForce(Vector2.down * (perWheelForce * curve), ForceMode2D.Force);
                chassis.AddForceAtPosition(Vector2.up * (perWheelForce * curve), wheelBody.position, ForceMode2D.Force);
            }

            if (elapsed < upgradeBounceDuration)
            {
                float torqueCurve = Mathf.Sin((elapsed / upgradeBounceDuration) * Mathf.PI);
                chassis.AddTorque(torque * torqueCurve, ForceMode2D.Force);
            }

            elapsed += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }
    }

    private void UpdateLines()
    {
        UpdateLine(engineLine, engineLevel);
        UpdateLine(fuelLine, fuelTankLevel);
        UpdateLine(lifeLine, carBodyLevel);
        UpdateLine(springLine, podveskaLevel);

        bool unlocked = UnlockedCars[SelectedCarIndex];
        bool baseFull = AllBaseUpgradesFull();

        bool canEngine = unlocked && engineLevel < maxLevel && (engineLevel < 5 || baseFull);
        bool canFuel = unlocked && fuelTankLevel < maxLevel && (fuelTankLevel < 5 || baseFull);
        bool canLife = unlocked && carBodyLevel < maxLevel && (carBodyLevel < 5 || baseFull);
        bool canSpring = unlocked && podveskaLevel < maxLevel && (podveskaLevel < 5 || baseFull);

        engineButton.interactable = canEngine;
        fuelButton.interactable = canFuel;
        lifeButton.interactable = canLife;
        springButton.interactable = canSpring;

        engineLine.GetComponent<SpriteButton>().interactable = canEngine;
        fuelLine.GetComponent<SpriteButton>().interactable = canFuel;
        lifeLine.GetComponent<SpriteButton>().interactable = canLife;
        springLine.GetComponent<SpriteButton>().interactable = canSpring;

        driveButton.interactable = unlocked;
        colorButton.interactable = unlocked;

        lockSprite.gameObject.SetActive(!unlocked);
        carCashText.gameObject.SetActive(!unlocked);

        if (!unlocked)
            carCashText.text = carPrices[SelectedCarIndex].ToString("N0");

        carNameText.text = carNames[SelectedCarIndex];
        speedXText.text = (engineLevel - 1) + "x";
        fuelXText.text = (fuelTankLevel - 1) + "x";
        lifeXText.text = (carBodyLevel - 1) + "x";
        springXText.text = (podveskaLevel - 1) + "x";
        UpdateLineEffects();
    }

    private void UpdateCostTooltip()
    {
        int hoveredLevel = 0;

        if (engineButton.IsHovered || engineLine.GetComponent<SpriteButton>().IsHovered)
            hoveredLevel = engineLevel;
        else if (fuelButton.IsHovered || fuelLine.GetComponent<SpriteButton>().IsHovered)
            hoveredLevel = fuelTankLevel;
        else if (lifeButton.IsHovered || lifeLine.GetComponent<SpriteButton>().IsHovered)
            hoveredLevel = carBodyLevel;
        else if (springButton.IsHovered || springLine.GetComponent<SpriteButton>().IsHovered)
            hoveredLevel = podveskaLevel;

        bool show = hoveredLevel > 0;
        howMuchCosts.SetActive(show);

        if (show)
        {
            howMuchCostsText.text = $"{GetUpgradeCost(hoveredLevel).ToString("0")}$";

            Vector2 screenPos = Pointer.current.position.ReadValue();
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 0f));
            worldPos.x += howMuchCostsOffset.x;
            worldPos.y += howMuchCostsOffset.y;
            worldPos.z = howMuchCosts.transform.position.z;
            howMuchCosts.transform.position = worldPos;
        }
    }

    private void UpdateLineEffects()
    {
        UpdateLineEffect(engineLine, engineLevel);
        UpdateLineEffect(fuelLine, fuelTankLevel);
        UpdateLineEffect(lifeLine, carBodyLevel);
        UpdateLineEffect(springLine, podveskaLevel);
    }

    private void UpdateLineEffect(SpriteRenderer line, int level)
    {
        int upgradeCount = level - 1;
        Color color = Color.white;

        if (upgradeCount >= 100)
        {
            float pulse = Mathf.Sin(Time.unscaledTime * 6f) * 0.5f + 0.5f;
            color = Color.Lerp(new Color(1.8f, 1.5f, 0.7f, 1f), new Color(3.5f, 3.2f, 2.4f, 1f), pulse);
        }
        else if (upgradeCount >= 5)
        {
            int tier = upgradeCount / 5;
            float pulse = Mathf.Sin(Time.unscaledTime * (3f + tier * 0.15f)) * 0.5f + 0.5f;
            float glint = Mathf.Pow(pulse, 3f);
            color = Color.Lerp(new Color(1f, 0.85f, 0.35f, 1f), new Color(1.5f, 1.5f, 1.3f, 1f), glint);
        }

        line.GetComponent<SpriteButton>().SetBaseColor(color);
    }

    private void UpdateLine(SpriteRenderer line, int level)
    {
        int upgradeCount = level - 1;
        if (upgradeCount <= 0)
        {
            line.enabled = false;
            return;
        }

        line.enabled = true;
        line.sprite = upgradeLineSprites[Mathf.Clamp(upgradeCount - 1, 0, upgradeLineSprites.Length - 1)];
    }

    public static void ResetSavedLevels()
    {
        for (int i = 0; i < SavedEngineLevels.Length; i++)
        {
            SavedEngineLevels[i] = 1;
            SavedFuelTankLevels[i] = 1;
            SavedCarBodyLevels[i] = 1;
            SavedPodveskaLevels[i] = 1;
            UnlockedCars[i] = i == 0;
            HasSavedCarColor[i] = false;
            SavedColorIndices[i] = -1;
        }

        SelectedCarIndex = 0;
    }

    public float GetUpgradeCost(int level)
    {
        return Mathf.Round(baseUpgradeCost * Mathf.Pow(costMultiplier, level - 1));
    }

    private void CheckUpgradeSecretCode()
    {
        Keyboard keyboard = Keyboard.current;
        if (!keyboard.anyKey.wasPressedThisFrame)
            return;

        if (keyboard[SecretUpgradeKeys[secretUpgradeIndex]].wasPressedThisFrame)
        {
            secretUpgradeIndex++;
            if (secretUpgradeIndex >= SecretUpgradeKeys.Length)
            {
                secretUpgradeIndex = 0;
                MaxUpgradeCurrentCar();
            }
        }
        else
        {
            secretUpgradeIndex = keyboard[SecretUpgradeKeys[0]].wasPressedThisFrame ? 1 : 0;
        }
    }

    private void MaxUpgradeCurrentCar()
    {
        if (!UnlockedCars[SelectedCarIndex])
            return;

        upgradedEngine += (maxLevel - engineLevel) * upgradeEnginePerLevel;
        upgradedFuelTank += (maxLevel - fuelTankLevel) * upgradeFuelTankPerLevel;
        upgradedCarBody += (maxLevel - carBodyLevel) * upgradeCarBodyPerLevel;
        upgradedPodveska.frequency += (maxLevel - podveskaLevel) * upgradePodveskaPerLevel;

        engineLevel = maxLevel;
        fuelTankLevel = maxLevel;
        carBodyLevel = maxLevel;
        podveskaLevel = maxLevel;

        ApplyUpgrades();
    }

    private bool AllBaseUpgradesFull()
    {
        return engineLevel >= 5 && fuelTankLevel >= 5 && carBodyLevel >= 5 && podveskaLevel >= 5;
    }

    private bool TryUpgrade(ref int level, ref float stat, float perLevel)
    {
        if (!UnlockedCars[SelectedCarIndex] || level >= maxLevel)
            return false;

        if (level >= 5 && !AllBaseUpgradesFull())
            return false;

        if (!Money.SpendSaved(GetUpgradeCost(level)))
            return false;

        level++;
        stat += perLevel;
        return true;
    }

    public void UpgradeEngine()
    {
        if (TryUpgrade(ref engineLevel, ref upgradedEngine, upgradeEnginePerLevel))
            ApplyUpgrades();
    }

    public void UpgradeFuelTank()
    {
        if (TryUpgrade(ref fuelTankLevel, ref upgradedFuelTank, upgradeFuelTankPerLevel))
            ApplyUpgrades();
    }

    public void UpgradeCarBody()
    {
        if (TryUpgrade(ref carBodyLevel, ref upgradedCarBody, upgradeCarBodyPerLevel))
            ApplyUpgrades();
    }

    public void UpgradePodveska()
    {
        float frequency = upgradedPodveska.frequency;
        if (TryUpgrade(ref podveskaLevel, ref frequency, upgradePodveskaPerLevel))
        {
            upgradedPodveska.frequency = frequency;
            ApplyUpgrades();
        }
    }
}