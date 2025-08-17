using UnityEngine;

public class BulletSpin : MonoBehaviour
{
    public float spinSpeed = 360f; // Degrees per second
    public Vector3 spinAxis = Vector3.forward; // Rotation around the Z-axis (for 2D)

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // Optional: Apply an initial random spin direction.
        if(Random.value > 0.5f){
            spinSpeed *= -1;
        }

    }

    void Update()
    {
        // Rotate the bullet based on spinSpeed and spinAxis.
        transform.Rotate(spinAxis, spinSpeed * Time.deltaTime);
    }

    //Optional way to add spin using angular velocity.
    public void AddAngularVelocity(float velocity)
    {
        if(rb != null)
        {
            rb.angularVelocity = velocity;
        }
    }
}