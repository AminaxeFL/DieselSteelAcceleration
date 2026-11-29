using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class GarageCashText : MonoBehaviour
{
    private static readonly Key[] SecretKeys = { Key.M, Key.O, Key.N, Key.E, Key.Y };

    [SerializeField] private TMP_Text cashGarageText;
    [SerializeField] private string cashPrefix = "CASH: ";
    [SerializeField] private bool useTestCash;
    [SerializeField] private float testCash = 1000f;
    [SerializeField] private float secretCashAmount = 10000f;

    private int lastShown = int.MinValue;
    private int secretIndex;

    private void Awake()
    {
        if (!cashGarageText)
            cashGarageText = GetComponent<TMP_Text>();

        if (useTestCash)
            Money.SetSavedBalance(testCash);
    }

    [ContextMenu("Give Test Cash")]
    public void GiveTestCash()
    {
        Money.SetSavedBalance(testCash);
        Refresh();
    }

    private void Start()
    {
        Refresh();
    }

    private void Update()
    {
        CheckSecretCode();
        Refresh();
    }

    private void CheckSecretCode()
    {
        Keyboard keyboard = Keyboard.current;
        if (!keyboard.anyKey.wasPressedThisFrame)
            return;

        if (keyboard[SecretKeys[secretIndex]].wasPressedThisFrame)
        {
            secretIndex++;
            if (secretIndex >= SecretKeys.Length)
            {
                secretIndex = 0;
                Money.SetSavedBalance(Money.SavedBalance + secretCashAmount);
            }
        }
        else
        {
            secretIndex = keyboard[SecretKeys[0]].wasPressedThisFrame ? 1 : 0;
        }
    }

    private void Refresh()
    {
        int shown = Mathf.RoundToInt(Money.SavedBalance);
        if (shown == lastShown)
            return;

        lastShown = shown;
        cashGarageText.text = cashPrefix + shown.ToString("N0");
    }
}
