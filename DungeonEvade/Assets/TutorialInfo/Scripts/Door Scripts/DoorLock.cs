using UnityEngine;

// Handles the removal of locks from the exit door.
public class DoorLock : MonoBehaviour
{
    // Sound effect played when the lock is unlocked.
    public AudioClip unlockSound;

    // Called when the player successfully unlocks this lock.
    public void Unlock()
    {
        // Play the unlock sound
        if (unlockSound != null)
        {
            // Create a temporary GameObject to play the sound independently.
            AudioSource audioSource = new GameObject("UnlockSound").AddComponent<AudioSource>();

            // Configure and play the unlock sound.
            audioSource.clip = unlockSound;
            audioSource.spatialBlend = 0f;
            audioSource.volume = 1f;
            audioSource.Play();

            // Destroy the temporary AudioSource after the sound finishes playing.
            Destroy(audioSource.gameObject, unlockSound.length);
        }

        // Tell the exit door that a lock was removed.
        ExitDoor exitDoor = FindObjectOfType<ExitDoor>();

        // Notify the exit door that one of its locks has been removed.
        if (exitDoor != null)
        {
            exitDoor.LockRemoved();
        }

        // Remove the unlocked lock from the scene.
        Destroy(gameObject);
    }
}
