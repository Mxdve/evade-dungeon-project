
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using StarterAssets;

public class VirusEventManager : MonoBehaviour
{
    [Header("Player")]
    public FirstPersonController playerController;

    [Header("Virus Popup")]
    public GameObject virusPopup;
    public RectTransform virusPopupRect;
    public Button closeButton;

    [Header("Virus Music")]
    public AudioSource virusMusic;

    private bool virusActive = false;
    public bool IsVirusActive => virusActive;

    [Header("Popup Position")]
    public float randomX = 400f;
    public float randomY = 160f;

    private void Start()
    {
        virusPopup.SetActive(false);
        closeButton.onClick.AddListener(CloseVirusPopup);
    }

    public void StartVirus()
    {
        if (virusActive)
            return;

        virusActive = true;

        virusMusic.loop = true;
        virusMusic.Play();

        StartCoroutine(VirusPopupTimer());

        Debug.Log("THE VIRUS HAS BEGUN!");
    }

    private IEnumerator VirusPopupTimer()
    {
        while (virusActive)
        {
            float waitTime = Random.Range(10f, 15f);

            yield return new WaitForSeconds(waitTime);

            if (!virusActive)
                yield break;

            ShowVirusPopup();
        }
    }

    public void ShowVirusPopup()
    {
        float x = Random.Range(-randomX, randomX);
        float y = Random.Range(-randomY, randomY);

        virusPopupRect.anchoredPosition = new Vector2(x, y);

        playerController.SetMovementFrozen(true);

        virusPopup.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void CloseVirusPopup()
    {
        virusPopup.SetActive(false);

        playerController.SetMovementFrozen(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Debug.Log("Virus popup dismissed!");
    }

    public void EndVirus()
    {
        if (!virusActive)
            return;

        virusActive = false;

        virusMusic.Stop();

        virusPopup.SetActive(false);

        playerController.SetMovementFrozen(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Debug.Log("THE VIRUS HAS ENDED!");
    }
}
