using UnityEngine;

public class PlacementController : MonoBehaviour
{
    public GameObject soundStagePrefab;

    public float minDistance = 2f; // distance from candy or other stages

    // Play area bounds
    private float minX = -17.5f;
    private float maxX = 17f;
    private float minY = -5f;
    private float maxY = 1f;

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && GameManager.Instance.CanPlaceStage())
        {
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            worldPos.z = 0f;

            // First check if inside play area
            if (!InsidePlayArea(worldPos))
                return;

            // Check spacing
            if (CanPlaceHere(worldPos))
            {
                Instantiate(soundStagePrefab, worldPos, Quaternion.identity);
                GameManager.Instance.UseStage();
            }
        }
    }

    // -------------------------------
    // Check bounding box of play area
    // -------------------------------
    bool InsidePlayArea(Vector3 pos)
    {
        return !(pos.x < minX || pos.x > maxX || pos.y < minY || pos.y > maxY);
    }

    // -------------------------------
    // Check distance from candies + stages
    // -------------------------------
    bool CanPlaceHere(Vector3 pos)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(pos, minDistance);

        foreach (var c in hits)
        {
            if (c.CompareTag("Candy") || c.CompareTag("SoundStage"))
                return false;
        }

        return true;
    }
}
