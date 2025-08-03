using UnityEngine;

public class SceneAmbience : MonoBehaviour
{
    // Drag the ambient sound for this scene here.
    // Leave it empty (None) for a silent scene.
    public AudioClip ambienceTrack;

    void Start()
    {
        if (AudioManager.Instance != null)
        {
            // --- ADDED: Stop any ambient sound from the previous scene ---
            AudioManager.Instance.StopAmbience();

            // Play the new track if one is assigned
            if (ambienceTrack != null)
            {
                AudioManager.Instance.PlayAmbience(ambienceTrack);
            }
        }
    }
}