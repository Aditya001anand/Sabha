using UnityEngine;

public class PlayerMovement2D : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public Rigidbody2D rb;
    public Animator animator;

    [Header("Audio Settings")] // --- ADDED SECTION ---
    public AudioClip movementMusic; // The music to play while moving
    public float timeToStartMusic = 0.5f; // The delay before music starts

    private float horizontalMove = 0f;
    private float touchInput = 0f;
    
    // --- ADDED: A timer to track continuous movement ---
    private float timeSpentMoving = 0f;

    private void Update()
    {
        // 1. Get keyboard input every frame
        float keyboardMove = Input.GetAxisRaw("Horizontal");

        // 2. Prioritize keyboard input.
        if (keyboardMove != 0)
        {
            horizontalMove = keyboardMove;
        }
        else
        {
            // 3. If no keyboard input, use touch input.
            horizontalMove = touchInput;
        }

        // --- ADDED: Audio logic based on movement duration ---
        if (horizontalMove != 0)
        {
            // Player is moving, so increase the timer.
            timeSpentMoving += Time.deltaTime;

            // Check if we've moved long enough and if the music isn't already playing.
            if (timeSpentMoving >= timeToStartMusic && !AudioManager.Instance.musicSource.isPlaying)
            {
                AudioManager.Instance.PlayMusic(movementMusic);
            }
        }
        else
        {
            // Player is not moving.
            // Reset the timer.
            timeSpentMoving = 0f;

            // If the music is playing, stop it.
            if (AudioManager.Instance.musicSource.isPlaying)
            {
                AudioManager.Instance.StopMusic();
            }
        }

        // --- Sprite and Animation Logic (Unchanged) ---
        if (horizontalMove > 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
        else if (horizontalMove < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }

        if (animator != null)
        {
            animator.SetBool("isWalking", horizontalMove != 0);
        }
    }

    private void FixedUpdate()
    {
        rb.velocity = new Vector2(horizontalMove * moveSpeed, rb.velocity.y);
    }

    // --- Public methods for UI buttons (Unchanged) ---
    public void OnPointerDown_Right() { touchInput = 1f; }
    public void OnPointerDown_Left() { touchInput = -1f; }
    public void OnPointerUp_Move() { touchInput = 0f; }
}