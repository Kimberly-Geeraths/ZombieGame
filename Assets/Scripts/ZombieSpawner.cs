using UnityEngine;
using TMPro;

public class ZombieSpawner : MonoBehaviour
{

    [SerializeField] private GameObject zombiePrefab;
    [SerializeField] private float spawnInterval = 5f;
    [SerializeField] private float minSpawnX = -8f;
    [SerializeField] private float maxSpawnX = 8f;
    [SerializeField] private float spawnY = -4f;
    [SerializeField] private int maxZombies = 30;
    [SerializeField] private int maxSpawnedZombies = 40;
    [SerializeField] private TextMeshProUGUI zombieCounter;
    [SerializeField] private GameManager gameManager;

    private int spawnedZombies = 0;
    private int killedZombies = 0;
    public int KilledZombies => killedZombies;

    private float spawnTimer;


    private void Update()
    {
        if (!gameManager.gameStarted)
        {
            return;
        }

        spawnTimer += Time.deltaTime;

        float interval = spawnInterval;

        if (!gameManager.easyMode)
        {
            interval = spawnInterval - 1f;
        }

        if (spawnTimer >= interval && spawnedZombies < maxSpawnedZombies)
        {
            SpawnZombie();
            spawnedZombies++;
            spawnTimer = 0f;
        }

    }

    private void SpawnZombie()
    {
        float randomX = Random.Range(minSpawnX, maxSpawnX);

        Vector3 spawnPosition = new Vector3(randomX, spawnY, 0f);

        Instantiate(zombiePrefab, spawnPosition, Quaternion.identity);

    }

    public void ZombieKilled()
    {
        killedZombies++;

        Debug.Log("Zombies gedood: " + killedZombies + "/" + maxZombies);

        zombieCounter.text = killedZombies.ToString("00") + "/" + maxZombies;

        if (killedZombies >= maxZombies)
        {
            gameManager.WinGame();
        }
    }

    public void setDifficulty()
    {
        maxZombies = 30;

        spawnedZombies = 0;
        killedZombies = 0;
        spawnTimer = 0f;

        zombieCounter.text = "00/" + maxZombies;


    }
}
