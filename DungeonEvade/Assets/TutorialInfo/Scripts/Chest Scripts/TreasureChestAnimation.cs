using UnityEngine;

public class TreasureChestAnimation : MonoBehaviour
{
    // Controls how quickly the chest moves up and down.
    public float rotationSpeed = 60f;

    // Controls the maximum height of the floating animation.
    public float floatSpeed = 2f;

    // Stores the chest's original local position so it can float around that point.
    public float floatHeight = 0.15f;

    private Vector3 startPosition;

    void Start()
    {
        // Save the chest's starting position when the scene begins.
        startPosition = transform.localPosition;
    }

    void Update()
    {
        // Continuously rotate the chest around its vertical axis.
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);

        // Use a sine wave to create a smooth, repeating up-and-down movement.
        float newY = Mathf.Sin(Time.time * floatSpeed) * floatHeight;

        // Apply the floating movement relative to the chest's original position.
        transform.localPosition = startPosition + Vector3.up * newY;
    }
}
