using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    // This static variable will hold the score between scenes
    public static int finalScore;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
}