using UnityEngine;

public class EscapeTrigger : MonoBehaviour
{
    private GameEndingManager gameEndingManager;
    private MainMenuManager mainMenuManager;
    private ChaosFloorManager chaosFloorManager;

    private bool hasTriggered = false;

    private void Start()
    {
        gameEndingManager =
            FindObjectOfType<GameEndingManager>();

        mainMenuManager =
            FindObjectOfType<MainMenuManager>();

        chaosFloorManager =
            FindObjectOfType<ChaosFloorManager>();
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(
            "EscapeTrigger detected: " + other.name +
            " | Already triggered: " + hasTriggered
        );

        if (hasTriggered)
            return;

        CharacterController player =
            other.GetComponent<CharacterController>();

        if (player == null)
        {
            Debug.Log("Collider does not have a CharacterController!");
            return;
        }

        hasTriggered = true;

        Debug.Log("PLAYER ESCAPED!");

        if (mainMenuManager.SelectedMode == GameMode.Horror)
        {
            if (gameEndingManager != null)
                gameEndingManager.StartEnding();
        }
        else if (mainMenuManager.SelectedMode == GameMode.Chaos)
        {
            if (chaosFloorManager != null)
                chaosFloorManager.AdvanceFloor();
        }
    }

    public void ResetTrigger()
    {
        hasTriggered = false;

        Debug.Log("Escape trigger reset for new floor!");
    }
}
