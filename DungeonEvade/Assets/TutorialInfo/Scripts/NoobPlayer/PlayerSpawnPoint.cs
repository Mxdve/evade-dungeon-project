using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PlayerSpawner : MonoBehaviour
{
    [Header("Player")]
    public GameObject player;

    [Header("Warehouse")]
    public TemplateRoomFiller templateRoomFiller;

    [Header("NavMesh")]
    public RuntimeNavMeshBuilder navMeshBuilder;

    [Header("Game Mode")]
    public MainMenuManager mainMenuManager;

    [Header("NextBots")]
    public GameObject Nextbot1;
    public GameObject Nextbot2;
    public GameObject Nextbot3;
    public GameObject Nextbot4;
    public GameObject Nextbot5;
    public GameObject Nextbot6;
    public GameObject Nextbot7;
    public GameObject Nextbot8;
    public GameObject Nextbot9;
    public GameObject Nextbot10;
    public GameObject Nextbot11;
    public GameObject Nextbot12;
    public GameObject Nextbot13;
    public GameObject Nextbot14;
    public GameObject Nextbot15;

    private List<GameObject> chaosNextBotRoster = new List<GameObject>();
    private List<GameObject> startingChaosNextBotRoster =
    new List<GameObject>();

    private float currentFloorSpeedMultiplier = 1f;
    private bool nextBotsSpawnedForCurrentFloor = false;

    private int queuedSpeedDoubles = 0;
    private int queuedBotRemovals = 0;
    private int queuedBotAdditions = 0;

    private List<Transform> usedChaosSpawnPoints =
        new List<Transform>();

    private List<GameObject> temporaryCursedNextBotPrefabs =
    new List<GameObject>();

    [Header("Countdown")]
    public TMP_Text countdownText;
    public int countdownTime = 10;

    [Header("Death System")]
    public PlayerDeathManager deathManager;

    IEnumerator Start()
    {
        Debug.Log("PlayerSpawner started!");

        // Wait for warehouse generation.
        while (!templateRoomFiller.GenerationComplete)
        {
            yield return null;
        }

        while (!navMeshBuilder.NavMeshReady)
        {
            yield return null;
        }

        Debug.Log("Warehouse generation detected!");

        // Find the player's spawn point.
        GameObject playerSpawnPoint =
            GameObject.Find("PlayerSpawnPoint");

        if (playerSpawnPoint == null)
        {
            Debug.LogError("No PlayerSpawnPoint found!");
            yield break;
        }

        // Move player into the starting room.
        player.transform.position =
            playerSpawnPoint.transform.position;

        player.transform.rotation =
            playerSpawnPoint.transform.rotation;

        Debug.Log("Player moved to starting room!");

        // Enable cafeteria portal triggers after player positioning.
        CafeteriaPortalEvent[] portalEvents =
            FindObjectsOfType<CafeteriaPortalEvent>();

        foreach (CafeteriaPortalEvent portalEvent in portalEvents)
        {
            BoxCollider trigger =
                portalEvent.GetComponent<BoxCollider>();

            if (trigger != null)
            {
                trigger.enabled = true;
            }
        }

        // HORROR MODE: Set up the death and respawn system.
        if (mainMenuManager.SelectedMode == GameMode.Horror)
        {
            deathManager.SetupPlayer(player, playerSpawnPoint.transform);
        }
        else
        {
            Debug.Log("CHAOS MODE STARTED!");
        }

        // HORROR MODE: Set up the death and respawn system.
        deathManager.SetupPlayer(player, playerSpawnPoint.transform);

        yield return SpawnNextBotsForCurrentFloor();
    }

    public IEnumerator SpawnNextBotsForCurrentFloor()
    {
        // Reset cursed-key queues for the new floor.
        nextBotsSpawnedForCurrentFloor = false;

        queuedSpeedDoubles = 0;
        queuedBotRemovals = 0;
        queuedBotAdditions = 0;

        GameObject botSpawnPoint =
            GameObject.Find("NextbotSpawnPoint");

        GameObject botSpawnPoint2 =
            GameObject.Find("NextbotSpawnPoint2");

        GameObject botSpawnPoint3 =
            GameObject.Find("NextbotSpawnPoint3");

        if (botSpawnPoint == null ||
            botSpawnPoint2 == null ||
            botSpawnPoint3 == null)
        {
            Debug.LogError("One or more NextBot spawn points are missing!");
            yield break;
        }

        Debug.Log("Starting countdown!");

        countdownText.gameObject.SetActive(true);

        for (int i = countdownTime; i > 0; i--)
        {
            countdownText.text = i.ToString();
            yield return new WaitForSeconds(1f);
        }

        countdownText.text = "0";

        yield return new WaitForSeconds(0.5f);

        countdownText.gameObject.SetActive(false);

        if (mainMenuManager.SelectedMode == GameMode.Horror)
        {
            // Keep Horror Mode exactly as it was.
            Debug.Log("Spawning Horror Mode NextBots!");

            SpawnNextBot(Nextbot1, botSpawnPoint);
            SpawnNextBot(Nextbot2, botSpawnPoint2);
            SpawnNextBot(Nextbot3, botSpawnPoint3);
        }
        else
        {
            // Chaos Mode uses the progressive random roster.
            ChaosFloorManager floorManager =
                FindObjectOfType<ChaosFloorManager>();

            if (floorManager == null)
            {
                Debug.LogError("ChaosFloorManager could not be found!");
                yield break;
            }

            Debug.Log("Spawning Chaos Mode NextBots!");

            SpawnChaosNextBots(floorManager.CurrentFloor);
        }

        Debug.Log("NextBot spawning complete!");

        nextBotsSpawnedForCurrentFloor = true;

        ProcessQueuedCursedEffects();
    }

    public void RemoveAllNextBots()
    {
        NextBot[] nextBots = FindObjectsOfType<NextBot>();

        foreach (NextBot bot in nextBots)
        {
            Destroy(bot.gameObject);
        }

        Debug.Log("All previous floor NextBots removed!");
    }

    // Spawns a NextBot and assigns the player as its target.
    private void SpawnNextBot(GameObject prefab, GameObject spawnPoint)
    {
        GameObject spawnedBot = Instantiate(
            prefab,
            spawnPoint.transform.position,
            spawnPoint.transform.rotation
        );

        NextBot bot = spawnedBot.GetComponent<NextBot>();

        if (bot != null)
        {
            bot.player = player.transform;
        }

        PlayerDeathCollision collision =
            player.GetComponent<PlayerDeathCollision>();

        if (collision != null)
        {
            collision.deathManager = FindObjectOfType<PlayerDeathManager>();
        }
    }

    public void SpawnExtraNextBot()
    {
        // Find an available location first.
        Transform spawnPoint = GetRandomUnusedChaosSpawnPoint();

        if (spawnPoint == null)
        {
            Debug.LogWarning(
                "Cursed key could not find an unused spawn location!"
            );
            return;
        }

        // Only select a prefab if we have somewhere to spawn it.
        GameObject selectedPrefab = GetCursedNextBotPrefab();

        if (selectedPrefab == null)
        {
            Debug.LogWarning(
                "Cursed key could not find an unused NextBot type!"
            );
            return;
        }

        SpawnChaosBot(selectedPrefab, spawnPoint);

        Debug.Log(
            "Cursed key spawned an extra NextBot: " +
            selectedPrefab.name
        );
    }

    private GameObject[] GetAllNextBotPrefabs()
    {
        return new GameObject[]
        {
        Nextbot1,
        Nextbot2,
        Nextbot3,
        Nextbot4,
        Nextbot5,
        Nextbot6,
        Nextbot7,
        Nextbot8,
        Nextbot9,
        Nextbot10,
        Nextbot11,
        Nextbot12,
        Nextbot13,
        Nextbot14,
        Nextbot15
        };
    }

    private List<Transform> GetAllNextBotSpawnPoints()
    {
        List<Transform> spawnPoints = new List<Transform>();

        Transform[] allObjects = FindObjectsOfType<Transform>();

        for (int i = 0; i < allObjects.Length; i++)
        {
            string objectName = allObjects[i].name;

            if (objectName == "NextbotSpawnPoint" ||
                objectName == "NextbotSpawnPoint2" ||
                objectName == "NextbotSpawnPoint3" ||
                objectName == "NextbotSpawnPoint4" ||
                objectName == "NextbotSpawnPoint5" ||
                objectName == "NextbotSpawnPoint6" ||
                objectName == "NextbotSpawnPoint7" ||
                objectName == "NextbotSpawnPoint8" ||
                objectName == "NextbotSpawnPoint9" ||
                objectName == "NextbotSpawnPoint10" ||
                objectName == "NextbotSpawnPoint11" ||
                objectName == "NextbotSpawnPoint12" ||
                objectName == "NextbotSpawnPoint13" ||
                objectName == "NextbotSpawnPoint14" ||
                objectName == "NextbotSpawnPoint15")
            {
                spawnPoints.Add(allObjects[i]);
            }
        }

        return spawnPoints;
    }

    private List<Transform> GetStartingRoomSpawnPoints(
    Transform playerSpawnPoint)
    {
        List<Transform> startingPoints = new List<Transform>();

        Transform[] allObjects = FindObjectsOfType<Transform>();

        string[] startingPointNames =
        {
        "NextbotSpawnPoint",
        "NextbotSpawnPoint2",
        "NextbotSpawnPoint3"
    };

        foreach (string pointName in startingPointNames)
        {
            Transform closestPoint = null;
            float closestDistance = float.MaxValue;

            foreach (Transform obj in allObjects)
            {
                if (obj.name == pointName)
                {
                    float distance = Vector3.Distance(
                        playerSpawnPoint.position,
                        obj.position
                    );

                    if (distance < closestDistance)
                    {
                        closestDistance = distance;
                        closestPoint = obj;
                    }
                }
            }

            if (closestPoint != null)
            {
                startingPoints.Add(closestPoint);
            }
            else
            {
                Debug.LogError(
                    "Could not find starting spawn point: " + pointName
                );
            }
        }

        return startingPoints;
    }

    private void UpdateChaosNextBotRoster(int floor)
    {
        GameObject[] allPrefabs = GetAllNextBotPrefabs();

        // Each floor adds one NextBot.
        // Floor 1 = 3, Floor 2 = 4, Floor 13 = 15.
        int targetCount = floor + 2;

        while (chaosNextBotRoster.Count < targetCount)
        {
            List<GameObject> availablePrefabs =
                new List<GameObject>();

            foreach (GameObject prefab in allPrefabs)
            {
                if (prefab != null &&
                    !chaosNextBotRoster.Contains(prefab))
                {
                    availablePrefabs.Add(prefab);
                }
            }

            GameObject selectedPrefab;

            if (availablePrefabs.Count > 0)
            {
                // Choose a NextBot that hasn't appeared before.
                int randomIndex =
                    Random.Range(0, availablePrefabs.Count);

                selectedPrefab = availablePrefabs[randomIndex];
            }
            else
            {
                // All 15 have appeared. Duplicates are now allowed!
                List<GameObject> validPrefabs =
                    new List<GameObject>(allPrefabs);

                validPrefabs.RemoveAll(prefab => prefab == null);

                if (validPrefabs.Count == 0)
                {
                    Debug.LogError("No valid NextBot prefabs assigned!");
                    return;
                }

                int randomIndex =
                    Random.Range(0, validPrefabs.Count);

                selectedPrefab = validPrefabs[randomIndex];
            }

            chaosNextBotRoster.Add(selectedPrefab);

            Debug.Log(
                "Added NextBot to roster: " + selectedPrefab.name
            );
        }
    }

    private List<Transform> GetRandomAdditionalSpawnPoints(
    List<Transform> allSpawnPoints,
    List<Transform> startingSpawnPoints,
    int amount)
    {
        List<Transform> availablePoints =
            new List<Transform>();

        foreach (Transform point in allSpawnPoints)
        {
            if (!startingSpawnPoints.Contains(point))
            {
                availablePoints.Add(point);
            }
        }

        List<Transform> selectedPoints =
            new List<Transform>();

        for (int i = 0; i < amount; i++)
        {
            if (availablePoints.Count == 0)
            {
                Debug.LogError(
                    "Not enough additional NextBot spawn points!"
                );
                break;
            }

            int randomIndex =
                Random.Range(0, availablePoints.Count);

            selectedPoints.Add(availablePoints[randomIndex]);

            // Remove it so another NextBot cannot use the same location.
            availablePoints.RemoveAt(randomIndex);
        }

        return selectedPoints;
    }

    private void SpawnChaosNextBots(int floor)
    {
        // Reset temporary cursed NextBot choices for the new floor.
        temporaryCursedNextBotPrefabs.Clear();

        // Update the roster for this floor.
        UpdateChaosNextBotRoster(floor);

        // Calculate floor speed: +15% per floor.
        currentFloorSpeedMultiplier = 1f + (0.15f * (floor - 1));

        Debug.Log(
            "Floor " + floor +
            " NextBot speed multiplier: " +
            currentFloorSpeedMultiplier
        );

        // Find the three starting-room spawn points.
        Transform playerSpawnPoint =
            GameObject.Find("PlayerSpawnPoint").transform;

        List<Transform> startingPoints =
            GetStartingRoomSpawnPoints(playerSpawnPoint);

        // Reset the occupied locations for this floor.
        usedChaosSpawnPoints.Clear();

        // Reserve the three permanent starting locations.
        usedChaosSpawnPoints.AddRange(startingPoints);

        if (startingPoints.Count != 3)
        {
            Debug.LogError("Could not find all three starting spawn points!");
            return;
        }

        // Remember the original three NextBots permanently.
        if (startingChaosNextBotRoster.Count == 0)
        {
            startingChaosNextBotRoster.AddRange(
                chaosNextBotRoster.GetRange(0, 3)
            );
        }

        // Find all generated spawn points.
        List<Transform> allSpawnPoints =
            GetAllNextBotSpawnPoints();

        // Select separate locations for all additional NextBots.
        int additionalCount = chaosNextBotRoster.Count - 3;

        List<Transform> additionalPoints =
            GetRandomAdditionalSpawnPoints(
                allSpawnPoints,
                startingPoints,
                additionalCount
            );

        // Mark all additional locations as occupied too.
        usedChaosSpawnPoints.AddRange(additionalPoints);

        if (additionalPoints.Count != additionalCount)
        {
            Debug.LogError("Not enough additional spawn points!");
            return;
        }

        // Spawn the permanent starting three.
        for (int i = 0; i < 3; i++)
        {
            SpawnChaosBot(
                startingChaosNextBotRoster[i],
                startingPoints[i]
            );
        }

        // Spawn all additional NextBots.
        for (int i = 0; i < additionalCount; i++)
        {
            SpawnChaosBot(
                chaosNextBotRoster[i + 3],
                additionalPoints[i]
            );
        }

        Debug.Log(
            "Spawned " + chaosNextBotRoster.Count +
            " Chaos Mode NextBots!"
        );
    }

    private void SpawnChaosBot(GameObject prefab, Transform spawnPoint)
    {
        GameObject spawnedBot = Instantiate(
            prefab,
            spawnPoint.position,
            spawnPoint.rotation
        );

        NextBot bot = spawnedBot.GetComponent<NextBot>();

        if (bot != null)
        {
            bot.player = player.transform;
            bot.SetFloorSpeedMultiplier(currentFloorSpeedMultiplier);
        }
        else
        {
            Debug.LogError(prefab.name + " is missing its NextBot script!");
        }

        PlayerDeathCollision collision =
            player.GetComponent<PlayerDeathCollision>();

        if (collision != null)
        {
            collision.deathManager =
                FindObjectOfType<PlayerDeathManager>();
        }
    }

    private Transform GetRandomUnusedChaosSpawnPoint()
    {
        List<Transform> allSpawnPoints =
            GetAllNextBotSpawnPoints();

        List<Transform> availablePoints =
            new List<Transform>();

        foreach (Transform point in allSpawnPoints)
        {
            if (!usedChaosSpawnPoints.Contains(point))
            {
                availablePoints.Add(point);
            }
        }

        if (availablePoints.Count == 0)
        {
            Debug.LogWarning(
                "No unused NextBot spawn points remain!"
            );

            return null;
        }

        int randomIndex =
            Random.Range(0, availablePoints.Count);

        Transform selectedPoint = availablePoints[randomIndex];

        // Reserve this location immediately.
        usedChaosSpawnPoints.Add(selectedPoint);

        return selectedPoint;
    }

    private GameObject GetCursedNextBotPrefab()
    {
        GameObject[] allPrefabs = GetAllNextBotPrefabs();

        List<GameObject> availablePrefabs =
            new List<GameObject>();

        foreach (GameObject prefab in allPrefabs)
        {
            if (prefab != null &&
                !chaosNextBotRoster.Contains(prefab) &&
                !temporaryCursedNextBotPrefabs.Contains(prefab))
            {
                availablePrefabs.Add(prefab);
            }
        }

        // Prefer a NextBot type that hasn't appeared yet.
        if (availablePrefabs.Count > 0)
        {
            int randomIndex =
                Random.Range(0, availablePrefabs.Count);

            GameObject selectedPrefab =
                availablePrefabs[randomIndex];

            temporaryCursedNextBotPrefabs.Add(selectedPrefab);

            return selectedPrefab;
        }

        // If all 15 types have not appeared in the permanent
        // roster yet, don't allow temporary duplicates.
        if (chaosNextBotRoster.Count < 15)
        {
            Debug.LogWarning(
                "No unused NextBot types remain for this cursed key!"
            );

            return null;
        }

        // All 15 types have appeared.
        // Duplicates are now allowed.
        List<GameObject> validPrefabs =
            new List<GameObject>(allPrefabs);

        validPrefabs.RemoveAll(prefab => prefab == null);

        if (validPrefabs.Count == 0)
        {
            Debug.LogError("No valid NextBot prefabs assigned!");
            return null;
        }

        return validPrefabs[Random.Range(0, validPrefabs.Count)];
    }

    public void QueueSpeedDouble()
    {
        if (nextBotsSpawnedForCurrentFloor)
        {
            ApplySpeedDouble();
            return;
        }

        queuedSpeedDoubles++;
        Debug.Log("Queued a NextBot speed double!");
    }

    public void QueueBotRemoval()
    {
        if (nextBotsSpawnedForCurrentFloor)
        {
            RemoveQueuedNextBot();
            return;
        }

        queuedBotRemovals++;
        Debug.Log("Queued a NextBot removal!");
    }

    public void QueueBotAddition()
    {
        if (nextBotsSpawnedForCurrentFloor)
        {
            SpawnExtraNextBot();
            return;
        }

        queuedBotAdditions++;
        Debug.Log("Queued an extra NextBot spawn!");
    }

    private void ProcessQueuedCursedEffects()
    {
        Debug.Log("Processing queued cursed-key effects!");

        // Spawn queued extra NextBots first.
        for (int i = 0; i < queuedBotAdditions; i++)
        {
            SpawnExtraNextBot();
        }

        // Apply speed doubles to ALL spawned NextBots,
        // including the newly added ones.
        for (int i = 0; i < queuedSpeedDoubles; i++)
        {
            ApplySpeedDouble();
        }

        // Process queued removals last.
        for (int i = 0; i < queuedBotRemovals; i++)
        {
            RemoveQueuedNextBot();
        }

        // Clear the queues after processing.
        queuedSpeedDoubles = 0;
        queuedBotRemovals = 0;
        queuedBotAdditions = 0;

        Debug.Log("Queued cursed-key effects processed!");
    }

    private void ApplySpeedDouble()
    {
        NextBot[] nextBots = FindObjectsOfType<NextBot>();

        foreach (NextBot bot in nextBots)
        {
            bot.DoubleSpeed();
        }

        Debug.Log("Applied queued NextBot speed double!");
    }

    private void RemoveQueuedNextBot()
    {
        NextBot[] nextBots = FindObjectsOfType<NextBot>();

        if (nextBots.Length <= 1)
        {
            Debug.Log("Cannot remove a NextBot; at least one must remain!");
            return;
        }

        int randomIndex = Random.Range(0, nextBots.Length);

        Destroy(nextBots[randomIndex].gameObject);

        Debug.Log("Removed a queued NextBot!");
    }
}
