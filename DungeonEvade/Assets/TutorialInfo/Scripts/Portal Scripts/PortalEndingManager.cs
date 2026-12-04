
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.UI;
using System.Collections;

public class PortalEndingManager : MonoBehaviour
{
    [Header("Portal Ending")]
    public GameObject endingCanvas;
    public CanvasGroup blackTransition;
    public VideoPlayer endingVideoPlayer;

    [Header("Return To Menu")]
    public Button returnToMenuButton;
    public CanvasGroup returnButtonCanvasGroup;
    public MainMenuManager mainMenuManager;

    [Header("Button Settings")]
    public float buttonFadeDuration = 1.5f;
    public float buttonAppearTime = 10f;

    private bool endingPlaying = false;
    private bool buttonFadingIn = false;

    private void Start()
    {
        endingCanvas.SetActive(false);

        blackTransition.alpha = 0f;
        blackTransition.gameObject.SetActive(false);

        returnToMenuButton.gameObject.SetActive(true);
        returnButtonCanvasGroup.alpha = 0f;
        returnButtonCanvasGroup.interactable = false;
        returnButtonCanvasGroup.blocksRaycasts = false;

        // Connect the button through code.
        returnToMenuButton.onClick.RemoveListener(ReturnToMainMenu);
        returnToMenuButton.onClick.AddListener(ReturnToMainMenu);

        endingVideoPlayer.playOnAwake = false;
        endingVideoPlayer.isLooping = false;
        endingVideoPlayer.timeUpdateMode =
            VideoTimeUpdateMode.UnscaledGameTime;

        endingVideoPlayer.loopPointReached += OnEndingFinished;
    }

    public void PlayEnding()
    {
        if (endingPlaying) return;

        endingPlaying = true;
        StartCoroutine(PlayEndingSequence());

        Debug.Log("PORTAL ENDING STARTED!");
    }

    private IEnumerator PlayEndingSequence()
    {
        // Fade to black before showing the outro.
        blackTransition.gameObject.SetActive(true);
        blackTransition.alpha = 0f;

        float elapsed = 0f;

        while (elapsed < buttonFadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            blackTransition.alpha = Mathf.Clamp01(
                elapsed / buttonFadeDuration
            );
            yield return null;
        }

        blackTransition.alpha = 1f;

        // Start the outro while the screen is black.
        endingCanvas.SetActive(true);

        CanvasGroup endingGroup =
            endingCanvas.GetComponent<CanvasGroup>();

        if (endingGroup != null)
            endingGroup.alpha = 1f;

        endingVideoPlayer.time = 0;
        endingVideoPlayer.Play();

        // Fade away the black screen to reveal the outro.
        elapsed = 0f;

        while (elapsed < buttonFadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            blackTransition.alpha = 1f - Mathf.Clamp01(
                elapsed / buttonFadeDuration
            );
            yield return null;
        }

        blackTransition.alpha = 0f;
        blackTransition.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (endingVideoPlayer.isPlaying &&
            endingVideoPlayer.time >= buttonAppearTime &&
            !buttonFadingIn)
        {
            buttonFadingIn = true;
            returnButtonCanvasGroup.interactable = true;
            returnButtonCanvasGroup.blocksRaycasts = true;

            Debug.Log("PORTAL RETURN BUTTON FADING IN!");
        }

        if (buttonFadingIn &&
            returnButtonCanvasGroup.alpha < 1f)
        {
            returnButtonCanvasGroup.alpha +=
                Time.unscaledDeltaTime / buttonFadeDuration;

            returnButtonCanvasGroup.alpha =
                Mathf.Clamp01(returnButtonCanvasGroup.alpha);
        }
    }

    private void OnEndingFinished(VideoPlayer source)
    {
        Debug.Log("PORTAL ENDING FINISHED!");
        ReturnToMainMenu();
    }

    public void ReturnToMainMenu()
    {
        if (!endingPlaying) return;

        Debug.Log("RETURNING TO MAIN MENU FROM PORTAL!");

        Time.timeScale = 1f;
        AudioListener.pause = false;

        endingVideoPlayer.Stop();
        endingCanvas.SetActive(false);

        mainMenuManager.ReturnToMainMenu();
    }
}
