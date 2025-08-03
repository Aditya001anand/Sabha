using UnityEngine;
using UnityEngine.SceneManagement;

public class EndLevelTrigger : MonoBehaviour
{
    public string scoreSceneName = "ScoreScreen";
    public int pointsPerLife = 1000; // Bonus points for each life left

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            ScoreManager scoreManager = FindObjectOfType<ScoreManager>();
            PlayerHealth_Arcade healthManager = other.GetComponent<PlayerHealth_Arcade>();

            if (scoreManager != null && healthManager != null)
            {
                // Stop the music before changing scenes
                if (AudioManager.Instance != null) AudioManager.Instance.StopMusic();

                CalculateAndSaveScore(scoreManager.GetFinalTimeScore(), healthManager.GetLivesLeft());
                SceneManager.LoadScene(scoreSceneName);
            }
        }
    }

    void CalculateAndSaveScore(int timeScore, int livesLeft)
    {
        int lifeScore = livesLeft * pointsPerLife;

        // Final score is the time score PLUS the life bonus
        GameManager.finalScore = timeScore + lifeScore;
    }
}