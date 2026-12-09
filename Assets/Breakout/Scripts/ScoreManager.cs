using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public TMP_Text scoreText;
    public TMP_Text livesText;
    public TMP_Text gameOverText;

    int score = 0;
    int lives = 3;

    void Start()
    {
        UpdateScore();
        UpdateLives();

        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(false);
        }
    }

    public void AddPoint()
    {
        score++;
        UpdateScore();
    }

    public void LoseLife()
    {
        lives--;

        if (lives < 0)
        {
            lives = 0;
        }

        UpdateLives();
        if (lives == 0 && gameOverText != null)

        {
            gameOverText.gameObject.SetActive(true);
            Time.timeScale = 0f; 
        }

        
    }

    void UpdateScore()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }

    void UpdateLives()
    {
        if (livesText != null)
        {
            livesText.text = "Lives: " + lives;
        }
    }
}