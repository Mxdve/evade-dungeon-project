using System.Collections;
using TMPro;
using UnityEngine;

// Displays temporary messages on the screen when the player interacts with treasure chests.
public class TreasureMessageManager : MonoBehaviour
{
    // Reference to the TextMeshPro UI element used to display messages.
    public TextMeshProUGUI messageText;

    // How long each message remains visible on the screen.
    public float messageDuration = 2f;

    // Keeps track of the currently running message coroutine.
    private Coroutine messageCoroutine;

    // Called by other scripts whenever a treasure chest message needs to be displayed.
    public void ShowMessage(string message)
    {
        // Stop the previous message if one is already being displayed.
        if (messageCoroutine != null)
        {
            StopCoroutine(messageCoroutine);
        }

        // Start a new coroutine to display the requested message.
        messageCoroutine = StartCoroutine(DisplayMessage(message));
    }

    // Start a new coroutine to display the requested message.
    private IEnumerator DisplayMessage(string message)
    {
        // Set the UI text to the new message and make it visible.
        messageText.text = message;
        messageText.gameObject.SetActive(true);

        // Wait for the message duration before hiding it.
        yield return new WaitForSeconds(messageDuration);

        // Hide the message and clear the coroutine reference.
        messageText.gameObject.SetActive(false);
        messageCoroutine = null;
    }
}
