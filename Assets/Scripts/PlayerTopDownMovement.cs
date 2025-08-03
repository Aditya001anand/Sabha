using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerTopDownMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;

    [Header("Audio Settings")] // --- ADDED SECTION ---
    public AudioClip movementMusic;
    public float timeToStartMusic = 0.5f;

    private Rigidbody2D rb;
    private Animator animator;
    private bool isMoving = false;
    private Vector2 touchInput = Vector2.zero;
    
    // --- ADDED: A timer to track continuous movement ---
    private float timeSpentMoving = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        rb.constraints = RigidbodyConstraints2D.FreezeAll;
    }

    void Update()
    {
        // --- Combined Input Logic ---
        float keyboardX = Input.GetAxisRaw("Horizontal");
        float keyboardY = Input.GetAxisRaw("Vertical");
        Vector2 keyboardInput = new Vector2(keyboardX, keyboardY);
        Vector2 finalInput;

        if (keyboardInput.magnitude > 0) { finalInput = keyboardInput; }
        else { finalInput = touchInput; }

        // --- Original logic continues below ---
        float moveX = finalInput.x;
        float moveY = finalInput.y;

        if (moveY < 0)
            moveY = 0;

        Vector2 movement = new Vector2(moveX, moveY).normalized;

        if (movement.magnitude > 0)
        {
            // --- ADDED: Audio Timer Logic ---
            timeSpentMoving += Time.deltaTime;
            if (movementMusic != null && timeSpentMoving >= timeToStartMusic && !AudioManager.Instance.musicSource.isPlaying)
            {
                AudioManager.Instance.PlayMusic(movementMusic);
            }

            // --- Original Movement Logic ---
            if (!isMoving)
            {
                rb.constraints = RigidbodyConstraints2D.FreezeRotation;
                isMoving = true;
            }
            rb.velocity = movement * moveSpeed;
            if (animator != null)
            {
                animator.SetBool("isWalking", true);
                animator.SetBool("isTurning", moveX != 0);
            }
            if (moveX != 0)
            {
                transform.localScale = new Vector3(Mathf.Sign(moveX), 1f, 1f);
            }
        }
        else
        {
            // --- ADDED: Stop Audio & Reset Timer ---
            timeSpentMoving = 0f;
            if (AudioManager.Instance.musicSource.isPlaying)
            {
                AudioManager.Instance.StopMusic();
            }

            // --- Original Stopping Logic ---
            rb.velocity = Vector2.zero;
            rb.constraints = RigidbodyConstraints2D.FreezeAll;
            if (animator != null)
            {
                animator.SetBool("isWalking", false);
                animator.SetBool("isTurning", false);
            }
            isMoving = false;
        }
    }

    // --- Public methods for UI buttons (Unchanged) ---
    public void OnPointerDown_Up()    { touchInput.y = 1; }
    public void OnPointerDown_Down()  { touchInput.y = -1; }
    public void OnPointerDown_Left()  { touchInput.x = -1; }
    public void OnPointerDown_Right() { touchInput.x = 1; }
    public void OnPointerUp_Up()      { if (touchInput.y > 0) touchInput.y = 0; }
    public void OnPointerUp_Down()    { if (touchInput.y < 0) touchInput.y = 0; }
    public void OnPointerUp_Left()    { if (touchInput.x < 0) touchInput.x = 0; }
    public void OnPointerUp_Right()   { if (touchInput.x > 0) touchInput.x = 0; }
}