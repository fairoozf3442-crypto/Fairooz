using UnityEngine;

public class RockHit : MonoBehaviour
{
    public ScoreManager scoreManager;
    public GameObject basket;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject == basket)
        {
            scoreManager.LoseLife();
            Destroy(gameObject);
        }
    }
}