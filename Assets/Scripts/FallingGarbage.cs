using UnityEngine;

public class FallingGarbage : MonoBehaviour
{
    // This function is called when the object is no longer visible by any camera.
    void OnBecameInvisible()
    {
        // Destroy the garbage object to clean up the scene.
        Destroy(gameObject);
    }
}