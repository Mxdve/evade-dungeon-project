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

    private KeyPickup currentKey;
    private DoorLock currentLock;
    private NormalDoor currentDoor;
    private TreasureChest currentChest;
    private GojoOrbSpawner currentOrb;
    private NextBot currentNextBot;

    private Collider[] playerColliders;

    private bool hasKey = false;
    private int keysCollected = 0;
    private const int requiredKeys = 5;
    private bool allKeysCollected = false;

    void Start()
    {
        playerColliders = GetComponentsInChildren<Collider>();
        originalCrosshairScale = crosshair.transform.localScale;
    }

    void Update()
    {
        currentKey = null;
        currentLock = null;
        currentDoor = null;
        currentChest = null;
        currentOrb = null;
        currentNextBot = null;

        float currentDistance = cameraToggle.thirdPerson
            ? thirdPersonDistance
            : firstPersonDistance;

        if (gojoForcefield.activeSelf)
        {
            currentDistance = gojoTargetDistance;
        }

        // Temporarily disable player's colliders
        foreach (Collider col in playerColliders)
        {
            col.enabled = false;
        }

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
            if (hit.collider.gameObject.layer == LayerMask.NameToLayer("Interactable"))
            {
                currentOrb = hit.collider.GetComponentInParent<GojoOrbSpawner>();
                currentNextBot = hit.collider.GetComponentInParent<NextBot>();
            }
            else
            {
                currentDoor = hit.collider.GetComponentInParent<NormalDoor>();
                currentKey = hit.collider.GetComponentInParent<KeyPickup>();
                currentLock = hit.collider.GetComponentInParent<DoorLock>();
                currentChest = hit.collider.GetComponentInParent<TreasureChest>();
            }
        }

        // Re-enable player colliders
        foreach (Collider col in playerColliders)
        {
            col.enabled = true;
        }

        // Update crosshair
        if (gojoForcefield.activeSelf && currentNextBot != null)
        {
            // Red heartbeat when targeting a NextBot
            crosshair.color = Color.red;

            float pulse = 1f + Mathf.Abs(Mathf.Sin(Time.time * heartbeatSpeed)) * (heartbeatScale - 1f);

            crosshair.transform.localScale = originalCrosshairScale * pulse;
        }
        else
        {
            crosshair.transform.localScale = originalCrosshairScale;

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

        // Press E to interact
        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            // Collect Gojo Orb
            // Collect Gojo Orb
            if (currentOrb != null)
            {
                currentOrb.CollectOrb();

                gojoForcefield.SetActive(true);
            }

            // Open a normal door
            if (currentDoor != null)
            {
                currentDoor.Open(transform.position);
            }

            // Pick up a key
            // Pick up a key
            else if (!hasKey && !allKeysCollected && currentKey != null)
            {
                hasKey = true;
                keysCollected++;

                if (currentKey.isCursed)
                {
                    int effect = Random.Range(0, 6);
                    string notificationMessage = "";

                    switch (effect)
                    {
                        case 0:
                            DoubleAllNextBotSpeeds();
                            notificationMessage = "Cursed key: All NextBot speeds doubled!";
                            break;

                        case 1:
                            RemoveRandomNextBot();
                            notificationMessage = "Cursed key: A NextBot disappeared!";
                            break;

                        case 2:
                            GiveRandomMoney();
                            notificationMessage = "Cursed key: You received money!";
                            break;

                        case 3:
                            TakeRandomMoney();
                            notificationMessage = "Cursed key: You lost money!";
                            break;

                        case 4:
                            AddRandomNextBot();
                            notificationMessage = "Cursed key: Another NextBot has joined!";
                            break;

                        case 5:
                            FlipScreenUpsideDown();
                            notificationMessage = "Cursed key: Your screen has been flipped!";
                            break;
                    }

                    ShowCursedKeyNotification(notificationMessage);
                }

                if (keyPickupSound != null)
                {
                    AudioSource.PlayClipAtPoint(
                        keyPickupSound,
                        transform.position
                    );
                }

                Destroy(currentKey.gameObject);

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

                if (keysCollected >= requiredKeys)
                {
                    allKeysCollected = true;

                    RemoveRemainingKeys();

                    Debug.Log("ALL FIVE KEYS COLLECTED! Remaining keys removed.");
                }
            }

            // Unlock a lock
            else if (hasKey && currentLock != null)
            {
                hasKey = false;
                currentLock.Unlock();

                Debug.Log("Unlocked a lock!");
            }

            // Open a treasure chest
            else if (currentChest != null)
            {
                currentChest.Open();
            }
        }

        // Activate Gojo ability with Q
        if (Keyboard.current != null &&
            Keyboard.current.qKey.wasPressedThisFrame)
        {
            if (gojoForcefield.activeSelf && currentNextBot != null)
            {
                gojoCinematicManager.PlayCinematic();
            }
        }
    }

    private void RemoveRemainingKeys()
    {
        KeyPickup[] remainingKeys = FindObjectsOfType<KeyPickup>();

        foreach (KeyPickup key in remainingKeys)
        {
            Destroy(key.gameObject);
        }

        Debug.Log("All remaining keys have been removed!");
    }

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

    private void GiveRandomMoney()
    {
        int amount = Random.Range(50, 201);

        moneyManager.AddMoney(
            amount,
            "Cursed key reward"
        );

        Debug.Log("Cursed key gave you $" + amount + "!");
    }

    private void TakeRandomMoney()
    {
        int amount = Random.Range(25, 101);

        moneyManager.AddMoney(
            -amount,
            "Cursed key penalty"
        );

        Debug.Log("Cursed key stole $" + amount + "!");
    }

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

    public void ResetKeysForNewFloor()
    {
        keysCollected = 0;
        hasKey = false;
        allKeysCollected = false;

        Debug.Log("Key collection reset for new floor!");
    }

    public void ApplyPermanentReachUpgrade(float amount)
    {
        firstPersonDistance += amount;
        thirdPersonDistance += amount;

        Debug.Log("Permanent interaction reach upgrade purchased!");
    }

    private void ShowCursedKeyNotification(string message)
    {
        cursedKeyNotification.text = message;
        cursedKeyNotification.gameObject.SetActive(true);

        if (notificationCoroutine != null)
        {
            StopCoroutine(notificationCoroutine);
        }

        notificationCoroutine = StartCoroutine(HideCursedKeyNotification());
    }

    private IEnumerator HideCursedKeyNotification()
    {
        yield return new WaitForSeconds(3f);

        cursedKeyNotification.gameObject.SetActive(false);
        notificationCoroutine = null;
    }
}
