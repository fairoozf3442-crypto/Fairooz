using System.Collections;
using UnityEngine;

public class StarCollect : MonoBehaviour
{
    public ScoreManager scoreManager;
    public GameObject basket;
    public float fallDelay = 0f;

    private Rigidbody2D rb;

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

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject == basket)
        {
            scoreManager.AddPoint();
            Destroy(gameObject);
        }
    }
}