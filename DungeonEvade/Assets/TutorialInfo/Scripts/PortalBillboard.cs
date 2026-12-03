
using UnityEngine;

public class PortalBillboard : MonoBehaviour
{
    public Transform player;

    void Start()
    {
        // Find the existing player in the scene.
        if (player == null)
        {
            GameObject playerObject = GameObject.FindWithTag("Player");

            if (playerObject != null)
            {
                player = playerObject.transform;
            }
        }
    }

    void LateUpdate()
    {
        if (player == null) return;

        Vector3 direction = player.position - transform.position;

        // Only rotate horizontally.
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                Time.deltaTime * 5f
            );
        }
    }
}
