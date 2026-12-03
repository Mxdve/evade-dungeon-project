using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using StarterAssets;
using UnityEngine.SceneManagement;

public enum GameMode
{
    Horror,
    Chaos
}

public class MainMenuManager : MonoBehaviour
{
    [Header("Selected Game Mode")]
    public GameMode SelectedMode { get; private set; } = GameMode.Horror;

    [Header("Menu")]
    public CanvasGroup menuCanvas;

    [Header("Menu Buttons")]
    public GameObject horrorModeButton;
    public GameObject chaosModeButton;
    public GameObject controlsButton;
    public GameObject aboutButton;

    [Header("Information Panels")]
    public GameObject controlsPanel;
    public GameObject aboutPanel;

    [Header("Panel Animation")]
    public float panelAnimationDuration = 0.3f;
    public float panelStartScale = 0.1f;

    [Header("Game Objects")]
    public GameObject warehouseGenerator;
    public FirstPersonController playerController;
    public PlayerInteraction playerInteraction;
    public Image crosshair;
    public GameObject customCursor;

    [Header("Audio")]
    public AudioSource warehouseAmbience;
    public AudioSource menuMusic;

    [Header("UI Sounds")]
    public AudioSource uiClickAudio;
    public AudioSource xHoverAudio;

    public MoneyManager moneyManager;

    // Horror Mode button
    public void StartHorrorMode()
    {
        SelectedMode = GameMode.Horror;
        StartGame();
    }

    // Chaos Mode button
    public void StartChaosMode()
    {
        SelectedMode = GameMode.Chaos;
        StartGame();
    }

    public void StartGame()
    {
        // Initialize money UI based on selected game mode.
        moneyManager.InitializeMoneyUI(
            SelectedMode == GameMode.Chaos
        );

        // Hide the menu
        menuCanvas.alpha = 0f;
        menuCanvas.interactable = false;
        menuCanvas.blocksRaycasts = false;
        customCursor.SetActive(false);
        menuMusic.Stop();

        // Start warehouse generation
        warehouseGenerator.SetActive(true);

        // Enable player controls
        playerController.enabled = true;
        playerInteraction.enabled = true;

        // Show the crosshair
        crosshair.gameObject.SetActive(true);

        // Start warehouse ambience
        if (SelectedMode == GameMode.Horror)
        {
            warehouseAmbience.Play();
        }

        // Lock and hide the mouse cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;

        // Skip the intro when returning from the ending.
        IntroManager.SkipIntroOnNextLoad = true;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void OpenControls()
    {
        uiClickAudio.PlayOneShot(uiClickAudio.clip);

        SetMenuButtons(false);
        controlsPanel.SetActive(true);

        StartCoroutine(AnimatePanel(
            controlsPanel.GetComponent<RectTransform>(),
            controlsButton.GetComponent<RectTransform>()
        ));
    }

    public void OpenAbout()
    {
        uiClickAudio.PlayOneShot(uiClickAudio.clip);

        SetMenuButtons(false);
        aboutPanel.SetActive(true);

        StartCoroutine(AnimatePanel(
            aboutPanel.GetComponent<RectTransform>(),
            aboutButton.GetComponent<RectTransform>()
        ));
    }

    public void CloseControls()
    {
        controlsPanel.SetActive(false);
        SetMenuButtons(true);
    }

    public void CloseAbout()
    {
        aboutPanel.SetActive(false);
        SetMenuButtons(true);
    }

    private void SetMenuButtons(bool visible)
    {
        horrorModeButton.SetActive(visible);
        chaosModeButton.SetActive(visible);
        controlsButton.SetActive(visible);
        aboutButton.SetActive(visible);
    }

    public void PlayXHoverSound()
    {
        xHoverAudio.PlayOneShot(xHoverAudio.clip);
    }

    private IEnumerator AnimatePanel(RectTransform panel, RectTransform sourceButton)
    {
        // Remember where the panel normally belongs.
        Vector2 targetPosition = panel.anchoredPosition;
        Vector3 targetScale = panel.localScale;

        // Start at the position of the button that opened it.
        Vector2 startPosition = sourceButton.anchoredPosition;

        panel.anchoredPosition = startPosition;
        panel.localScale = targetScale * panelStartScale;

        float elapsed = 0f;

        while (elapsed < panelAnimationDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(elapsed / panelAnimationDuration);

            // Smooth, fast ease-out movement.
            float easedProgress = 1f - Mathf.Pow(1f - progress, 3f);

            panel.anchoredPosition = Vector2.Lerp(
                startPosition,
                targetPosition,
                easedProgress
            );

            panel.localScale = Vector3.Lerp(
                targetScale * panelStartScale,
                targetScale,
                easedProgress
            );

            yield return null;
        }

        // Make sure the panel finishes exactly at its intended size and position.
        panel.anchoredPosition = targetPosition;
        panel.localScale = targetScale;
    }
}
