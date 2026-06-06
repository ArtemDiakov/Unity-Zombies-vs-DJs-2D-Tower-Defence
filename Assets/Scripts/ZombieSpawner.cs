using UnityEngine;

public class ZombieSpawner : MonoBehaviour
{
    public GameObject zombiePrefab;
    public Transform[] spawnPoints;

    public float spawnInterval = 3f;
    private float timer = 0f;

    public int maxZombies = 10;   // how many zombies total (assignment requirement)
    private int zombiesSpawned = 0;

    // Counter for sorting order per lane
    private int[] laneCounters;

    void Start()
    {
        // Initialize lane counters based on number of spawn points
        laneCounters = new int[spawnPoints.Length];
    }

    void Update()
    {
        // Stop spawning when cap is reached
        if (zombiesSpawned >= maxZombies)
            return;

        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnZombie();
            timer = 0f;
        }
    }

    void SpawnZombie()
    {
        // Safety check
        if (GameManager.Instance == null)
        {
            Debug.LogError("ZombieSpawner: No GameManager in scene!");
            return;
        }

        if (spawnPoints.Length == 0 || zombiePrefab == null)
        {
            Debug.LogWarning("ZombieSpawner: No spawn points or prefab assigned!");
            return;
        }

        // Pick random lane
        int lane = Random.Range(0, spawnPoints.Length);
        Transform spawnPos = spawnPoints[lane];

        // Instantiate zombie
        GameObject zombie = Instantiate(zombiePrefab, spawnPos.position, Quaternion.identity);

        // Count and inform GameManager
        zombiesSpawned++;
        GameManager.Instance.RegisterZombie();

        // Sorting order based on lane + arrival order
        int baseOrder = (lane + 1) * 100;
        int offset = laneCounters[lane];
        laneCounters[lane]++;

        SpriteRenderer sr = zombie.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.sortingOrder = baseOrder + offset;
        }
    }
}
