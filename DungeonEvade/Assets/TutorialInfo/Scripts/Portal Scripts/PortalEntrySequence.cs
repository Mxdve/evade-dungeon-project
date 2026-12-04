
using System.Collections;
using UnityEngine;
using UnityEngine.Video;
using StarterAssets;

public class PortalEntrySequence : MonoBehaviour
{
    [Header("Movement")]
    public float forwardDistance = 1.2f;
    public float movementDuration = 0.8f;

    [Header("Cutscene")]
    public GameObject cutsceneCanvas;
    public VideoPlayer videoPlayer;
    public AudioSource portalAudioSource;
    public PortalEndingManager portalEndingManager;

    [Header("Fade Settings")]
    public float transitionFadeDuration = 1.5f;

    private bool hasEntered = false;

    private FirstPersonController playerController;
    private CharacterController characterController;
    private PlayerInteraction playerInteraction;

    private void OnTriggerEnter(Collider other)
    {
        if (hasEntered || !other.CompareTag("Player"))
            return;

        hasEntered = true;

        playerController =
            other.GetComponent<FirstPersonController>();

        characterController =
            other.GetComponent<CharacterController>();

        playerInteraction =
            other.GetComponent<PlayerInteraction>();

        if (playerController == null || characterController == null)
        {
            Debug.LogError("Portal could not find the player's controllers!");
            return;
        }

        StartCoroutine(EnterPortal());
    }

    private IEnumerator EnterPortal()
    {
        FindFirstObjectByType<MoneyManager>()?.HideMoneyUI();

        // Disable player controls and interaction.
        playerController.enabled = false;

        if (playerInteraction != null)
            playerInteraction.enabled = false;

        // Pause gameplay audio while entering the portal.
        AudioListener.pause = true;

        // Move the player toward the portal center.
        Vector3 startingPosition = characterController.transform.position;

        Vector3 direction = transform.position - startingPosition;
        direction.y = 0f;
        direction.Normalize();

        Vector3 targetPosition =
            startingPosition + direction * forwardDistance;

        float elapsed = 0f;

        characterController.enabled = false;

        while (elapsed < movementDuration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(
                elapsed / movementDuration
            );

            characterController.transform.position = Vector3.Lerp(
                startingPosition,
                targetPosition,
                progress
            );

            yield return null;
        }

        characterController.transform.position = targetPosition;

        // Pause the game.
        Time.timeScale = 0f;

        // Activate the cutscene.
        cutsceneCanvas.SetActive(true);

        // Make the cutscene visible.
        CanvasGroup canvasGroup = cutsceneCanvas.GetComponent<CanvasGroup>();

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1f;
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
        }

        // Play the video.
        FindFirstObjectByType<MoneyManager>()?.HideMoneyUI();

        videoPlayer.time = 0;
        videoPlayer.Play();

        // Wait until the video is prepared.
        while (!videoPlayer.isPrepared)
        {
            yield return null;
        }

        // Wait until playback actually begins.
        while (!videoPlayer.isPlaying)
        {
            yield return null;
        }

        // Wait until the video finishes.
        while (videoPlayer.isPlaying)
        {
            yield return null;
        }

        // Fade out the first portal cutscene.
        CanvasGroup cutsceneGroup =
            cutsceneCanvas.GetComponent<CanvasGroup>();

        if (cutsceneGroup != null)
        {
            float fadeElapsed = 0f;
            float startingAlpha = cutsceneGroup.alpha;

            while (fadeElapsed < transitionFadeDuration)
            {
                fadeElapsed += Time.unscaledDeltaTime;

                cutsceneGroup.alpha = Mathf.Lerp(
                    startingAlpha,
                    0f,
                    Mathf.Clamp01(fadeElapsed / transitionFadeDuration)
                );

                yield return null;
            }

            cutsceneGroup.alpha = 0f;
        }

        Debug.Log("Portal cutscene finished! Starting portal ending...");

        // Hide the first cutscene.
        cutsceneCanvas.SetActive(false);

        // Unlock the mouse for the ending.
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = false;

        // Show the custom cursor.
        if (portalEndingManager != null &&
            portalEndingManager.mainMenuManager != null &&
            portalEndingManager.mainMenuManager.customCursor != null)
        {
            portalEndingManager.mainMenuManager.customCursor.SetActive(true);
        }
        else
        {
            Debug.LogError("Portal ending manager or custom cursor is missing!");
        }

        // Start the second video.
        portalEndingManager.PlayEnding();
    }
}
