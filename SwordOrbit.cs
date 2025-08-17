using System.Collections;
using UnityEngine;
using System.Linq; // Required for the .Contains() method on arrays

public class SwordOrbit : MonoBehaviour
{
    public float slashSpeed = 360f;
    public float slashDistance = 1f;
    public int damage = 3;
    public float swordFadeDuration = 0.2f; // Duration for sword fade
    public float trashCanFadeDuration = 0.7f; // New: Duration for trash can fade
    public Vector3 swordOffset = new Vector3(0.5f, 0f, 0f); // Offset from player

    // Array to hold prefabs to be spawned randomly
    public GameObject[] randomPrefabs;

    // Customizable array of tags for trash can GameObjects
    // Assign these tags to your various trash can GameObjects in Unity.
    public string[] trashCanTags = { "TrashCan" }; // Default tag, can be changed in Inspector

    // New: Offset for spawning the prefab relative to the trash can's fall direction
    public float prefabSpawnOffset = 0.7f; // Adjust this value in the Inspector

    private Transform playerTransform;
    private bool isSlashing = false;
    private SpriteRenderer spriteRenderer;

    private void Start()
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        spriteRenderer = GetComponent<SpriteRenderer>();
        // Initialize the sword as transparent
        spriteRenderer.color = new Color(1f, 1f, 1f, 0f);
    }

    private void Update()
    {
        // Keep the sword's position relative to the player
        transform.position = playerTransform.position + swordOffset;

        // Check for player input to initiate a slash
        if (Input.GetButtonDown("Fire2") && !isSlashing)
        {
            StartCoroutine(Slash());
        }
    }

    // Coroutine to handle the slashing animation and logic
    private IEnumerator Slash()
    {
        isSlashing = true; // Set slashing state to true

        // Fade in the sword sprite using swordFadeDuration
        yield return StartCoroutine(Fade(0f, 1f, swordFadeDuration));

        // Determine the direction of the slash based on mouse position
        Vector2 slashDirection = GetSlashDirection();

        if (slashDirection != Vector2.zero)
        {
            Vector2 startPosition = transform.position; // Sword's current position
            Vector2 endPosition = startPosition + (Vector2)slashDirection * slashDistance; // End position of the slash

            float currentAngle = 0f;
            float totalAngle = 90f; // Total angle for the slash arc

            // Animate the sword's rotation and position during the slash
            while (currentAngle <= totalAngle)
            {
                float t = currentAngle / totalAngle;
                Vector2 currentPosition = Vector2.Lerp(startPosition, endPosition, t); // Lerp for position

                // Calculate rotation based on slash direction
                float angle = Mathf.Atan2(slashDirection.y, slashDirection.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.Euler(0, 0, angle + 90f); // Rotate the sword
                transform.position = currentPosition; // Update sword position

                currentAngle += slashSpeed * Time.deltaTime; // Increment angle based on slash speed
                yield return null; // Wait for the next frame
            }
        }

        // Fade out the sword sprite using swordFadeDuration
        yield return StartCoroutine(Fade(1f, 0f, swordFadeDuration));

        isSlashing = false; // Reset slashing state
    }

    // Coroutine to handle fading the sword sprite's alpha
    private IEnumerator Fade(float startAlpha, float endAlpha, float duration)
    {
        float time = 0f;
        while (time < duration)
        {
            float alpha = Mathf.Lerp(startAlpha, endAlpha, time / duration); // Interpolate alpha
            spriteRenderer.color = new Color(1f, 1f, 1f, alpha); // Apply new alpha
            time += Time.deltaTime;
            yield return null;
        }
        spriteRenderer.color = new Color(1f, 1f, 1f, endAlpha); // Ensure final alpha is set
    }

    // Determines the slash direction based on mouse position relative to the player
    private Vector2 GetSlashDirection()
    {
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0f; // Ensure Z is 0 for 2D calculations
        Vector2 direction = mousePosition - playerTransform.position;
        return direction.normalized; // Return normalized direction
    }

    // New coroutine to fade out and then destroy a GameObject's SpriteRenderer
    private IEnumerator FadeAndDestroy(SpriteRenderer targetSpriteRenderer, float duration)
    {
        if (targetSpriteRenderer == null)
        {
            // If there's no SpriteRenderer, just destroy the GameObject after the duration
            Destroy(targetSpriteRenderer.gameObject, duration);
            yield break; // Exit the coroutine
        }

        float time = 0f;
        Color startColor = targetSpriteRenderer.color;
        Color endColor = new Color(startColor.r, startColor.g, startColor.b, 0f); // Fade to transparent

        while (time < duration)
        {
            targetSpriteRenderer.color = Color.Lerp(startColor, endColor, time / duration);
            time += Time.deltaTime;
            yield return null;
        }
        targetSpriteRenderer.color = endColor; // Ensure it's fully transparent

        // Destroy the GameObject after fading
        Destroy(targetSpriteRenderer.gameObject);
    }

    // Called when the sword's collider enters another 2D collider
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Check if the collided object is an "Enemy" and the sword is currently slashing
        if (collision.gameObject.CompareTag("Enemy") && isSlashing)
        {
            Enemy enemy = collision.gameObject.GetComponent<Enemy>();
            if (enemy != null)
            {
                // Calculate direction for knockback
                Vector2 direction = transform.position - enemy.transform.position;
                direction.Normalize();
                enemy.TakeDamage(damage, direction); // Apply damage to the enemy
            }
        }
        // Check if the collided object's tag is present in the trashCanTags array and the sword is slashing
        else if (trashCanTags.Contains(collision.gameObject.tag) && isSlashing)
        {
            Transform trashCanTransform = collision.gameObject.transform;
            Vector3 spawnPosition = trashCanTransform.position; // Initialize spawn position

            // Determine the direction of the hit based on sword vs trash can X position
            // If sword is to the right of the trash can, trash can falls left (+90 degrees)
            // If sword is to the left of the trash can, trash can falls right (-90 degrees)
            if (transform.position.x > trashCanTransform.position.x)
            {
                trashCanTransform.rotation = Quaternion.Euler(0, 0, 90); // Fall left
                spawnPosition.x -= prefabSpawnOffset; // Spawn to the left of the trash can
            }
            else
            {
                trashCanTransform.rotation = Quaternion.Euler(0, 0, -90); // Fall right
                spawnPosition.x += prefabSpawnOffset; // Spawn to the right of the trash can
            }

            // Spawn a random prefab if there are any defined
            if (randomPrefabs.Length > 0)
            {
                // Choose a random index from the randomPrefabs array
                int randomIndex = Random.Range(0, randomPrefabs.Length);
                // Instantiate the chosen prefab at the calculated spawn position
                Instantiate(randomPrefabs[randomIndex], spawnPosition, Quaternion.identity);
            }

            // Get the SpriteRenderer of the trash can
            SpriteRenderer trashCanSpriteRenderer = collision.gameObject.GetComponent<SpriteRenderer>();
            if (trashCanSpriteRenderer != null)
            {
                // Start the fade and destroy coroutine for the trash can using trashCanFadeDuration
                StartCoroutine(FadeAndDestroy(trashCanSpriteRenderer, trashCanFadeDuration));
            }
            else
            {
                // Fallback: If no SpriteRenderer, just destroy it after the trashCanFadeDuration
                Debug.LogWarning($"Trash can '{collision.gameObject.name}' hit but has no SpriteRenderer. Destroying after {trashCanFadeDuration} seconds.");
                Destroy(collision.gameObject, trashCanFadeDuration);
            }
        }
    }
}
