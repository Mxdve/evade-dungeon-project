
using UnityEngine;

public class IllusionRoomVisibility : MonoBehaviour
{
    public GameObject upperFloorDecoration;

    private void Start()
    {
        upperFloorDecoration.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            upperFloorDecoration.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            upperFloorDecoration.SetActive(false);
        }
    }
}
