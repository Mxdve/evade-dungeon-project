
using System.Collections;
using UnityEngine;
using TMPro;

public class MoneyManager : MonoBehaviour
{
    [Header("Money")]
    public int CurrentMoney { get; private set; } = 50;

    [Header("Money UI")]
    public GameObject moneyIcon;
    public TMP_Text moneyText;

    [Header("Animation")]
    public float countDuration = 0.5f;

    private int displayedMoney = 50;
    private Coroutine countCoroutine;
    private bool isChaosMode = false;

    private void Start()
    {
        // Hide the money UI until a game mode is selected.
        moneyIcon.SetActive(false);
        moneyText.gameObject.SetActive(false);
    }

    public void InitializeMoneyUI(bool chaosMode)
    {
        isChaosMode = chaosMode;

        // Reset money for a new game.
        CurrentMoney = 50;
        displayedMoney = 50;

        if (countCoroutine != null)
        {
            StopCoroutine(countCoroutine);
            countCoroutine = null;
        }

        moneyIcon.SetActive(isChaosMode);
        moneyText.gameObject.SetActive(isChaosMode);

        if (isChaosMode)
        {
            moneyText.text = "$" + CurrentMoney;
        }
    }

    public void AddMoney(int amount, string reason)
    {
        if (!isChaosMode) return;

        CurrentMoney = Mathf.Max(0, CurrentMoney + amount);

        Debug.Log(
            "+$" + amount + " | " + reason +
            " | Current balance: $" + CurrentMoney
        );

        if (countCoroutine != null)
        {
            StopCoroutine(countCoroutine);
        }

        countCoroutine = StartCoroutine(AnimateMoneyCount());
    }

    private IEnumerator AnimateMoneyCount()
    {
        int startingMoney = displayedMoney;
        int targetMoney = CurrentMoney;

        float elapsed = 0f;

        while (elapsed < countDuration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(
                elapsed / countDuration
            );

            displayedMoney = Mathf.RoundToInt(
                Mathf.Lerp(startingMoney, targetMoney, progress)
            );

            moneyText.text = "$" + displayedMoney;

            yield return null;
        }

        displayedMoney = targetMoney;
        moneyText.text = "$" + displayedMoney;

        countCoroutine = null;
    }

    public void CollectKey(int currentFloor)
    {
        int keyReward = 20 + ((currentFloor - 1) * 10);

        AddMoney(keyReward, "Key collected on Floor " + currentFloor);
    }

    public void CompleteFloor(int currentFloor)
    {
        int floorReward = currentFloor * 50;

        AddMoney(floorReward, "Completed Floor " + currentFloor);
    }

    public void HideMoneyUI()
    {
        moneyIcon.SetActive(false);
        moneyText.gameObject.SetActive(false);

        if (countCoroutine != null)
        {
            StopCoroutine(countCoroutine);
            countCoroutine = null;
        }
    }
}
