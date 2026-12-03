using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GamblingWheelManager : MonoBehaviour
{
    [Header("Game Mode")]
    public MainMenuManager mainMenuManager;

    [Header("Event Timer")]
    public float minimumEventInterval = 120f;
    public float maximumEventInterval = 240f;

    [Header("Money")]
    public MoneyManager moneyManager;

    [Header("Virus Event")]
    public VirusEventManager virusEventManager;

    [Header("Wheel UI")]
    public GameObject gamblingWheelPanel;
    public RectTransform gamblingWheel;
    public Button spinButton;
    public Button closeButton;

    [Header("Outcome UI")]
    public TMP_Text outcomeText;
    public float outcomeDisplayDuration = 4f;

    [Header("Wheel Settings")]
    public float minimumSpinDuration = 4f;
    public float maximumSpinDuration = 6f;
    public int minimumRotations = 5;
    public int maximumRotations = 8;

    private bool isSpinning = false;
    private bool eventActive = false;

    private string[] wheelOutcomes =
    {
        "Red",
        "Gold",
        "Red",
        "Black",
        "Red",
        "Black",
        "Red",
        "Black"
    };

    private void Start()
    {
        gamblingWheelPanel.SetActive(false);

        spinButton.onClick.AddListener(SpinWheel);
        closeButton.onClick.AddListener(CloseWheel);

        StartCoroutine(GamblingEventTimer());
    }

    private IEnumerator GamblingEventTimer()
    {
        while (true)
        {
            float waitTime = Random.Range(
                minimumEventInterval,
                maximumEventInterval
            );

            yield return new WaitForSeconds(waitTime);

            if (mainMenuManager.SelectedMode != GameMode.Chaos)
                continue;

            if (virusEventManager != null && virusEventManager.IsVirusActive)
                continue;

            if (!eventActive && !isSpinning)
            {
                ShowGamblingWheel();
            }
        }
    }

    private void ShowGamblingWheel()
    {
        eventActive = true;

        isSpinning = false;

        gamblingWheel.localRotation = Quaternion.identity;

        spinButton.interactable = true;
        closeButton.interactable = true;

        gamblingWheelPanel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("A gambling opportunity has appeared!");
    }

    private void SpinWheel()
    {
        if (isSpinning || !eventActive)
            return;

        StartCoroutine(SpinWheelAnimation());
    }

    private IEnumerator SpinWheelAnimation()
    {
        isSpinning = true;

        spinButton.interactable = false;
        closeButton.interactable = false;

        // Randomly select one of the eight sections.
        int selectedIndex = Random.Range(0, wheelOutcomes.Length);

        // Each section is 45 degrees.
        // Aim for the center of the selected section.
        float targetAngle = (selectedIndex * 45f) + 22.5f;

        float startingAngle = gamblingWheel.localEulerAngles.z;

        // Calculate how far the wheel needs to rotate.
        float extraRotation = Mathf.Repeat(
            targetAngle - startingAngle,
            360f
        );

        int rotations = Random.Range(
            minimumRotations,
            maximumRotations + 1
        );

        float totalRotation = (rotations * 360f) + extraRotation;

        float duration = Random.Range(
            minimumSpinDuration,
            maximumSpinDuration
        );

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(elapsed / duration);

            // Ease out so the wheel gradually slows down.
            float easedProgress = 1f - Mathf.Pow(1f - progress, 3f);

            float currentAngle = startingAngle +
                (totalRotation * easedProgress);

            gamblingWheel.localRotation =
                Quaternion.Euler(0f, 0f, currentAngle);

            yield return null;
        }

        // Snap to the exact final angle.
        gamblingWheel.localRotation =
            Quaternion.Euler(0f, 0f, targetAngle);

        string outcome = wheelOutcomes[selectedIndex];

        Debug.Log("Wheel landed on: " + outcome);

        ApplyWheelOutcome(outcome);

        // Close the wheel automatically.
        gamblingWheelPanel.SetActive(false);
        eventActive = false;

        // Restore normal gameplay controls.
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Display the appropriate result message.
        switch (outcome)
        {
            case "Red":
                StartCoroutine(ShowOutcomeMessage(
                    "RED: LOSE ALL MONEY",
                    Color.red
                ));
                break;

            case "Black":
                StartCoroutine(ShowOutcomeMessage(
                    "BLACK: x2 MONEY",
                    Color.black
                ));
                break;

            case "Gold":
                StartCoroutine(ShowOutcomeMessage(
                    "GOLD: VIRUS ACTIVATED. GET READY.",
                    new Color(1f, 0.75f, 0f)
                ));
                break;
        }

        isSpinning = false;
    }

    private void CloseWheel()
    {
        if (isSpinning)
            return;

        gamblingWheelPanel.SetActive(false);
        eventActive = false;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Debug.Log("Player declined the gamble!");
    }

    private void ApplyWheelOutcome(string outcome)
    {
        switch (outcome)
        {
            case "Red":
                moneyManager.AddMoney(
                    -moneyManager.CurrentMoney,
                    "Gambling wheel: Lost everything!"
                );

                Debug.Log("OUCH! You lost all your money!");
                break;

            case "Black":
                moneyManager.AddMoney(
                    moneyManager.CurrentMoney,
                    "Gambling wheel: Money doubled!"
                );

                Debug.Log("LUCKY! Your money was doubled!");
                break;

            case "Gold":
                Debug.Log("SPECIAL RESULT! THE VIRUS HAS BEEN ACTIVATED!");

                virusEventManager.StartVirus();

                break;
        }
    }

    private IEnumerator ShowOutcomeMessage(string message, Color textColor)
    {
        outcomeText.text = message;
        outcomeText.color = textColor;

        outcomeText.gameObject.SetActive(true);

        yield return new WaitForSeconds(outcomeDisplayDuration);

        outcomeText.gameObject.SetActive(false);
    }
}
