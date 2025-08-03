using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class LoadNextSceneAfterDelay : MonoBehaviour
{
    [Header("Scene Settings")]
    public string sceneNameToLoad; // New variable for the scene name
    public float delay = 5f;      // Time before loading next scene

    private bool hasTriggered = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!hasTriggered && other.CompareTag("Player"))
        {
            // Safety check to make sure a scene name was entered in the Inspector
            if (string.IsNullOrEmpty(sceneNameToLoad))
            {
                Debug.LogError("Scene Name To Load is not set in the Inspector! Please set it on the trigger object.", this);
                return; // Stop the function if no scene name is provided
            }

            hasTriggered = true;
            StartCoroutine(LoadSceneAfterDelay());
        }
    }

    IEnumerator LoadSceneAfterDelay()
    {
        yield return new WaitForSeconds(delay);

        // Use the variable to load the scene instead of a hard-coded name
        AudioManager.Instance.StopAmbience();
        SceneManager.LoadScene(sceneNameToLoad);
    }
}