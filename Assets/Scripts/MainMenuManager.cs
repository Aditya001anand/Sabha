using UnityEngine;
using UnityEngine.SceneManagement; // Required for loading scenes

public class MainMenuManager : MonoBehaviour
{
    // This function will be called by your "Start Game" button.
    public void StartGame()
    {
        // Loads the scene with the name "Home".
        // Make sure your scene is added to the Build Settings!
        SceneManager.LoadScene("Home");
    }

    // This function will be called by your "Exit Game" button.
    public void ExitGame()
    {
        // A log to show the button was pressed, useful for testing in the Editor.
        Debug.Log("Quitting game...");

        // This command closes the application.
        Application.Quit();
    }
    public void opencredits()
    {
        SceneManager.LoadScene("Credits");
    }
    public void OpenMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
      public void OpenArcade()
    {
      SceneManager.LoadScene("Arcade");
    }    
}