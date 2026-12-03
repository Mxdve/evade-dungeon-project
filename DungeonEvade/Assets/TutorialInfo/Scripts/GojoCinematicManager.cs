
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.UI;

public class GojoCinematicManager : MonoBehaviour
{
    [Header("Gojo Cinematic")]
    public GameObject cinematicCanvas;
    public VideoPlayer videoPlayer;

    [Header("Chaos Ending")]
    public GameObject endingCanvas;
    public VideoPlayer endingVideoPlayer;
    public Button returnToMenuButton;
    public MainMenuManager mainMenuManager;
    public CanvasGroup returnButtonCanvasGroup;

    private bool cinematicPlaying = false;
    private bool buttonFadingIn = false;
    public float buttonFadeDuration = 1.5f;

    private void Start()
    {
        cinematicCanvas.SetActive(false);
        endingCanvas.SetActive(false);

        returnToMenuButton.gameObject.SetActive(true);
        returnButtonCanvasGroup.alpha = 0f;
        returnButtonCanvasGroup.interactable = false;
        returnButtonCanvasGroup.blocksRaycasts = false;

        videoPlayer.playOnAwake = false;
        videoPlayer.isLooping = false;
        videoPlayer.timeUpdateMode =
            VideoTimeUpdateMode.UnscaledGameTime;

        endingVideoPlayer.playOnAwake = false;
        endingVideoPlayer.isLooping = false;
        endingVideoPlayer.timeUpdateMode =
            VideoTimeUpdateMode.UnscaledGameTime;

        videoPlayer.loopPointReached += OnVideoFinished;
        endingVideoPlayer.loopPointReached += OnEndingFinished;
    }

    public void PlayCinematic()
    {
        if (cinematicPlaying) return;

        cinematicPlaying = true;
        FindFirstObjectByType<MoneyManager>()?.HideMoneyUI();

        Time.timeScale = 0f;

        cinematicCanvas.SetActive(true);
        videoPlayer.Play();

        Debug.Log("GOJO CINEMATIC STARTED!");
    }

    private void OnVideoFinished(VideoPlayer source)
    {
        Debug.Log("GOJO CINEMATIC FINISHED!");

        cinematicCanvas.SetActive(false);

        // Unlock the actual mouse position.
        Cursor.lockState = CursorLockMode.None;

        // Hide the Windows cursor.
        Cursor.visible = false;

        // Show the custom red cursor.
        mainMenuManager.customCursor.SetActive(true);

        endingCanvas.SetActive(true);
        endingVideoPlayer.Play();

        Debug.Log("CHAOS ENDING STARTED!");
    }

    private void OnEndingFinished(VideoPlayer source)
    {
        Debug.Log("CHAOS ENDING FINISHED!");

        ReturnToMainMenu();
    }

    private void Update()
    {
        if (endingVideoPlayer.isPlaying)
        {
            if (endingVideoPlayer.time >= 10f &&
                !buttonFadingIn)
            {
                buttonFadingIn = true;

                returnButtonCanvasGroup.interactable = true;
                returnButtonCanvasGroup.blocksRaycasts = true;

                Debug.Log("RETURN TO MENU BUTTON FADING IN!");
            }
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

    public void ReturnToMainMenu()
    {
        if (!cinematicPlaying) return;

        Debug.Log("RETURNING TO MAIN MENU!");

        Time.timeScale = 1f;

        videoPlayer.Stop();
        endingVideoPlayer.Stop();

        cinematicCanvas.SetActive(false);
        endingCanvas.SetActive(false);

        mainMenuManager.ReturnToMainMenu();
    }
}
