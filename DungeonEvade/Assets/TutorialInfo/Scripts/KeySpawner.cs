
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeySpawner : MonoBehaviour
{
    [Header("Key Settings")]
    public GameObject keyPrefab;
    public int normalKeysToSpawn = 5;

    private IEnumerator Start()
    {
        yield return SpawnKeys();
    }

    public IEnumerator SpawnKeys()
    {
        TemplateRoomFiller roomFiller =
            FindObjectOfType<TemplateRoomFiller>();

        if (roomFiller == null)
        {
            Debug.LogError("TemplateRoomFiller not found!");
            yield break;
        }

        while (!roomFiller.GenerationComplete)
        {
            yield return null;
        }

        // Wait one extra frame for generated rooms.
        yield return null;

        // Determine the current game mode.
        MainMenuManager menuManager =
            FindObjectOfType<MainMenuManager>();

        bool isChaosMode =
            menuManager != null &&
            menuManager.SelectedMode == GameMode.Chaos;

        // Determine the number of cursed keys.
        ChaosFloorManager floorManager =
            FindObjectOfType<ChaosFloorManager>();

        int cursedKeysToSpawn = 0;

        if (isChaosMode && floorManager != null)
        {
            cursedKeysToSpawn =
                Mathf.Max(0, floorManager.CurrentFloor - 1);
        }

        int totalKeysToSpawn =
            normalKeysToSpawn + cursedKeysToSpawn;

        // Find all eligible room spawn folders.
        Transform[] allObjects =
            FindObjectsOfType<Transform>();

        List<Transform> rooms = new List<Transform>();

        foreach (Transform obj in allObjects)
        {
            if (obj.name == "Spawns")
            {
                string roomName = obj.parent.name;

                if (roomName.StartsWith("SpecialTemplate") ||
                    roomName.StartsWith("RoomTemplate"))
                {
                    continue;
                }

                if (obj.childCount > 0)
                {
                    rooms.Add(obj);
                }
            }
        }

        if (rooms.Count < totalKeysToSpawn)
        {
            Debug.LogError(
                "Not enough rooms with key spawn points! Found: "
                + rooms.Count + ", needed: " + totalKeysToSpawn
            );

            yield break;
        }

        // Shuffle rooms randomly.
        for (int i = 0; i < rooms.Count; i++)
        {
            int randomIndex = Random.Range(i, rooms.Count);

            Transform temp = rooms[i];
            rooms[i] = rooms[randomIndex];
            rooms[randomIndex] = temp;
        }

        WarehouseGenerator generator =
            FindObjectOfType<WarehouseGenerator>();

        if (generator == null || generator.currentWarehouse == null)
        {
            Debug.LogError("WarehouseGenerator or current warehouse missing!");
            yield break;
        }

        // Spawn normal keys first.
        for (int i = 0; i < totalKeysToSpawn; i++)
        {
            Transform spawnFolder = rooms[i];

            List<Transform> spawnPoints =
                new List<Transform>();

            foreach (Transform point in spawnFolder)
            {
                spawnPoints.Add(point);
            }

            if (spawnPoints.Count == 0)
                continue;

            Transform chosenSpawn =
                spawnPoints[Random.Range(0, spawnPoints.Count)];

            GameObject spawnedKey = Instantiate(
                keyPrefab,
                chosenSpawn.position,
                chosenSpawn.rotation,
                generator.currentWarehouse.transform
            );

            KeyPickup keyPickup =
                spawnedKey.GetComponent<KeyPickup>();

            if (keyPickup != null)
            {
                keyPickup.isCursed =
                    i >= normalKeysToSpawn;
            }

            Debug.Log(
                (i >= normalKeysToSpawn ? "CURSED" : "NORMAL")
                + " KEY spawned in: " + spawnFolder.parent.name
            );
        }

        Debug.Log(
            "Spawned " + normalKeysToSpawn + " normal keys and "
            + cursedKeysToSpawn + " cursed keys."
        );






        // Find the fixed test spawn points.
        /*GameObject testSpawnObject = GameObject.Find("TestSpawns");

        if (testSpawnObject == null)
        {
            Debug.LogError("TestSpawns object not found!");
            yield break;
        }

        Transform testSpawns = testSpawnObject.transform;

        if (testSpawns.childCount < normalKeysToSpawn)
        {
            Debug.LogError("Not enough TestSpawns points for normal keys!");
            yield break;
        }

        // Spawn all normal keys in the Exit Room.
        for (int i = 0; i < normalKeysToSpawn; i++)
        {
            Transform chosenSpawn = testSpawns.GetChild(i);

            GameObject spawnedKey = Instantiate(
                keyPrefab,
                chosenSpawn.position,
                chosenSpawn.rotation,
                generator.currentWarehouse.transform
            );

            KeyPickup keyPickup = spawnedKey.GetComponent<KeyPickup>();

            if (keyPickup != null)
                keyPickup.isCursed = false;

            Debug.Log("NORMAL KEY spawned at TestSpawns: " + chosenSpawn.name);
        }

        // Spawn cursed keys randomly throughout the warehouse.
        for (int i = 0; i < cursedKeysToSpawn; i++)
        {
            Transform spawnFolder = rooms[i];

            List<Transform> spawnPoints = new List<Transform>();

            foreach (Transform point in spawnFolder)
                spawnPoints.Add(point);

            if (spawnPoints.Count == 0)
                continue;

            Transform chosenSpawn =
                spawnPoints[Random.Range(0, spawnPoints.Count)];

            GameObject spawnedKey = Instantiate(
                keyPrefab,
                chosenSpawn.position,
                chosenSpawn.rotation,
                generator.currentWarehouse.transform
            );

            KeyPickup keyPickup = spawnedKey.GetComponent<KeyPickup>();

            if (keyPickup != null)
                keyPickup.isCursed = true;

            Debug.Log("CURSED KEY spawned in: " + spawnFolder.parent.name);
        }

        Debug.Log(
            "Spawned " + normalKeysToSpawn + " normal keys and "
            + cursedKeysToSpawn + " cursed keys."
        );*/
    }
}
