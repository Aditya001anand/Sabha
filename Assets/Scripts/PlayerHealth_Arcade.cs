using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerHealth_Arcade : MonoBehaviour
{
    [Header("Game Settings")]
    public int maxHits = 3;
    public string sceneToLoadOnDeath;

    [Header("UI Settings")]
    public Image[] hearts; 
    public Sprite fullHeart;
    public Sprite brokenHeart;

    [Header("Audio Settings")]
    public AudioClip hitSound;

    private int currentHits = 0;

    void Start()
    {
        UpdateHealthUI();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Garbage"))
        {
            if (currentHits < maxHits)
            {
                currentHits++;
                Destroy(other.gameObject);
                UpdateHealthUI();

                if (AudioManager.Instance != null && hitSound != null)
                {
                    AudioManager.Instance.PlaySound(hitSound);
                }

                if (currentHits >= maxHits)
                {
                    Die();
                }
            }
        }
    }

    void UpdateHealthUI()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < maxHits - currentHits)
            {
                hearts[i].sprite = fullHeart;
            }
            else
            {
                hearts[i].sprite = brokenHeart;
            }
        }
    }
    
    public int GetLivesLeft()
    {
        return maxHits - currentHits;
    }

    void Die()
    {
        Debug.Log("Player has been hit too many times! Game Over.");

        // --- MODIFIED: Calculate and save score before changing scenes ---
        // Find the ScoreManager to get the time survived.
        ScoreManager scoreManager = FindObjectOfType<ScoreManager>();
        if (scoreManager != null)
        {
            // The score is just the time score, since there are no lives left.
            GameManager.finalScore = scoreManager.GetFinalTimeScore();
        }

        // Stop the movement music.
        if (AudioManager.Instance != null) AudioManager.Instance.StopMusic();
        
        // Load the final scene.
        SceneManager.LoadScene(sceneToLoadOnDeath);
    }
}