
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Unity.Cinemachine;
using TMPro;
using System.Collections;

public class PlayerInteraction : MonoBehaviour
{
    public Camera playerCamera;
    private bool screenFlipped = false;
    public Image crosshair;
    public CameraToggle cameraToggle;

    public AudioClip keyPickupSound;

    [Header("Interaction Settings")]
    public float firstPersonDistance = 3f;
    public float thirdPersonDistance = 10f;
    public float gojoTargetDistance = 40f;
    public GameObject gojoForcefield;
    public GojoCinematicManager gojoCinematicManager;

    public MoneyManager moneyManager;

    [Header("Cursed Key Notification")]
    public TMP_Text cursedKeyNotification;

    private Coroutine notificationCoroutine;

    [Header("Gojo Targeting")]
    public float heartbeatSpeed = 5f;
    public float heartbeatScale = 1.6f;

    private Vector3 originalCrosshairScale;

    // These references store the objects currently being targeted by the player's camera.
    private KeyPickup currentKey;
    private DoorLock currentLock;
    private NormalDoor currentDoor;
    private TreasureChest currentChest;
    private GojoOrbSpawner currentOrb;
    private NextBot currentNextBot;

    private Collider[] playerColliders;

    // Tracks whether the player is carrying a key and how many keys have been collected.
    private bool hasKey = false;
    private int keysCollected = 0;
    private const int requiredKeys = 5;
    private bool allKeysCollected = false;

    void Start()
    {
        // Store the player's colliders so they can temporarily be disabled during interaction raycasts.
        playerColliders = GetComponentsInChildren<Collider>();

        // Save the original crosshair size so its scale can be restored after the Gojo targeting effect.
        originalCrosshairScale = crosshair.transform.localScale;
    }

    void Update()
    {
        // Clear the previous interaction targets before checking what the player is looking at.
        currentKey = null;
        currentLock = null;
        currentDoor = null;
        currentChest = null;
        currentOrb = null;
        currentNextBot = null;

        // Interaction distance depends on whether the player is in first-person or third-person mode.
        float currentDistance = cameraToggle.thirdPerson
            ? thirdPersonDistance
            : firstPersonDistance;

        // The Gojo forcefield increases the interaction distance so the player can target NextBots from farther away.
        if (gojoForcefield.activeSelf)
        {
            currentDistance = gojoTargetDistance;
        }

        // Temporarily disable the player's colliders so the interaction raycast does not hit the player.
        foreach (Collider col in playerColliders)
        {
            col.enabled = false;
        }

        // Cast a ray from the center of the camera to detect objects the player is looking at.
        Ray ray = playerCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        int interactableLayer = LayerMask.GetMask("Interactable");

        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            currentDistance,
            Physics.DefaultRaycastLayers & ~LayerMask.GetMask("Ignore Raycast"),
            QueryTriggerInteraction.Collide))
        {
            // Objects on the Interactable layer are checked for Gojo Orb and NextBot components.
            if (hit.collider.gameObject.layer == LayerMask.NameToLayer("Interactable"))
            {
                currentOrb = hit.collider.GetComponentInParent<GojoOrbSpawner>();
                currentNextBot = hit.collider.GetComponentInParent<NextBot>();
            }
            else
            {
                // Check whether the object being targeted is a door, key, lock, or treasure chest.
                currentDoor = hit.collider.GetComponentInParent<NormalDoor>();
                currentKey = hit.collider.GetComponentInParent<KeyPickup>();
                currentLock = hit.collider.GetComponentInParent<DoorLock>();
                currentChest = hit.collider.GetComponentInParent<TreasureChest>();
            }
        }

        // Re-enable the player's colliders after the raycast is finished.
        foreach (Collider col in playerColliders)
        {
            col.enabled = true;
        }

        // Update the crosshair depending on what the player is targeting.
        if (gojoForcefield.activeSelf && currentNextBot != null)
        {
            // Turn the crosshair red and make it pulse when aiming at a NextBot with the Gojo forcefield active.
            crosshair.color = Color.red;

            float pulse = 1f + Mathf.Abs(Mathf.Sin(Time.time * heartbeatSpeed)) * (heartbeatScale - 1f);

            crosshair.transform.localScale = originalCrosshairScale * pulse;
        }
        else
        {
            // Restore the crosshair to its original size when not targeting a NextBot.
            crosshair.transform.localScale = originalCrosshairScale;

            // Green indicates that the player is looking at something they can interact with.
            if ((!hasKey && currentKey != null) ||
                (hasKey && currentLock != null) ||
                currentDoor != null ||
                currentChest != null ||
                currentOrb != null)
            {
                crosshair.color = Color.green;
            }
            else
            {
                crosshair.color = Color.white;
            }
        }

        // Press E to interact with the object currently being targeted.
        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            // Collect the Gojo Orb and activate the forcefield ability.
            if (currentOrb != null)
            {
                currentOrb.CollectOrb();

                gojoForcefield.SetActive(true);
            }

            // Open a normal door.
            if (currentDoor != null)
            {
                currentDoor.Open(transform.position);
            }

            // Pick up a key if the player is not already carrying one and has not collected all required keys.
            else if (!hasKey && !allKeysCollected && currentKey != null)
            {
                hasKey = true;
                keysCollected++;

                // Cursed keys randomly activate one of six possible effects.
                if (currentKey.isCursed)
                {
                    int effect = Random.Range(0, 6);
                    string notificationMessage = "";

                    switch (effect)
                    {
                        case 0:
                            // Double the movement speed of all NextBots.
                            DoubleAllNextBotSpeeds();
                            notificationMessage = "Cursed key: All NextBot speeds doubled!";
                            break;

                        case 1:
                            // Queue the removal of a random NextBot.
                            RemoveRandomNextBot();
                            notificationMessage = "Cursed key: A NextBot disappeared!";
                            break;

                        case 2:
                            // Give the player a random amount of bonus money.
                            GiveRandomMoney();
                            notificationMessage = "Cursed key: You received money!";
                            break;

                        case 3:
                            // Take a random amount of money away from the player.
                            TakeRandomMoney();
                            notificationMessage = "Cursed key: You lost money!";
                            break;

                        case 4:
                            // Queue the addition of another NextBot.
                            AddRandomNextBot();
                            notificationMessage = "Cursed key: Another NextBot has joined!";
                            break;

                        case 5:
                            // Flip the camera upside down.
                            FlipScreenUpsideDown();
                            notificationMessage = "Cursed key: Your screen has been flipped!";
                            break;
                    }

                    // Display a temporary notification explaining which cursed key effect occurred.
                    ShowCursedKeyNotification(notificationMessage);
                }

                // Play the key pickup sound if one has been assigned.
                if (keyPickupSound != null)
                {
                    AudioSource.PlayClipAtPoint(
                        keyPickupSound,
                        transform.position
                    );
                }

                // Remove the collected key from the warehouse.
                Destroy(currentKey.gameObject);

                // Award money for collecting a key in Chaos Mode.
                if (moneyManager != null)
                {
                    ChaosFloorManager floorManager =
                        FindObjectOfType<ChaosFloorManager>();

                    if (floorManager != null)
                    {
                        moneyManager.CollectKey(floorManager.CurrentFloor);
                    }
                }

                Debug.Log("Picked up key " + keysCollected + " of " + requiredKeys);

                // Once all five keys have been collected, prevent further pickups and remove any remaining keys.
                if (keysCollected >= requiredKeys)
                {
                    allKeysCollected = true;

                    RemoveRemainingKeys();

                    Debug.Log("ALL FIVE KEYS COLLECTED! Remaining keys removed.");
                }
            }

            // Use the carried key to unlock a door lock.
            else if (hasKey && currentLock != null)
            {
                hasKey = false;
                currentLock.Unlock();

                Debug.Log("Unlocked a lock!");
            }

            // Open a treasure chest.
            else if (currentChest != null)
            {
                currentChest.Open();
            }
        }

        // Press Q to activate the Gojo ability while aiming at a NextBot with the forcefield active.
        if (Keyboard.current != null &&
            Keyboard.current.qKey.wasPressedThisFrame)
        {
            if (gojoForcefield.activeSelf && currentNextBot != null)
            {
                gojoCinematicManager.PlayCinematic();
            }
        }
    }

    // Removes all remaining keys from the scene after the required keys have been collected.
    private void RemoveRemainingKeys()
    {
        KeyPickup[] remainingKeys = FindObjectsOfType<KeyPickup>();

        foreach (KeyPickup key in remainingKeys)
        {
            Destroy(key.gameObject);
        }

        Debug.Log("All remaining keys have been removed!");
    }

    // Queues a speed increase for all NextBots through the PlayerSpawner.
    private void DoubleAllNextBotSpeeds()
    {
        PlayerSpawner playerSpawner =
            FindObjectOfType<PlayerSpawner>();

        if (playerSpawner != null)
        {
            playerSpawner.QueueSpeedDouble();
        }
        else
        {
            Debug.LogError("PlayerSpawner not found!");
        }
    }

    // Queues the removal of a random NextBot.
    private void RemoveRandomNextBot()
    {
        PlayerSpawner playerSpawner =
            FindObjectOfType<PlayerSpawner>();

        if (playerSpawner != null)
        {
            playerSpawner.QueueBotRemoval();
        }
        else
        {
            Debug.LogError("PlayerSpawner not found!");
        }
    }

    // Adds a random amount of money to the player's balance.
    private void GiveRandomMoney()
    {
        int amount = Random.Range(50, 201);

        moneyManager.AddMoney(
            amount,
            "Cursed key reward"
        );

        Debug.Log("Cursed key gave you $" + amount + "!");
    }

    // Subtracts a random amount of money from the player's balance.
    private void TakeRandomMoney()
    {
        int amount = Random.Range(25, 101);

        moneyManager.AddMoney(
            -amount,
            "Cursed key penalty"
        );

        Debug.Log("Cursed key stole $" + amount + "!");
    }

    // Queues the addition of another NextBot through the PlayerSpawner.
    private void AddRandomNextBot()
    {
        PlayerSpawner playerSpawner =
            FindObjectOfType<PlayerSpawner>();

        if (playerSpawner != null)
        {
            playerSpawner.QueueBotAddition();
        }
        else
        {
            Debug.LogError("PlayerSpawner not found!");
        }
    }

    // Toggles the camera's Dutch angle between normal and upside down.
    private void FlipScreenUpsideDown()
    {
        screenFlipped = !screenFlipped;

        CinemachineCamera cinemachineCamera =
            FindObjectOfType<CinemachineCamera>();

        if (cinemachineCamera != null)
        {
            cinemachineCamera.Lens.Dutch =
                screenFlipped ? 180f : 0f;
        }

        Debug.Log(
            screenFlipped
            ? "YOUR SCREEN HAS BEEN FLIPPED UPSIDE DOWN!"
            : "Screen returned to normal."
        );
    }

    // Resets key collection when a new Chaos Mode floor begins.
    public void ResetKeysForNewFloor()
    {
        keysCollected = 0;
        hasKey = false;
        allKeysCollected = false;

        Debug.Log("Key collection reset for new floor!");
    }

    // Permanently increases the player's interaction distance when a reach upgrade is purchased.
    public void ApplyPermanentReachUpgrade(float amount)
    {
        firstPersonDistance += amount;
        thirdPersonDistance += amount;

        Debug.Log("Permanent interaction reach upgrade purchased!");
    }

    // Displays a notification when the player picks up a cursed key.
    private void ShowCursedKeyNotification(string message)
    {
        cursedKeyNotification.text = message;
        cursedKeyNotification.gameObject.SetActive(true);

        // Restart the notification timer if another cursed key notification appears.
        if (notificationCoroutine != null)
        {
            StopCoroutine(notificationCoroutine);
        }

        notificationCoroutine = StartCoroutine(HideCursedKeyNotification());
    }

    // Hides the cursed key notification after three seconds.
    private IEnumerator HideCursedKeyNotification()
    {
        yield return new WaitForSeconds(3f);

        cursedKeyNotification.gameObject.SetActive(false);
        notificationCoroutine = null;
    }
}