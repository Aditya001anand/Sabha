using UnityEngine;
using System.Collections;

// --- MODIFIED: Simplified the list of effects ---
public enum ImageEffectType
{
    ZoomIn,
    ZoomOut,
    PanRight,
    PanLeft
}

public class ImageZoomEffect : MonoBehaviour
{
    [Header("Effect Settings")]
    public float duration = 10f;
    public float zoomScale = 1.2f;

    private RectTransform rectTransform;
    private Coroutine currentEffectCoroutine;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    public void StartEffect(ImageEffectType effectType)
    {
        if (currentEffectCoroutine != null)
        {
            StopCoroutine(currentEffectCoroutine);
        }

        switch (effectType)
        {
            case ImageEffectType.ZoomIn:
                currentEffectCoroutine = StartCoroutine(Zoom(1f, zoomScale));
                break;
            case ImageEffectType.ZoomOut:
                currentEffectCoroutine = StartCoroutine(Zoom(zoomScale, 1f));
                break;
            case ImageEffectType.PanRight:
                currentEffectCoroutine = StartCoroutine(Pan(true)); // Pass 'true' for right
                break;
            case ImageEffectType.PanLeft:
                currentEffectCoroutine = StartCoroutine(Pan(false)); // Pass 'false' for left
                break;
        }
    }

    private IEnumerator Zoom(float start, float end)
    {
        rectTransform.anchoredPosition = Vector2.zero;
        transform.localRotation = Quaternion.identity;
        float elapsedTime = 0f;
        Vector3 startScale = new Vector3(start, start, 1f);
        Vector3 endScale = new Vector3(end, end, 1f);

        while (elapsedTime < duration)
        {
            transform.localScale = Vector3.Lerp(startScale, endScale, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        transform.localScale = endScale;
    }

    private IEnumerator Pan(bool panRight)
    {
        transform.localScale = Vector3.one;
        transform.localRotation = Quaternion.identity;
        float imageWidth = rectTransform.rect.width;
        float panDistance = (imageWidth * transform.localScale.x - Screen.width) / 2;

        if (panDistance <= 0) { yield break; }
        
        float elapsedTime = 0f;
        Vector2 startPos = panRight ? new Vector2(-panDistance, 0) : new Vector2(panDistance, 0);
        Vector2 endPos = panRight ? new Vector2(panDistance, 0) : new Vector2(-panDistance, 0);

        while (elapsedTime < duration)
        {
            rectTransform.anchoredPosition = Vector2.Lerp(startPos, endPos, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        rectTransform.anchoredPosition = endPos;
    }
}