using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadSceneAsync(1);
    }

    public void Menu()
    {
        SceneManager.LoadSceneAsync(0);
    }

    // Close game
    public void QuitGame()
    {
        Application.Quit();
    }

    void Start()
    {
        // Check if the current scene's build index is 0 (Main Menu) since game over also uses this script
        if (SceneManager.GetActiveScene().buildIndex == 0)
        {
            // Stops music from the game over screen
            GameObject gameplayMusic = GameObject.Find("Background_Music");

            if (gameplayMusic != null)
            {
                Destroy(gameplayMusic); // Kill the gameplay music so the menu music can play
            }
        }
    }


    // Reset High Score and Skins
    public void ResetHighScore()
    {
        // Sets the high score back to 0
        PlayerPrefs.SetInt("HighScore", 0);

        // Also reset the selected skin to default so the player doesn't 
        //PlayerPrefs.SetInt("SelectedSkin", 0);

        PlayerPrefs.Save();

        // Optional: Reload the scene to update the UI buttons immediately
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
}
