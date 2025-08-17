using UnityEngine;

public class enemyBullet : MonoBehaviour
{
    public float damageAmount = 10f;
    private PlayerHealth playerHealth;
    public float speed = 10f;
    public float lifetime = 3f;
    // public float radius = 0.5f; // Add a radius variable

    private Rigidbody2D rb;
    private Vector2 direction;
    private float startTime;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
	
	void Start()
	{
    playerHealth = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerHealth>();
	}

    void OnEnable()
    {
        startTime = Time.time;
        rb.linearVelocity = direction * speed; // Use velocity directly for consistent speed
    }

    public void SetDirection(Vector2 dir)
    {
        direction = dir;
    }

    void Update()
    {
        if (Time.time - startTime >= lifetime)
        {
            ReturnToPool();
        }
    }

    void OnTriggerEnter2D(Collider2D other) // Change to OnTriggerEnter2D
    {
    if (other.tag == "Player")   

    {
        var player = GameObject.FindGameObjectWithTag("Player");
      Vector3 direction = transform.position - player.transform.position;
      direction.Normalize();
	   playerHealth.TakeDamage(damageAmount, direction);
	   ReturnToPool();
    }
    }

    private void ReturnToPool()
    {
        rb.linearVelocity = Vector2.zero;
        gameObject.SetActive(false);
    }
}