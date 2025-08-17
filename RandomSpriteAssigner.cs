using UnityEngine;

public class RandomSpriteAssigner : MonoBehaviour
{
    // The array of sprites you want to choose from
    public Sprite[] sprites; 

    void Start()
    {
        // Check if the sprites array is not empty
        if (sprites.Length > 0)
        {
            // Get the SpriteRenderer component of the GameObject this script is attached to
            SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();

            // Ensure there is a SpriteRenderer component
            if (spriteRenderer != null)
            {
                // Select a random index from the sprites array
                int randomIndex = Random.Range(0, sprites.Length);

                // Assign the randomly selected sprite to the SpriteRenderer
                spriteRenderer.sprite = sprites[randomIndex];
            }
            else
            {
                Debug.LogError("No SpriteRenderer component found on the GameObject. Please add one to use this script.");
            }
        }
        else
        {
            Debug.LogWarning("The 'sprites' array is empty. Please assign sprites in the Inspector.");
        }
    }
}