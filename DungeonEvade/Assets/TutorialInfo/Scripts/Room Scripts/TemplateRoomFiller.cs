using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Handles filling the generated warehouse with randomly selected rooms,
// bathrooms, special rooms, and treasure chests.
public class TemplateRoomFiller : MonoBehaviour
{
    [Header("1x1 Room Prefabs")]
    // Prefabs used to fill regular 1x1 room placeholders.
    public GameObject secondFloorIllusionRoom;
    public GameObject ceoOffice;
    public GameObject logoARoom;
    public GameObject logoBRoom;
    public GameObject breakRoom;

    public GameObject storageRoom;
    public GameObject forkLiftRoom;
    public GameObject meetingRoom;
    public GameObject normalOffice;

    [Header("2x1 Room Prefabs")]
    // Larger room prefabs that occupy special 2x1 placeholders.
    public GameObject mailRoom;
    public GameObject conveyorRoom;
    public GameObject bathroom;

    [Header("Treasure")]
    // Treasure chest prefab and the probability of spawning one in a regular room.
    public GameObject treasureChest;

    [Range(0f, 1f)]
    public float chestSpawnChance = 0.6f;

    // Other scripts can check this property to know when room generation is finished.
    public bool GenerationComplete { get; private set; }

    // Stores additional room locations created from unused bathroom placeholders.
    private List<Transform> extraRoomSpots =
        new List<Transform>();

    // Automatically begins filling the warehouse when this component starts.
    private IEnumerator Start()
    {
        yield return GenerateRooms();
    }

    // Coordinates the different stages of warehouse room generation.
    public IEnumerator GenerateRooms()
    {
        // Mark generation as incomplete while rooms are being placed.
        GenerationComplete = false;

        // Clear any leftover room locations from a previous generation.
        extraRoomSpots.Clear();

        // Wait one frame to allow the warehouse to finish initializing.
        yield return null;

        // Place bathrooms first, then fill regular and special room placeholders.
        PlaceBathrooms();
        FillRegularRooms();
        FillSpecialRooms();

        // Let other systems know that room generation has finished.
        GenerationComplete = true;

        Debug.Log("Warehouse room generation complete!");
    }

    // Finds the currently generated warehouse so new rooms become its children.
    Transform GetWarehouseParent()
    {
        WarehouseGenerator generator =
            GetComponent<WarehouseGenerator>();

        return generator.currentWarehouse.transform;
    }

    // Replaces regular room placeholders with randomly selected room prefabs.
    void FillRegularRooms()
    {
        // Create a pool of possible rooms.
        // Repeating prefabs gives certain rooms a higher chance of appearing.
        List<GameObject> roomPool =
            new List<GameObject>()
            {
                secondFloorIllusionRoom,

                ceoOffice,

                logoARoom,
                logoBRoom,

                breakRoom,

                storageRoom,
                storageRoom,

                forkLiftRoom,
                forkLiftRoom,

                meetingRoom,
                meetingRoom,

                normalOffice,
                normalOffice
            };

        // Randomize the order of the available room prefabs.
        Shuffle(roomPool);

        // Find all room placeholder objects in the generated warehouse.
        RoomData[] placeholders =
            FindObjectsOfType<RoomData>();

        Debug.Log(
            $"Found {placeholders.Length} total RoomData objects"
        );

        List<Transform> regularTemplates =
            new List<Transform>();

        // Separate regular room placeholders from other placeholder types.
        foreach (RoomData room in placeholders)
        {
            if (room.gameObject.name.StartsWith("BathroomSpot"))
            {
                Debug.Log(
                    "FOUND BATHROOM SPOT: " +
                    room.gameObject.name
                );
            }

            // Only collect placeholders designated for regular rooms.
            if (
                room.gameObject.name.StartsWith(
                    "RoomTemplate("
                )
            )
            {
                regularTemplates.Add(
                    room.transform
                );
            }
        }

        Debug.Log(
            $"Found {regularTemplates.Count} regular templates"
        );

        // Add the extra room locations created when placing bathrooms.
        foreach (Transform extraSpot in extraRoomSpots)
        {
            regularTemplates.Add(
                extraSpot
            );
        }

        // Randomize the order of the available room locations.
        Shuffle(regularTemplates);

        // Only place as many rooms as there are available prefabs and locations.
        for (
            int i = 0;
            i < Mathf.Min(
                roomPool.Count,
                regularTemplates.Count
            );
            i++
        )
        {
            Transform t =
                regularTemplates[i];

            /* Original room placement code kept for reference.
            Instantiate(
                roomPool[i],
                t.position,
                t.rotation
            );*/

            // Choose a random rotation so rooms can face different directions.
            int[] rotations = { 0, 90, 180, 270 };

            int randomRotation =
                rotations[Random.Range(0, rotations.Length)];

            // Combine the placeholder's rotation with the randomly selected rotation.
            Quaternion roomRotation =
                t.rotation * Quaternion.Euler(0, randomRotation, 0);

            // Spawn the selected room at the placeholder's position and rotation.
            // Make it a child of the currently generated warehouse.
            GameObject spawnedRoom = Instantiate(
                roomPool[i],
                t.position,
                roomRotation,
                GetWarehouseParent()
            );

            // Randomly determine whether this room receives a treasure chest.
            if (Random.value <= chestSpawnChance)
            {
                // Look for the designated treasure spawn point inside the room.
                Transform treasureSpawn =
                    spawnedRoom.transform.Find("TreasureSpawn");

                if (treasureSpawn != null)
                {
                    // Spawn the treasure chest at the room's designated location.
                    Instantiate(
                        treasureChest,
                        treasureSpawn.position,
                        treasureSpawn.rotation,
                        spawnedRoom.transform
                    );
                }
                else
                {
                    // Warn if the room does not contain a treasure spawn point.
                    Debug.LogWarning(
                        spawnedRoom.name + " has no TreasureSpawn!"
                    );
                }
            }

            Debug.Log(
                $"Replacing {t.name} with {roomPool[i].name}"
            );

            // Remove the original placeholder after the replacement room is spawned.
            Destroy(t.gameObject);
        }
    }

    // Places the larger special rooms into their designated placeholders.
    void FillSpecialRooms()
    {
        // Find all room placeholders in the warehouse.
        RoomData[] placeholders =
            FindObjectsOfType<RoomData>();

        List<RoomData> specialTemplates =
            new List<RoomData>();

        // Collect only placeholders reserved for special rooms.
        foreach (RoomData room in placeholders)
        {
            if (room.gameObject.name.StartsWith("SpecialTemplate"))
            {
                specialTemplates.Add(room);
            }
        }

        Debug.Log(
            $"Found {specialTemplates.Count} special room templates"
        );

        // The warehouse is expected to have exactly two special room placeholders.
        if (specialTemplates.Count != 2)
        {
            Debug.LogWarning("Expected 2 special room templates.");
            return;
        }

        // Randomly decide which placeholder receives each special room.
        Shuffle(specialTemplates);

        // Place the Mail Room in the first randomized placeholder.
        Instantiate(
            mailRoom,
            specialTemplates[0].transform.position,
            specialTemplates[0].transform.rotation,
            GetWarehouseParent()
        );

        // Place the Conveyor Room in the second randomized placeholder.
        Instantiate(
            conveyorRoom,
            specialTemplates[1].transform.position,
            specialTemplates[1].transform.rotation,
            GetWarehouseParent()
        );

        // Remove the original special room placeholders.
        foreach (RoomData room in specialTemplates)
        {
            Destroy(room.gameObject);
        }
    }

    // Determines the correct rotation for a bathroom based on its placeholder name.
    float GetBathroomRotation(string spotName)
    {
        switch (spotName)
        {
            // These top hallway locations require a 270-degree rotation.
            case "BathroomSpotTop1":
            case "BathroomSpotTop3":
                return 270f;

            // These top hallway locations require a 90-degree rotation.
            case "BathroomSpotTop2":
            case "BathroomSpotTop4":
                return 90f;

            // These side hallway locations use their default rotation.
            case "BathroomSpotSide1":
            case "BathroomSpotSide3":
                return 0f;

            // These side hallway locations require a 180-degree rotation.
            case "BathroomSpotSide2":
            case "BathroomSpotSide4":
                return 180f;
        }

        // Use the default rotation if the placeholder name does not match.
        return 0f;
    }

    // Randomly chooses a hallway group for bathroom placement and
    // saves the remaining placeholders as additional regular room locations.
    void PlaceBathrooms()
    {
        // Find all room placeholders in the generated warehouse.
        RoomData[] placeholders =
            FindObjectsOfType<RoomData>();

        // Store bathroom locations along the top and side hallways separately.
        List<RoomData> topSpots =
            new List<RoomData>();

        List<RoomData> sideSpots =
            new List<RoomData>();

        // Sort bathroom placeholders into their corresponding hallway groups.
        foreach (RoomData room in placeholders)
        {
            if (
                room.gameObject.name.StartsWith(
                    "BathroomSpotTop"
                )
            )
            {
                topSpots.Add(room);
            }

            if (
                room.gameObject.name.StartsWith(
                    "BathroomSpotSide"
                )
            )
            {
                sideSpots.Add(room);
            }
        }

        // Randomly choose whether bathrooms will appear along the top or side hallway.
        bool useTop =
            Random.value > 0.5f;

        // Select the chosen hallway group and randomize its order.
        List<RoomData> chosenGroup =
            useTop ? topSpots : sideSpots;

        Shuffle(chosenGroup);

        // Place bathrooms in the first two locations of the selected group.
        for (int i = 0; i < 2; i++)
        {
            // Get the rotation required for the current bathroom location.
            float rotationY =
                GetBathroomRotation(
                    chosenGroup[i].gameObject.name
                );

            // Spawn the bathroom at the selected placeholder's position and rotation.
            Instantiate(
                bathroom,
                chosenGroup[i].transform.position,
                Quaternion.Euler(
                    0,
                    rotationY,
                    0
                ),
                GetWarehouseParent()
            );

            Debug.Log(
                "Placed bathroom at " +
                chosenGroup[i].gameObject.name
            );

            // Remove the placeholder after the bathroom has been placed.
            Destroy(
                chosenGroup[i].gameObject
            );
        }

        // Any remaining locations in the chosen group become regular room locations.
        for (int i = 2; i < chosenGroup.Count; i++)
        {
            extraRoomSpots.Add(
                chosenGroup[i].transform
            );
        }

        // The hallway group that was not selected also becomes regular room locations.
        List<RoomData> unusedGroup =
            useTop ? sideSpots : topSpots;

        foreach (RoomData spot in unusedGroup)
        {
            extraRoomSpots.Add(
                spot.transform
            );
        }

        Debug.Log(
            "Bathrooms placed on " +
            (useTop ? "Top" : "Side")
        );
    }

    // Randomizes the order of items in a list using the Fisher-Yates shuffle algorithm.
    void Shuffle<T>(List<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            // Select a random index from the current position to the end of the list.
            int randomIndex =
                Random.Range(
                    i,
                    list.Count
                );

            // Swap the current item with the randomly selected item.
            T temp = list[i];

            list[i] =
                list[randomIndex];

            list[randomIndex] =
                temp;
        }
    }
}