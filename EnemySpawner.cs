using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject[] enemyPrefabs; // Array of enemy prefabs
    public int maxEnemiesOnScreen = 10; // Maximum number of enemies allowed on screen
    public float spawnInterval = 1f; // Time between enemy spawns
    public Vector2 spawnArea; // Size of the spawning area

    private float elapsedTime = 0f;
    private List<GameObject> activeEnemies = new List<GameObject>();

    private void Update()
    {
        elapsedTime += Time.deltaTime;

        if (activeEnemies.Count < maxEnemiesOnScreen && elapsedTime >= spawnInterval)
        {
            SpawnEnemies();
            elapsedTime = 0f;
        }
		
		    for (int i = activeEnemies.Count - 1; i >= 0; i--)
        {
            if (activeEnemies[i] == null)
            {
                activeEnemies.RemoveAt(i);
                SpawnEnemies();
				Debug.Log("new enemy spawned");
            }
        }
    }

private void SpawnEnemies()
{
    int numEnemiesToSpawn = Random.Range(1, 4);

    for (int i = 0; i < numEnemiesToSpawn; i++)
    {
        GameObject enemyPrefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
        GameObject enemy = Instantiate(enemyPrefab);

        // Find a suitable spawn position within the spawn area
        Vector3 spawnPosition = GetRandomSpawnPosition();

        // Check for overlaps and adjust the spawn position if necessary
        while (Physics2D.OverlapCircle(spawnPosition, enemy.GetComponent<Collider2D>().bounds.extents.x, LayerMask.GetMask("Ground", "Enemy")) != null)
        {
            spawnPosition = GetRandomSpawnPosition();
        }

        enemy.transform.position = spawnPosition;

        // Add a SpriteRenderer component if it doesn't exist
        SpriteRenderer spriteRenderer = enemy.GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            spriteRenderer = enemy.AddComponent<SpriteRenderer>();
        }

        // Set the initial alpha value to 0 for fading in
        spriteRenderer.color = new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b, 0);

        // Start a coroutine to fade in the enemy
        StartCoroutine(FadeIn(spriteRenderer));

        activeEnemies.Add(enemy);
    }
}

private IEnumerator FadeIn(SpriteRenderer spriteRenderer)
{
    float targetAlpha = 1f; // Target alpha value for full visibility
    float fadeDuration = 1f; // Duration of the fade-in effect

    float elapsedTime = 0f;
    while (elapsedTime < fadeDuration)
    {
        elapsedTime += Time.deltaTime;

        // Calculate the new alpha value based on the elapsed time
        float alpha = Mathf.Lerp(0f, targetAlpha, elapsedTime / fadeDuration);

        // Set the alpha value of the SpriteRenderer
        spriteRenderer.color = new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b, alpha);

        yield return null;   

    }
}

    private Vector3 GetRandomSpawnPosition()
    {
        return transform.position + new Vector3(Random.Range(-spawnArea.x / 2, spawnArea.x / 2), Random.Range(-spawnArea.y / 2, spawnArea.y / 2), 0);
    }
}
