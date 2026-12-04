using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using StarterAssets;
using UnityEngine.SceneManagement;

// Defines the two available game modes.
public enum GameMode
{
    Horror,
    Chaos
}

// Manages the main menu, game mode selection, UI panels, and starting or restarting the game.
public class MainMenuManager : MonoBehaviour
{
    [Header("Selected Game Mode")]
    // Stores the currently selected game mode. Horror Mode is selected by default.
    public GameMode SelectedMode { get; private set; } = GameMode.Horror;

    [Header("Menu")]
    // Controls the visibility and interaction of the main menu.
    public CanvasGroup menuCanvas;

    [Header("Menu Buttons")]
    // References to the buttons displayed on the main menu.
    public GameObject horrorModeButton;
    public GameObject chaosModeButton;
    public GameObject controlsButton;
    public GameObject aboutButton;

    [Header("Information Panels")]
    // Panels containing additional game information.
    public GameObject controlsPanel;
    public GameObject aboutPanel;

    [Header("Panel Animation")]
    // Controls how quickly information panels open and how small they appear initially.
    public float panelAnimationDuration = 0.3f;
    public float panelStartScale = 0.1f;

    [Header("Game Objects")]
    // References to the main gameplay systems and UI elements.
    public GameObject warehouseGenerator;
    public FirstPersonController playerController;
    public PlayerInteraction playerInteraction;
    public Image crosshair;
    public GameObject customCursor;

    [Header("Audio")]
    // Audio sources used for the warehouse ambience and main menu music.
    public AudioSource warehouseAmbience;
    public AudioSource menuMusic;

    [Header("UI Sounds")]
    // Audio sources for button clicks and hover effects.
    public AudioSource uiClickAudio;
    public AudioSource xHoverAudio;

    // Handles displaying or hiding the money UI depending on the selected mode.
    public MoneyManager moneyManager;

    // Selects Horror Mode and starts the game.
    public void StartHorrorMode()
    {
        SelectedMode = GameMode.Horror;
        StartGame();
    }

    // Selects Chaos Mode and starts the game.
    public void StartChaosMode()
    {
        SelectedMode = GameMode.Chaos;
        StartGame();
    }

    // Initializes the selected game mode and transitions from the menu into gameplay.
    public void StartGame()
    {
        // Initialize the money UI based on whether Chaos Mode was selected.
        moneyManager.InitializeMoneyUI(
            SelectedMode == GameMode.Chaos
        );

        // Hide and disable interaction with the main menu.
        menuCanvas.alpha = 0f;
        menuCanvas.interactable = false;
        menuCanvas.blocksRaycasts = false;
        customCursor.SetActive(false);
        menuMusic.Stop();

        // Activate the warehouse generator to begin generating the game environment.
        warehouseGenerator.SetActive(true);

        // Enable player movement and interaction.
        playerController.enabled = true;
        playerInteraction.enabled = true;

        // Display the player's crosshair during gameplay.
        crosshair.gameObject.SetActive(true);

        // Only play the warehouse ambience in Horror Mode.
        if (SelectedMode == GameMode.Horror)
        {
            warehouseAmbience.Play();
        }

        // Lock and hide the mouse cursor so the player can control the camera.
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Reloads the current scene to return the player to the main menu.
    public void ReturnToMainMenu()
    {
        // Restore normal game speed in case gameplay was paused during an ending or cinematic.
        Time.timeScale = 1f;

        // Skip the intro sequence the next time the scene loads.
        IntroManager.SkipIntroOnNextLoad = true;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    // Opens the Controls panel and animates it from the Controls button's position.
    public void OpenControls()
    {
        // Play the menu button click sound.
        uiClickAudio.PlayOneShot(uiClickAudio.clip);

        // Hide the main menu buttons and display the Controls panel.
        SetMenuButtons(false);
        controlsPanel.SetActive(true);

        // Animate the panel from the button that opened it to its normal position.
        StartCoroutine(AnimatePanel(
            controlsPanel.GetComponent<RectTransform>(),
            controlsButton.GetComponent<RectTransform>()
        ));
    }

    // Opens the About panel and animates it from the About button's position.
    public void OpenAbout()
    {
        // Play the menu button click sound.
        uiClickAudio.PlayOneShot(uiClickAudio.clip);

        // Hide the main menu buttons and display the About panel.
        SetMenuButtons(false);
        aboutPanel.SetActive(true);

        // Animate the panel from the button that opened it to its normal position.
        StartCoroutine(AnimatePanel(
            aboutPanel.GetComponent<RectTransform>(),
            aboutButton.GetComponent<RectTransform>()
        ));
    }

    // Closes the Controls panel and restores the main menu buttons.
    public void CloseControls()
    {
        controlsPanel.SetActive(false);
        SetMenuButtons(true);
    }

    // Closes the About panel and restores the main menu buttons.
    public void CloseAbout()
    {
        aboutPanel.SetActive(false);
        SetMenuButtons(true);
    }

    // Shows or hides all main menu buttons depending on the supplied value.
    private void SetMenuButtons(bool visible)
    {
        horrorModeButton.SetActive(visible);
        chaosModeButton.SetActive(visible);
        controlsButton.SetActive(visible);
        aboutButton.SetActive(visible);
    }

    // Plays the hover sound when the player moves the cursor over the X button.
    public void PlayXHoverSound()
    {
        xHoverAudio.PlayOneShot(xHoverAudio.clip);
    }

    // Animates an information panel from the position of the button that opened it.
    private IEnumerator AnimatePanel(RectTransform panel, RectTransform sourceButton)
    {
        // Remember the panel's original position and scale.
        Vector2 targetPosition = panel.anchoredPosition;
        Vector3 targetScale = panel.localScale;

        // Use the source button's position as the animation's starting point.
        Vector2 startPosition = sourceButton.anchoredPosition;

        // Move the panel to the starting position and shrink it before animating.
        panel.anchoredPosition = startPosition;
        panel.localScale = targetScale * panelStartScale;

        float elapsed = 0f;

        // Gradually move and scale the panel until the animation duration is reached.
        while (elapsed < panelAnimationDuration)
        {
            // Use unscaled time so the animation works even if gameplay is paused.
            elapsed += Time.unscaledDeltaTime;

            // Calculate animation progress between 0 and 1.
            float progress = Mathf.Clamp01(elapsed / panelAnimationDuration);

            // Apply a smooth ease-out effect so the panel moves quickly at first
            // and gradually slows down as it reaches its final position.
            float easedProgress = 1f - Mathf.Pow(1f - progress, 3f);

            // Move the panel from the button's position to its original position.
            panel.anchoredPosition = Vector2.Lerp(
                startPosition,
                targetPosition,
                easedProgress
            );

            // Gradually scale the panel up to its original size.
            panel.localScale = Vector3.Lerp(
                targetScale * panelStartScale,
                targetScale,
                easedProgress
            );

            yield return null;
        }

        // Ensure the panel finishes at its exact original position and scale.
        panel.anchoredPosition = targetPosition;
        panel.localScale = targetScale;
    }
}