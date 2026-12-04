
using UnityEngine;

public class GojoOrbSpawner : MonoBehaviour
{
    public float floatHeight = 5f;
    public float descendSpeed = 2f;

    private Vector3 targetPosition;
    private bool descending = false;

    private void Start()
    {
        targetPosition = transform.position;

        transform.position = new Vector3(
            targetPosition.x,
            targetPosition.y + floatHeight,
            targetPosition.z
        );
    }

    private void Update()
    {
        if (descending)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPosition,
                descendSpeed * Time.deltaTime
            );

            if (transform.position == targetPosition)
            {
                descending = false;
            }
        }
    }

    public void StartDescending()
    {
        descending = true;
    }

    public void CollectOrb()
    {
        Destroy(gameObject);

        Debug.Log("Gojo Orb collected!");
    }
}
