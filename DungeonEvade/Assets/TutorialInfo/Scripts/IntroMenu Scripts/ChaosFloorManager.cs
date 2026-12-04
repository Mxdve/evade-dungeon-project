using System.Collections;
using UnityEngine;
using TMPro;

// Manages floor progression in Chaos Mode, including warehouse generation,
// enemy spawning, Gojo Orb spawning, transitions, and upgrade shop access.
public class ChaosFloorManager : MonoBehaviour
{
    [Header("Floor")]
    // Tracks the player's current floor. The game begins on Floor 1.
    public int CurrentFloor { get; private set; } = 1;

    [Header("Generation")]
    // References to the systems responsible for creating and preparing each warehouse.
    public WarehouseGenerator warehouseGenerator;
    public TemplateRoomFiller roomFiller;
    public RuntimeNavMeshBuilder navMeshBuilder;
    public KeySpawner keySpawner;
    public PlayerSpawner playerSpawner;

    [Header("Gojo Orb")]
    // Prefab and warning UI used when spawning the Gojo Orb.
    public GameObject gojoOrbPrefab;
    public OrbWarningUI orbWarningUI;

    // Percentage chance that a Gojo Orb will spawn on each floor.
    [Range(0f, 100f)]
    public float gojoOrbSpawnChance = 50f;

    [Header("Player")]
    // Reference to the player GameObject used when repositioning the player between floors.
    public GameObject player;

    [Header("Virus Event")]
    // Reference to the system that controls the Virus event.
    public VirusEventManager virusEventManager;

    [Header("Money")]
    // Handles money rewards when the player completes a floor.
    public MoneyManager moneyManager;

    [Header("Upgrade Shop")]
    // Handles the upgrade shop that becomes available starting on Floor 2.
    public UpgradeShopManager upgradeShopManager;

    [Header("Transition UI")]
    // UI and audio used during transitions between warehouse floors.
    public CanvasGroup transitionCanvas;
    public TMP_Text floorText;
    public TMP_Text subtitleText;
    public AudioSource elevatorMusic;

    [Header("Transition Settings")]
    // Controls how long the screen fade takes and how long the new floor waits before appearing.
    public float fadeDuration = 1.5f;
    public float generationWait = 1f;

    // Prevents multiple floor generation sequences from running simultaneously.
    private bool generatingFloor = false;

    // Waits for the initial warehouse rooms to finish generating before checking the game mode.
    private IEnumerator Start()
    {
        while (roomFiller == null || !roomFiller.GenerationComplete)
        {
            yield return null;
        }

        // Only attempt to spawn the Gojo Orb if the player selected Chaos Mode.
        MainMenuManager menuManager = FindObjectOfType<MainMenuManager>();

        if (menuManager != null &&
            menuManager.SelectedMode == GameMode.Chaos)
        {
            SpawnGojoOrb();
        }
    }

    // Called when the player completes a floor and needs to advance to the next one.
    public void AdvanceFloor()
    {
        // Ignore the request if another floor is already being generated.
        if (generatingFloor) return;

        // Start the next floor generation process.
        StartCoroutine(GenerateNextFloor());
    }

    // Handles the complete transition from the current floor to the next floor.
    private IEnumerator GenerateNextFloor()
    {
        generatingFloor = true;

        // Stop any active Virus event before leaving the current floor.
        if (virusEventManager != null)
        {
            virusEventManager.EndVirus();
        }

        // Check the selected game mode and award the floor completion money reward.
        MainMenuManager modeManager = FindObjectOfType<MainMenuManager>();

        if (modeManager != null &&
            modeManager.SelectedMode == GameMode.Chaos &&
            moneyManager != null)
        {
            moneyManager.CompleteFloor(CurrentFloor);
        }

        // Increase the floor counter for the upcoming warehouse.
        CurrentFloor++;

        // Remove any active X-ray effect before entering the next floor.
        if (upgradeShopManager != null &&
            upgradeShopManager.keyXRayManager != null)
        {
            upgradeShopManager.keyXRayManager.DeactivateXRay();
        }

        // Reset the X-ray upgrade's floor-specific state.
        if (upgradeShopManager != null)
        {
            upgradeShopManager.ResetXrayForNewFloor();
        }

        // Reset the player's collected key count for the new floor.
        MainMenuManager menuManager =
            FindObjectOfType<MainMenuManager>();

        if (menuManager != null &&
            menuManager.playerInteraction != null)
        {
            menuManager.playerInteraction.ResetKeysForNewFloor();
        }

        // Reset temporary NextBot speed effects from the previous floor.
        NextBot[] nextBots = FindObjectsOfType<NextBot>();

        foreach (NextBot bot in nextBots)
        {
            bot.ResetSpeed();
        }

        // Display the transition screen and prevent player interaction with the UI.
        transitionCanvas.gameObject.SetActive(true);
        transitionCanvas.alpha = 0f;
        transitionCanvas.interactable = false;
        transitionCanvas.blocksRaycasts = true;

        // Update the transition screen with the upcoming floor number.
        floorText.text = "FLOOR " + CurrentFloor;
        subtitleText.text = "Preparing next warehouse...";

        // Disable player movement and interaction while the warehouse is being replaced.
        if (menuManager != null)
        {
            if (menuManager.playerController != null)
                menuManager.playerController.enabled = false;

            if (menuManager.playerInteraction != null)
                menuManager.playerInteraction.enabled = false;

            if (menuManager.crosshair != null)
                menuManager.crosshair.gameObject.SetActive(false);
        }

        // Play elevator music during the floor transition.
        elevatorMusic.Play();

        // Fade to black before removing the previous warehouse.
        yield return FadeCanvas(1f);

        // Remove all NextBots from the previous floor.
        if (playerSpawner != null)
        {
            playerSpawner.RemoveAllNextBots();
        }

        // Destroy the previous warehouse and wait a frame before generating the next one.
        Destroy(warehouseGenerator.currentWarehouse);
        yield return null;

        // Generate a completely new warehouse and fill it with room prefabs.
        warehouseGenerator.GenerateWarehouse();
        yield return roomFiller.GenerateRooms();

        // Reset escape triggers so they can be used again on the new floor.
        EscapeTrigger[] escapeTriggers =
            FindObjectsOfType<EscapeTrigger>();

        foreach (EscapeTrigger trigger in escapeTriggers)
        {
            trigger.ResetTrigger();
        }

        Debug.Log("All escape triggers reset for new floor!");

        // Attempt to spawn a Gojo Orb in the newly generated warehouse.
        SpawnGojoOrb();

        // Build the NavMesh and spawn the required keys for the new floor.
        yield return navMeshBuilder.BuildNavMesh();
        yield return keySpawner.SpawnKeys();

        // Find the player spawn point in the newly generated warehouse.
        GameObject spawnPoint = GameObject.Find("PlayerSpawnPoint");

        if (spawnPoint != null)
        {
            // Temporarily disable the CharacterController to safely reposition the player.
            CharacterController controller =
                player.GetComponent<CharacterController>();

            if (controller != null)
                controller.enabled = false;

            // Move and rotate the player to the new warehouse's spawn point.
            player.transform.position = spawnPoint.transform.position;
            player.transform.rotation = spawnPoint.transform.rotation;

            // Re-enable the CharacterController after repositioning.
            if (controller != null)
                controller.enabled = true;
        }

        Debug.Log("FLOOR " + CurrentFloor + " READY!");

        // Wait before revealing the new warehouse.
        // Realtime waiting continues even if the game's time scale is paused.
        yield return new WaitForSecondsRealtime(generationWait);

        // Stop the elevator music after the new floor is ready.
        elevatorMusic.Stop();

        // Fade back into the newly generated warehouse.
        yield return FadeCanvas(0f);

        // Hide the transition screen and restore normal UI interaction.
        transitionCanvas.blocksRaycasts = false;
        transitionCanvas.gameObject.SetActive(false);

        // Open the upgrade shop starting on Floor 2.
        if (CurrentFloor >= 2 && upgradeShopManager != null)
        {
            // Keep the player controls disabled while the shop is open.
            if (menuManager != null)
            {
                if (menuManager.playerController != null)
                    menuManager.playerController.enabled = false;

                if (menuManager.playerInteraction != null)
                    menuManager.playerInteraction.enabled = false;

                if (menuManager.crosshair != null)
                    menuManager.crosshair.gameObject.SetActive(false);
            }

            // Unlock and display the mouse cursor so the player can use the shop.
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            // Activate the shop and update its displayed information.
            upgradeShopManager.gameObject.SetActive(true);
            upgradeShopManager.UpdateShopUI();

            // Wait until the player closes the shop before continuing.
            while (upgradeShopManager.gameObject.activeSelf)
            {
                yield return null;
            }

            // Lock and hide the cursor again after the shop closes.
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        // Restore player movement, interaction, and the crosshair after the transition.
        if (menuManager != null)
        {
            if (menuManager.playerController != null)
                menuManager.playerController.enabled = true;

            if (menuManager.playerInteraction != null)
                menuManager.playerInteraction.enabled = true;

            if (menuManager.crosshair != null)
                menuManager.crosshair.gameObject.SetActive(true);
        }

        // Start the new floor's NextBot countdown and spawning process.
        if (playerSpawner != null)
        {
            yield return playerSpawner.SpawnNextBotsForCurrentFloor();
        }

        // Allow another floor transition once generation is complete.
        generatingFloor = false;
    }

    // Gradually fades the transition canvas to the requested transparency.
    private IEnumerator FadeCanvas(float targetAlpha)
    {
        // Store the starting transparency and reset the animation timer.
        float startingAlpha = transitionCanvas.alpha;
        float elapsed = 0f;

        // Continue fading until the specified duration has passed.
        while (elapsed < fadeDuration)
        {
            // Use unscaled time so the transition works even when gameplay is paused.
            elapsed += Time.unscaledDeltaTime;

            // Gradually interpolate between the starting and target transparency.
            transitionCanvas.alpha = Mathf.Lerp(
                startingAlpha,
                targetAlpha,
                elapsed / fadeDuration
            );

            yield return null;
        }

        // Ensure the canvas reaches its exact target transparency.
        transitionCanvas.alpha = targetAlpha;
    }

    // Randomly spawns a Gojo Orb in one of the available OrbSpawn locations.
    private void SpawnGojoOrb()
    {
        // Generate a random value to determine whether the orb will spawn.
        float roll = Random.Range(0f, 100f);

        // Skip spawning if the random roll does not meet the configured spawn chance.
        if (roll >= gojoOrbSpawnChance)
        {
            Debug.Log("No Gojo Orb spawned on Floor " + CurrentFloor);
            return;
        }

        // Find all available locations marked with the OrbSpawn tag.
        GameObject[] spawnPoints = GameObject.FindGameObjectsWithTag("OrbSpawn");

        // Stop if the generated warehouse does not contain any orb spawn locations.
        if (spawnPoints.Length == 0)
        {
            Debug.LogWarning("No OrbSpawn points found!");
            return;
        }

        // Make sure the Gojo Orb prefab has been assigned.
        if (gojoOrbPrefab == null)
        {
            Debug.LogError("Gojo Orb Prefab is missing!");
            return;
        }

        // Randomly select one of the available orb spawn locations.
        int randomIndex = Random.Range(0, spawnPoints.Length);

        Transform spawnPoint = spawnPoints[randomIndex].transform;

        // Instantiate the orb inside the currently generated warehouse.
        GameObject orb = Instantiate(
            gojoOrbPrefab,
            spawnPoint.position,
            spawnPoint.rotation,
            warehouseGenerator.currentWarehouse.transform
        );

        // Get the orb's spawning component and the trigger attached to its room.
        GojoOrbSpawner orbSpawner = orb.GetComponent<GojoOrbSpawner>();

        OrbRoomTrigger roomTrigger =
            spawnPoints[randomIndex].GetComponent<OrbRoomTrigger>();

        // Connect the room trigger to the newly spawned orb.
        if (orbSpawner != null && roomTrigger != null)
        {
            roomTrigger.orb = orbSpawner;
        }

        // Display the warning UI if it has been assigned.
        if (orbWarningUI != null)
        {
            orbWarningUI.ShowWarning();
        }

        Debug.Log("Gojo Orb spawned in: " + spawnPoints[randomIndex].name);
    }
}