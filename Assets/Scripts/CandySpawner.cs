using UnityEngine;

public class CandySpawner : MonoBehaviour
{
    [Header("Candy Settings")]
    public GameObject candyPrefab;
    public int candyCount = 5;

    [Header("Spawn Area (Left Half)")]
    public float minX = -17f;
    public float maxX = -3f;
    public float minY = -5f;
    public float maxY = 0f;

    [Header("Spacing")]
    public float minDistanceBetweenCandies = 2f;

    private int spawned = 0;

    void Start()
    {
        SpawnCandies();
    }

    void SpawnCandies()
    {
        int attempts = 0;

        while (spawned < candyCount && attempts < 200)
        {
            attempts++;

            Vector3 pos = new Vector3(
                Random.Range(minX, maxX),
                Random.Range(minY, maxY),
                0f
            );

            if (!IsTooCloseToCandy(pos))
            {
                Instantiate(candyPrefab, pos, Quaternion.identity);
                spawned++;
            }
        }
    }

    bool IsTooCloseToCandy(Vector3 pos)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(pos, minDistanceBetweenCandies);

        foreach (var h in hits)
        {
            if (h.CompareTag("Candy"))
                return true;
        }

        return false;
    }
}
