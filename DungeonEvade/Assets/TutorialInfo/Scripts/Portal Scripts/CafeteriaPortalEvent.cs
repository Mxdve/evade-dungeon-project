
using UnityEngine;

public class CafeteriaPortalEvent : MonoBehaviour
{
    [Header("Event Settings")]
    [Range(0f, 100f)]
    public float eventChance = 50f;

    private bool hasTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered) return;
        if (!other.CompareTag("Player")) return;

        // Only allow this event in Chaos Mode.
        MainMenuManager menuManager =
            FindObjectOfType<MainMenuManager>();

        if (menuManager == null ||
            menuManager.SelectedMode != GameMode.Chaos)
        {
            return;
        }

        hasTriggered = true;

        float roll = Random.Range(0f, 100f);

        if (roll < eventChance)
        {
            Debug.Log("CAFETERIA PORTAL EVENT ACTIVATED!");

            CafeteriaPortalSequence sequence =
                GetComponent<CafeteriaPortalSequence>();

            if (sequence != null)
            {
                sequence.StartCoroutine(sequence.EmergePortal());
            }
        }
        else
        {
            Debug.Log("No cafeteria portal event this floor.");
        }
    }
}
