using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI scoreText;

    [Header("Scoring")]
    public int pointsPerSecond = 50;
    
    private float startTime;
    private int currentTimeScore;

    void Start()
    {
        startTime = Time.time;
    }

    void Update()
    {
        // Score increases based on how long you survive
        float timeTaken = Time.time - startTime;
        currentTimeScore = (int)(timeTaken * pointsPerSecond);

        if (scoreText != null)
        {
            scoreText.text = "Score: " + currentTimeScore.ToString();
        }
    }
    
    // This passes the final time score to the end trigger
    public int GetFinalTimeScore()
    {
        return currentTimeScore;
    }
}