using UnityEngine;
using System.Collections;

public class BubbleSpawner : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject standardBubblePrefab; // Normal bubble
    public GameObject badBubblePrefab; // The -1 life bubble
    public GameObject shieldBubblePrefab; // Shield
    public GameObject lifeBubblePrefab; // +1 life bubble

    [Header("Spawn Boundaries")]
    public float minX = -8f;
    public float maxX = 8f;
    public float spawnY = 6f;

    [Header("Difficulty Scaling")]
    [Range(2f, 10f)] public float initialBadSpawnDelay = 3.0f; // Start every 3 seconds
    [Range(0.1f, 1f)] public float minimumBadSpawnDelay = 0.6f; // Max speed 0.6s
    [Range(0.001f, 0.1f)] public float difficultyFactor = 0.01f;    // How much faster it gets per second
    [Range(1f, 60f)] public float minLifeSpawnDelay = 10f;   // Minimum spawn delay for +1 life bubble
    [Range(1f, 60f)] public float maxLifeSpawnDelay = 40f;   // Maximum spawn delay for +1 life bubble
    [Range(1f, 60f)] public float minShieldSpawnDelay = 10f;   // Minimum spawn delay for shield
    [Range(1f, 60f)] public float maxShieldSpawnDelay = 20f;   // Maximum spawn delay for shield
    [Range(1f, 60f)] public float minBubbleSpawnDelay = 1;   // Minimum spawn delay for bubble
    [Range(1f, 60f)] public float maxBubbleSpawnDelay = 3f;   // Maximum spawn delay for bubble
    [Range(0.8f, 2f)] public float checkRadius = 0.8f;   // Radius to check before spawning



    private float currentBadDelay;

    void Start()
    {
        currentBadDelay = initialBadSpawnDelay;

        // Start separate routines so they don't block each other
        StartCoroutine(SpawnStandardBubbles());
        StartCoroutine(SpawnBadBubbles());
        StartCoroutine(SpawnShieldBubbles());
        StartCoroutine(SpawnLifeBubbles());
    }

    void Update()
    {
        // Every frame, we slightly decrease the delay for the bad bubbles
        if (currentBadDelay > minimumBadSpawnDelay)
        {
            currentBadDelay -= Time.deltaTime * difficultyFactor;
        }
    }

    IEnumerator SpawnBadBubbles()
    {
        while (true)
        {
            // Wait for the CURRENT dynamic delay
            yield return new WaitForSeconds(currentBadDelay);

            SpawnItem(badBubblePrefab);
        }
    }

    IEnumerator SpawnStandardBubbles()
    {
        while (true)
        {
            // Standard bubbles stay at a consistent pace (e.g., every 2s)
            yield return new WaitForSeconds(Random.Range(minBubbleSpawnDelay, maxBubbleSpawnDelay));
            SpawnItem(standardBubblePrefab);
        }
    }

    IEnumerator SpawnShieldBubbles()
    {
        while (true)
        {
            // Shield bubbles are rare!
            yield return new WaitForSeconds(Random.Range(minShieldSpawnDelay, maxShieldSpawnDelay));
            SpawnItem(shieldBubblePrefab);
        }
    }
    IEnumerator SpawnLifeBubbles()
    {
        while (true)
        {
            // Extra lives should be quite rare to keep the game challenging
            yield return new WaitForSeconds(Random.Range(minLifeSpawnDelay, maxLifeSpawnDelay));
            SpawnItem(lifeBubblePrefab);
        }
    }

    void SpawnItem(GameObject prefab)
    {
        if (prefab == null) return;

        Vector3 spawnPos = Vector3.zero;
        bool isAreaClear = false;
        int maxAttempts = 10; // Give it a few tries to find a gap
        int attempts = 0;

        while (!isAreaClear && attempts < maxAttempts)
        {
            // Pick a random X within boundaries
            spawnPos = new Vector3(Random.Range(minX, maxX), spawnY, 0);

            // Check if ANY collider is already there
            // checkRadius should be slightly larger than bubble sprite
            Collider2D hit = Physics2D.OverlapCircle(spawnPos, checkRadius);

            if (hit == null)
            {
                // Area is clear
                isAreaClear = true;
            }

            attempts++;
        }

        // Only instantiate if we found a clear spot
        if (isAreaClear)
        {
            Instantiate(prefab, spawnPos, Quaternion.identity);
        }
    }
}