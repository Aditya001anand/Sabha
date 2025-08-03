using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; // Required for using TextMeshPro UI

public class ScoreScreenManager : MonoBehaviour
{
    // You drag your UI Text element into this slot in the Inspector
    public TextMeshProUGUI scoreText;
    
    // Scene names for the buttons
    public string arcadeSceneName = "TopDownStreet_Arcade";
    public string mainMenuSceneName = "MainMenu";

    void Start()
    {
        // This is the line that makes the score visible
         AudioManager.Instance.StopAll();
        if (scoreText != null)
        {
            // It reads the saved score, converts it to text, and shows it.
            scoreText.text = GameManager.finalScore.ToString();
        }
    }

    // --- Button Functions ---
    public void PlayAgain()
    {
        SceneManager.LoadScene(arcadeSceneName);
    }

    public void GoToMainMenu()
    {
        SceneManager.LoadScene(mainMenuSceneName);
    }
}