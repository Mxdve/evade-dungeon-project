
using System.Collections;
using UnityEngine;
using TMPro;

public class ChaosFloorManager : MonoBehaviour
{
    [Header("Floor")]
    public int CurrentFloor { get; private set; } = 1;

    [Header("Generation")]
    public WarehouseGenerator warehouseGenerator;
    public TemplateRoomFiller roomFiller;
    public RuntimeNavMeshBuilder navMeshBuilder;
    public KeySpawner keySpawner;
    public PlayerSpawner playerSpawner;

    [Header("Gojo Orb")]
    public GameObject gojoOrbPrefab;
    public OrbWarningUI orbWarningUI;
    [Range(0f, 100f)]
    public float gojoOrbSpawnChance = 50f;

    [Header("Player")]
    public GameObject player;

    [Header("Virus Event")]
    public VirusEventManager virusEventManager;

    [Header("Money")]
    public MoneyManager moneyManager;

    [Header("Upgrade Shop")]
    public UpgradeShopManager upgradeShopManager;

    [Header("Transition UI")]
    public CanvasGroup transitionCanvas;
    public TMP_Text floorText;
    public TMP_Text subtitleText;
    public AudioSource elevatorMusic;

    [Header("Transition Settings")]
    public float fadeDuration = 1.5f;
    public float generationWait = 1f;

    private bool generatingFloor = false;

    private IEnumerator Start()
    {
        while (roomFiller == null || !roomFiller.GenerationComplete)
        {
            yield return null;
        }

        MainMenuManager menuManager = FindObjectOfType<MainMenuManager>();

        if (menuManager != null &&
            menuManager.SelectedMode == GameMode.Chaos)
        {
            SpawnGojoOrb();
        }
    }

    public void AdvanceFloor()
    {
        if (generatingFloor) return;

        StartCoroutine(GenerateNextFloor());
    }

    private IEnumerator GenerateNextFloor()
    {
        generatingFloor = true;

        if (virusEventManager != null)
        {
            virusEventManager.EndVirus();
        }

        MainMenuManager modeManager = FindObjectOfType<MainMenuManager>();

        if (modeManager != null &&
            modeManager.SelectedMode == GameMode.Chaos &&
            moneyManager != null)
        {
            moneyManager.CompleteFloor(CurrentFloor);
        }

        CurrentFloor++;

        if (upgradeShopManager != null &&
            upgradeShopManager.keyXRayManager != null)
        {
            upgradeShopManager.keyXRayManager.DeactivateXRay();
        }

        if (upgradeShopManager != null)
        {
            upgradeShopManager.ResetXrayForNewFloor();
        }

        MainMenuManager menuManager =
            FindObjectOfType<MainMenuManager>();

        if (menuManager != null &&
            menuManager.playerInteraction != null)
        {
            menuManager.playerInteraction.ResetKeysForNewFloor();
        }

        // Reset temporary effects from the previous floor.
        NextBot[] nextBots = FindObjectsOfType<NextBot>();

        foreach (NextBot bot in nextBots)
        {
            bot.ResetSpeed();
        }

        // Show transition screen
        transitionCanvas.gameObject.SetActive(true);
        transitionCanvas.alpha = 0f;
        transitionCanvas.interactable = false;
        transitionCanvas.blocksRaycasts = true;

        floorText.text = "FLOOR " + CurrentFloor;
        subtitleText.text = "Preparing next warehouse...";

        if (menuManager != null)
        {
            if (menuManager.playerController != null)
                menuManager.playerController.enabled = false;

            if (menuManager.playerInteraction != null)
                menuManager.playerInteraction.enabled = false;

            if (menuManager.crosshair != null)
                menuManager.crosshair.gameObject.SetActive(false);
        }

        elevatorMusic.Play();

        // Fade to black
        // Fade to black
        yield return FadeCanvas(1f);

        // Remove previous floor NextBots.
        if (playerSpawner != null)
        {
            playerSpawner.RemoveAllNextBots();
        }

        // Remove the previous warehouse
        Destroy(warehouseGenerator.currentWarehouse);
        yield return null;

        // Generate the next warehouse
        warehouseGenerator.GenerateWarehouse();
        yield return roomFiller.GenerateRooms();

        // Reset exit triggers for the new floor.
        EscapeTrigger[] escapeTriggers =
            FindObjectsOfType<EscapeTrigger>();

        foreach (EscapeTrigger trigger in escapeTriggers)
        {
            trigger.ResetTrigger();
        }

        Debug.Log("All escape triggers reset for new floor!");

        SpawnGojoOrb();

        yield return navMeshBuilder.BuildNavMesh();
        yield return keySpawner.SpawnKeys();

        // Move player to the new spawn point
        GameObject spawnPoint = GameObject.Find("PlayerSpawnPoint");

        if (spawnPoint != null)
        {
            CharacterController controller =
                player.GetComponent<CharacterController>();

            if (controller != null)
                controller.enabled = false;

            player.transform.position = spawnPoint.transform.position;
            player.transform.rotation = spawnPoint.transform.rotation;

            if (controller != null)
                controller.enabled = true;
        }

        Debug.Log("FLOOR " + CurrentFloor + " READY!");

        yield return new WaitForSecondsRealtime(generationWait);

        elevatorMusic.Stop();

        // Fade back into the new warehouse
        yield return FadeCanvas(0f);

        transitionCanvas.blocksRaycasts = false;
        transitionCanvas.gameObject.SetActive(false);

        // Open the upgrade shop starting on Floor 2.
        if (CurrentFloor >= 2 && upgradeShopManager != null)
        {
            if (menuManager != null)
            {
                if (menuManager.playerController != null)
                    menuManager.playerController.enabled = false;

                if (menuManager.playerInteraction != null)
                    menuManager.playerInteraction.enabled = false;

                if (menuManager.crosshair != null)
                    menuManager.crosshair.gameObject.SetActive(false);
            }

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            upgradeShopManager.gameObject.SetActive(true);
            upgradeShopManager.UpdateShopUI();

            // Wait until the player closes the shop.
            while (upgradeShopManager.gameObject.activeSelf)
            {
                yield return null;
            }

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        // Restore player controls
        if (menuManager != null)
        {
            if (menuManager.playerController != null)
                menuManager.playerController.enabled = true;

            if (menuManager.playerInteraction != null)
                menuManager.playerInteraction.enabled = true;

            if (menuManager.crosshair != null)
                menuManager.crosshair.gameObject.SetActive(true);
        }

        // Start the new floor's NextBot countdown and spawning.
        if (playerSpawner != null)
        {
            yield return playerSpawner.SpawnNextBotsForCurrentFloor();
        }

        generatingFloor = false;
    }

    private IEnumerator FadeCanvas(float targetAlpha)
    {
        float startingAlpha = transitionCanvas.alpha;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            transitionCanvas.alpha = Mathf.Lerp(
                startingAlpha,
                targetAlpha,
                elapsed / fadeDuration
            );

            yield return null;
        }

        transitionCanvas.alpha = targetAlpha;
    }

    private void SpawnGojoOrb()
    {
        float roll = Random.Range(0f, 100f);

        if (roll >= gojoOrbSpawnChance)
        {
            Debug.Log("No Gojo Orb spawned on Floor " + CurrentFloor);
            return;
        }

        GameObject[] spawnPoints = GameObject.FindGameObjectsWithTag("OrbSpawn");

        if (spawnPoints.Length == 0)
        {
            Debug.LogWarning("No OrbSpawn points found!");
            return;
        }

        if (gojoOrbPrefab == null)
        {
            Debug.LogError("Gojo Orb Prefab is missing!");
            return;
        }

        int randomIndex = Random.Range(0, spawnPoints.Length);

        Transform spawnPoint = spawnPoints[randomIndex].transform;

        GameObject orb = Instantiate(
            gojoOrbPrefab,
            spawnPoint.position,
            spawnPoint.rotation,
            warehouseGenerator.currentWarehouse.transform
        );

        GojoOrbSpawner orbSpawner = orb.GetComponent<GojoOrbSpawner>();

        OrbRoomTrigger roomTrigger =
            spawnPoints[randomIndex].GetComponent<OrbRoomTrigger>();

        if (orbSpawner != null && roomTrigger != null)
        {
            roomTrigger.orb = orbSpawner;
        }

        if (orbWarningUI != null)
        {
            orbWarningUI.ShowWarning();
        }

        Debug.Log("Gojo Orb spawned in: " + spawnPoints[randomIndex].name);
    }
}
