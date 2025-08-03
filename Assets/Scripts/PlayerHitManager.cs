using UnityEngine;
using UnityEngine.UI; // Required for using UI elements like Image
using UnityEngine.SceneManagement;

public class PlayerHitManager : MonoBehaviour
{
    [Header("Game Settings")]
    public int maxHits = 2;
    public string sceneToLoadOnDeath;

    [Header("UI Settings")]
    public Image healthIcon;
    public Color fullHitColor = Color.red;

    [Header("Audio Settings")] // --- ADDED SECTION ---
    public AudioClip hitSound; // The sound to play when the player is hit

    private int currentHits = 0;

    void Start()
    {
        UpdateHealthUI();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Garbage"))
        {
            currentHits++;
            Debug.Log("Player was hit! Total hits: " + currentHits);

            // --- ADDED: Play the hit sound effect ---
            if (AudioManager.Instance != null && hitSound != null)
            {
                // Uses the voiceSource via the PlaySound method, as requested
                AudioManager.Instance.PlaySound(hitSound);
            }

            Destroy(other.gameObject);
            
            UpdateHealthUI();

            if (currentHits >= maxHits)
            {
                Die();
            }
        }
    }

    void UpdateHealthUI()
    {
        if (healthIcon != null)
        {
            float hitPercentage = (float)currentHits / maxHits;
            healthIcon.color = Color.Lerp(Color.white, fullHitColor, hitPercentage);
        }
    }

    void Die()
    {
        Debug.Log("Player has been hit too many times! Game Over.");
        SceneManager.LoadScene(sceneToLoadOnDeath);
    }
}