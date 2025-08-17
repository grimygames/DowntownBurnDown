using UnityEngine;

public class FloatingEffect : MonoBehaviour
{
    [Header("Floating Movement")]
    [Tooltip("How high the object floats up and down.")]
    public float floatHeight = 0.5f; // Max vertical displacement from initial position
    [Tooltip("How fast the object floats up and down.")]
    public float floatSpeed = 2.0f; // Speed of the oscillation

    private Vector3 initialPosition;

    void Start()
    {
        initialPosition = transform.position;
    }

    void Update()
    {
        // Calculate the new Y position using a sine wave for smooth oscillation
        float newY = initialPosition.y + Mathf.Sin(Time.time * floatSpeed) * floatHeight;

        // Apply the new position to the main GameObject
        transform.position = new Vector3(initialPosition.x, newY, initialPosition.z);
    }
}