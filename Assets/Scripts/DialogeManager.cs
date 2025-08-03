using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

// DialogueLine class does not need any changes
[System.Serializable]
public class DialogueLine
{
    [TextArea(3, 10)]
    public string sentence;
    public Sprite background;
    public AudioClip voiceLine;
}

public class DialogeManager : MonoBehaviour
{
    // ... all variables from before ...
    [Header("UI Elements")]
    public Image backgroundImage;
    public TextMeshProUGUI dialogueText;
    public Button nextButton;
    public ImageZoomEffect zoomEffect;

    [Header("Dialogue Content")]
    public DialogueLine[] dialogueLines;
    public string nextSceneName;

    private int currentIndex = 0;
    private Coroutine buttonVisibilityCoroutine;

    // --- ADDED: To remember the last effect we played ---
    private ImageEffectType lastEffect = (ImageEffectType)(-1); // Start with an invalid value

    // ... Start() method is unchanged ...
    void Start()
    {
        AudioManager.Instance.StopAll();
        nextButton.onClick.AddListener(DisplayNextSentence);
        if (zoomEffect == null) { Debug.LogWarning("ImageZoomEffect script is not assigned."); }
        ShowDialogue(0);
    }

    void ShowDialogue(int index)
    {
        dialogueText.text = dialogueLines[index].sentence;
        backgroundImage.sprite = dialogueLines[index].background;
        AudioClip currentClip = dialogueLines[index].voiceLine;

        if (AudioManager.Instance != null && currentClip != null)
        {
            AudioManager.Instance.PlaySound(currentClip);
        }

        // --- MODIFIED: This section now ensures the random effect is never a repeat ---
        if (zoomEffect != null)
        {
            var allEffects = System.Enum.GetValues(typeof(ImageEffectType));
            ImageEffectType randomEffect;

            // Keep picking a random effect until it's different from the last one
            do
            {
                randomEffect = (ImageEffectType)allEffects.GetValue(Random.Range(0, allEffects.Length));
            } while (allEffects.Length > 1 && randomEffect == lastEffect);

            lastEffect = randomEffect; // Remember this effect for the next time
            
            zoomEffect.StartEffect(randomEffect);
        }

        if (buttonVisibilityCoroutine != null)
        {
            StopCoroutine(buttonVisibilityCoroutine);
        }
        buttonVisibilityCoroutine = StartCoroutine(WaitForAudioAndShowButton(currentClip));
    }

    // ... DisplayNextSentence() and WaitForAudioAndShowButton() are unchanged ...
    public void DisplayNextSentence()
    {
        if (AudioManager.Instance != null) { AudioManager.Instance.StopSound(); }
        currentIndex++;
        if (currentIndex < dialogueLines.Length) { ShowDialogue(currentIndex); }
        else { SceneManager.LoadScene(nextSceneName); }
    }

    private IEnumerator WaitForAudioAndShowButton(AudioClip clip)
    {
        nextButton.gameObject.SetActive(false);
        if (clip != null) { yield return new WaitForSeconds(clip.length); }
        nextButton.gameObject.SetActive(true);
    }
}