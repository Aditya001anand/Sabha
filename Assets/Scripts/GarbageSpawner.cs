using UnityEngine;
using System.Collections;

public class GarbageSpawner : MonoBehaviour
{
    [Header("Spawner Settings")]
    // --- MODIFIED: This is now an array to hold multiple prefabs ---
    public GameObject[] garbagePrefabs; 
    public float spawnInterval = 1.5f;
    public float spawnAreaWidth = 10f;

    void Start()
    {
        // --- ADDED: Safety check to ensure prefabs are assigned ---
        if (garbagePrefabs == null || garbagePrefabs.Length == 0)
        {
            Debug.LogError("No garbage prefabs assigned to the spawner!");
            return; // Stop if no prefabs are set
        }

        StartCoroutine(SpawnGarbageRoutine());
    }

    private IEnumerator SpawnGarbageRoutine()
    {
        while (true)
        {
            // --- MODIFIED: Randomly select a prefab from the array ---
            int randomIndex = Random.Range(0, garbagePrefabs.Length);
            GameObject prefabToSpawn = garbagePrefabs[randomIndex];

            float randomX = Random.Range(-spawnAreaWidth / 2, spawnAreaWidth / 2);
            Vector3 spawnPosition = new Vector3(transform.position.x + randomX, transform.position.y, 0);

            // Instantiate the randomly chosen prefab
            Instantiate(prefabToSpawn, spawnPosition, Quaternion.identity);
            
            yield return new WaitForSeconds(spawnInterval);
        }
    }
}