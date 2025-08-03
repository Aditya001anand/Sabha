using UnityEngine;
using TMPro; // Required for TextMeshPro
using System.Collections;

public class TypewriterCard : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI textComponent; // Assign your TextMeshProUGUI component here

    [Header("Typing Settings")]
    [TextArea(3, 5)]
    public string textToShow; // The text you want to type out
    public float typingSpeed = 0.05f; // Delay between each character
    public float holdDuration = 2f;   // How long to show the text after it's typed

    // This function is called when the object becomes active
    void OnEnable()
    {
        // Start the full sequence
        StartCoroutine(PlaySequence());
    }

    private IEnumerator PlaySequence()
    {
        // --- Part 1: Typing out the text ---
        textComponent.text = ""; // Clear the text field initially
        foreach (char letter in textToShow.ToCharArray())
        {
            textComponent.text += letter; // Add one letter at a time
            yield return new WaitForSeconds(typingSpeed); // Wait before typing the next letter
        }

        // --- Part 2: Hold the text on screen ---
        yield return new WaitForSeconds(holdDuration);

        // --- Part 3: Hide the card ---
        gameObject.SetActive(false);
    }
}