
using System.Collections;
using UnityEngine;

public class StarCollect : MonoBehaviour
{
    public ScoreManager scoreManager;
    public GameObject basket;
    public float fallDelay = 0f;

    // Height where a star counts as missed
    public float missY = -6f;

    private Rigidbody2D rb;
    private bool alreadyCounted = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.simulated = false;
        StartCoroutine(StartFalling());
    }

    IEnumerator StartFalling()
    {
        yield return new WaitForSeconds(fallDelay);
        rb.simulated = true;
    }

    void Update()
    {
        // Check if the star fell below the screen
        if (!alreadyCounted && transform.position.y < missY)
        {
            alreadyCounted = true;
            scoreManager.MissedStar();
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (alreadyCounted) return;

        if (other.gameObject == basket)
        {
            alreadyCounted = true;
            scoreManager.AddPoint();
            Destroy(gameObject);
        }
    }
}
