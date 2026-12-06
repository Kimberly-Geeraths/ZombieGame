
using UnityEngine;

public class ZombieHandSpawner : MonoBehaviour
{
    [SerializeField] private GameObject zombieHandPrefab;
    [SerializeField] private GameManager gameManager;

    [SerializeField] private float spawnInterval = 8f;
    [SerializeField] private float minSpawnX = -8f;
    [SerializeField] private float maxSpawnX = 8f;
    [SerializeField] private float spawnY = -4f;

    private float spawnTimer;

    private void Update()
    {
        if (gameManager == null || !gameManager.gameStarted || gameManager.easyMode)
        {
            return;
        }

        spawnTimer += Time.deltaTime;

        if (spawnTimer >= spawnInterval)
        {
            float randomX = Random.Range(minSpawnX, maxSpawnX);

            Vector3 spawnPosition = new Vector3(randomX, spawnY, 0f);

            Instantiate(zombieHandPrefab, spawnPosition, Quaternion.identity);

            Debug.Log("Zombiehand gespawned op X: " + randomX);

            spawnTimer = 0f;
        }
    }
}
