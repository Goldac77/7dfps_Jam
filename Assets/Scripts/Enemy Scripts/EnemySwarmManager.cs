using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySwarmManager : MonoBehaviour
{
    //This script handles enemy spawning, spawn intervals, and difficulty for each wave
    //This script will have full knowledge on both the player (health, location, ammo?), as well as enemy info
    [Header("Enemy Settings")]
    [SerializeField] GameObject enemyPrefab;
    [SerializeField] List<Transform> spawnPoints;
    Transform lastSpawnedPoint;
    [SerializeField] float spawnInterval;
    [SerializeField] float spawnDistance;

    [Header("Player Settings")]
    [SerializeField] Transform mainCamera;
    [SerializeField] GameObject player;
    public GameObject playerObject => player;

    void OnValidate()
    {
        RefreshSpawnPoints();


        if (spawnPoints.Count == 0)
        {
            Debug.LogError($"{this} Enemy spawn points have not been set");
        }

        if (spawnPoints.Count < 5)
        {
            Debug.LogWarning($"{this} Recommend setting at least 8 spawn points");
        }

        if (enemyPrefab == null)
        {
            Debug.LogError($"{this} Enemy prefab has not been assigned");
        }

        if (player == null)
        {
            Debug.LogError($"{this} Player object has not been assigned");
        }
    }


    //Remove empty points in the list
    void RefreshSpawnPoints()
    {
#if UNITY_EDITOR
        for (int i = spawnPoints.Count - 1; i >= 0; i--)
        {
            if (spawnPoints[i] == null)
            {
                spawnPoints.RemoveAt(i);
            }
        }
#endif
    }


    void Start()
    {
        Invoke(nameof(SpawnEnemies), 5f);
    }


    //Spawn only enemies that are a certain distance from the player??
    void SpawnEnemies()
    {
        Debug.Log($"{this} spawning enemies");

        StartCoroutine(spawnDistanceCoroutine());
    }

    //Consider pooling this, where the enemies are moved to points, rather than instantiated
    IEnumerator spawnDistanceCoroutine()
    {
        foreach (var point in spawnPoints)
        {
            float distanceFromPlayer = Vector3.Distance(player.transform.position, point.position);
            SpawnPoint pointScript = point.GetComponent<SpawnPoint>();

            if (distanceFromPlayer >= spawnDistance)
            {
                if (!pointScript.IsZoneOccupied())
                {
                    GameObject enemy = Instantiate(enemyPrefab, point.position, Quaternion.identity);
                    enemy.GetComponent<AiNavigation>().SetupEnemy(this);
                    enemy.GetComponent<HealthSystem>().AssignCamera(mainCamera);

                    lastSpawnedPoint = point;
                    Debug.Log($"{this} Enemy spawned at {point.transform.name}");
                }
            }

            yield return new WaitForSeconds(spawnInterval);
        }

        Debug.Log($"{this} Done spawning enemies");
    }
}
