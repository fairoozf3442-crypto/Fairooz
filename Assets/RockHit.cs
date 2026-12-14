using UnityEngine;

public class RockHit : MonoBehaviour
{
    public ScoreManager scoreManager;
    public GameObject basket;

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Rock touched: " + other.gameObject.name);

        if (other.gameObject == basket)
        {
            scoreManager.LoseLife();
            Destroy(gameObject);
        }
    }
}
