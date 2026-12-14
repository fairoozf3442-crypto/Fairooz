using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public TMP_Text scoreText;
    public TMP_Text livesText;
    public TMP_Text gameOverText;
    public TMP_Text youWonText;

    int score = 0;
    int lives = 3;
    int missedStars = 0;
    bool gameEnded = false;

    void Start()
    {
        Time.timeScale = 1f;

        UpdateScore();
        UpdateLives();

        gameOverText.gameObject.SetActive(false);
        youWonText.gameObject.SetActive(false);
    }

    public void AddPoint()
    {
        if (gameEnded) return;

        score++;
        UpdateScore();
        Debug.Log("Current Score: " + score);

        if (score >= 9)
        {
            gameEnded = true;
            youWonText.gameObject.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    public void LoseLife()
    {
        if (gameEnded) return;

        lives--;

        if (lives < 0)
        lives = 0;

        UpdateLives();

        if (lives == 0)
        {
            gameEnded = true;
            gameOverText.gameObject.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    void UpdateScore()
    {
        scoreText.text = "Score: " + score;
    }

    void UpdateLives()
    {
        livesText.text = "Lives: " + lives;
    }
   
    public void MissedStar()
    {
        if (gameEnded) return;

        missedStars++;

        Debug.Log("Missed Stars: " + missedStars);

        if (missedStars >= 2)
        {
            gameEnded = true;
            gameOverText.gameObject.SetActive(true);
            Time.timeScale = 0f;
        }   
    }

}