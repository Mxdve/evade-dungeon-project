
using UnityEngine;

public class OrbRoomTrigger : MonoBehaviour
{
    public GojoOrbSpawner orb;

    private bool activated = false;

    private void OnTriggerEnter(Collider other)
    {
        if (activated) return;

        if (other.CompareTag("Player"))
        {
            // Ignore rooms that don't contain the orb
            if (orb == null) return;

            activated = true;
            orb.StartDescending();
        }
    }
}
