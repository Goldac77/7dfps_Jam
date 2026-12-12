using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class EnemySwarmManager : MonoBehaviour
{
    //This script handles enemy spawning, spawn intervals, and difficulty for each wave
    //This script will have full knowledge on both the player (health, location, ammo?), as well as enemy info
    [Header("Enemy Settings")]
    [SerializeField] GameObject enemyPrefab;
    [SerializeField] List<Transform> spawnPoints;
    Transform lastSpawnedPoint;
    [SerializeField] bool distanceCheck;
    [SerializeField] float spawnInterval;
    [SerializeField] float spawnDistance;
    [SerializeField] AudioSource audioSource;
    [SerializeField] List<AudioClip> spawnAudios = new List<AudioClip>();

    [Header("Player Settings")]
    [SerializeField] Transform mainCamera;
    //[SerializeField] GameObject player;
    //public GameObject playerObject => player;

    private List<GameObject> Instances = new();
    [Header("Room Settings")]

    public int MaximumCountAtOnce = 4;
    public int CapacityCount = 10;

    public UnityEvent OnQuotaReach;
    void OnValidate()
    {
        RefreshSpawnPoints();


        if (spawnPoints.Count == 0)
        {
            Debug.LogError($"{this} Enemy spawn points have not been set",gameObject);
        }

        if (spawnPoints.Count < 5)
        {
            Debug.LogWarning($"{this} Recommend setting at least 8 spawn points",this);
        }

        if (enemyPrefab == null)
        {
            Debug.LogError($"{this} Enemy prefab has not been assigned",this);
        }

        /*if (player == null)
        {
            Debug.LogError($"{this} Player object has not been assigned");
        }*/

        if (audioSource.gameObject == this)
        {
            audioSource = GetComponent<AudioSource>();
        }

        if(mainCamera == null)
        {
            mainCamera = FindAnyObjectByType<Camera>().transform;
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


    void OnEnable()
    {
        SpawnEnemies();
    }


    Coroutine currentCoroutine;
    //Spawn only enemies that are a certain distance from the player??
    public void SpawnEnemies()
    {
        Debug.Log($"{this} spawning enemies");

        if(currentCoroutine!=null)
            StopCoroutine(currentCoroutine);
        currentCoroutine = StartCoroutine(nameof(spawnDistanceCoroutine));
    }

    //Consider pooling this, where the enemies are moved to points, rather than instantiated
    IEnumerator spawnDistanceCoroutine()
    {
        while (true)
        {
            Debug.Log(spawnPoints.Count,gameObject);
            foreach (var point in spawnPoints)
            {
                while (Instances.Count > MaximumCountAtOnce)
                {
                    Debug.Log("Waiting for enemy killing");
                    yield return Awaitable.EndOfFrameAsync();
                }

                if(CapacityCount<1)
                {
                    Debug.Log("Waiting for enemy extincion");
                    while(Instances.Count!=0)
                        yield return Awaitable.EndOfFrameAsync();

                    break;
                }

                float distanceFromPlayer = Vector3.Distance(GameHelper.Character.position, point.position);
                SpawnPoint pointScript = point.GetComponent<SpawnPoint>();

                if (distanceCheck)
                {
                    if (distanceFromPlayer >= spawnDistance)
                    {
                        if (!pointScript.IsZoneOccupied())
                        {
                            SpawnEnemy(point);
                        }
                    }
                }
                else
                {
                    if (!pointScript.IsZoneOccupied())
                    {
                        SpawnEnemy(point);
                    }
                }

                yield return new WaitForSeconds(spawnInterval);
            }

            if(CapacityCount<1&&Instances.Count==0) break;

            yield return new WaitForSeconds(.5f);
            Debug.Log($"{this} Done spawning enemies");
        }

        OnQuotaReach?.Invoke();  
    }

    private void SpawnEnemy(Transform point)
    {
        GameObject enemy = Instantiate(enemyPrefab, point.position, Quaternion.identity);
        enemy.GetComponent<AiNavigation>().SetupEnemy(this);
        var healthsys = enemy.GetComponent<HealthSystem>();
        healthsys.AssignCamera(mainCamera);


        Instances.Add(enemy);
        healthsys.OnDeath += (go) =>
        {
            Instances.Remove(go);
            CapacityCount--;
        };

        audioSource.transform.position = point.position;
        PlayAudio();

        lastSpawnedPoint = point;
        Debug.Log($"{this} Enemy spawned at {point.transform.name}");
    }

    void PickRandomAudio()
    {
        int index = Random.Range(0, spawnAudios.Count);

        audioSource.clip = spawnAudios[index];
    }

    void PlayAudio()
    {
        PickRandomAudio();

        if (audioSource.isPlaying)
        {
            audioSource.Stop();
        }

        audioSource.Play();
    }
}
