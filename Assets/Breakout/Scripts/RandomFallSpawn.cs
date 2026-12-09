using UnityEngine;

public class RandomFallSpawn : MonoBehaviour
{
    public float minX = -5f;
    public float maxX = 5f;
    public float spawnY = 5f;
    public float bottomLimit = -6f;

    Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        SpawnRock();
    }

    void Update()
    {
        if (transform.position.y < bottomLimit)
        {
            SpawnRock();
        }
    }

    void SpawnRock()
    {
        float randomX = Random.Range(minX, maxX);

        transform.position = new Vector3(
            randomX, spawnY, transform.position.z);

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }
    }
}