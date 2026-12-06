using UnityEngine;

public class PickupSpawner : MonoBehaviour
{
    [SerializeField] private GameObject ammoPrefab;
    [SerializeField] private GameObject healthPrefab;

    [SerializeField] private Transform platform1;
    [SerializeField] private Transform platform2;

    [SerializeField] private float ammoInterval = 8f;
    [SerializeField] private float healthInterval = 12f;

    private float ammoTimer;
    private float healthTimer;
    private GameObject currentAmmo;
    private GameObject currentHealth;

    private void Update()
    {
        if (currentAmmo == null)
        {
            ammoTimer += Time.deltaTime;

            if (ammoTimer >= ammoInterval)
            {
                currentAmmo = SpawnPickup(ammoPrefab);
                ammoTimer = 0f;
            }
        }

        if (currentHealth == null)
        {
            healthTimer += Time.deltaTime;
            if (healthTimer >= healthInterval)
            {
                currentHealth = SpawnPickup(healthPrefab);
                healthTimer = 0f;
            }
        }

    }

    private GameObject SpawnPickup(GameObject prefab)
    {
        Transform platform = prefab == ammoPrefab ? platform1 : platform2;

        Vector3 spawnPosition = platform.position + new Vector3(0, 0.7f, 0);

        return Instantiate(prefab, spawnPosition, Quaternion.identity, platform);
    }
}
