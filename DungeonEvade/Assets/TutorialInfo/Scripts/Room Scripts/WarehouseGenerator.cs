
using UnityEngine;

public class WarehouseGenerator : MonoBehaviour
{
    public GameObject[] templates;

    // Stores the currently generated warehouse.
    public GameObject currentWarehouse;

    private void Start()
    {
        GenerateWarehouse();
    }

    public void GenerateWarehouse()
    {
        int index =
            Random.Range(
                0,
                templates.Length
            );

        currentWarehouse = Instantiate(
            templates[index],
            Vector3.zero,
            Quaternion.identity,
            transform
        );

        Debug.Log(
            "Generated warehouse: " +
            templates[index].name
        );
    }
}
