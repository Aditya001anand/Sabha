using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerObstacleCollision : MonoBehaviour
{
    private int hitCount = 0;
    private const int maxHits = 3;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.transform.root.name == "Obstacles")
        {
            hitCount++;
            Debug.Log("Player hit an obstacle! Hit count: " + hitCount);

            if (hitCount >= maxHits)
            {
                Debug.Log("3 hits reached! Triggering next scene or action...");
               SceneManager.LoadScene("Home");
            }
        }
    }
}
