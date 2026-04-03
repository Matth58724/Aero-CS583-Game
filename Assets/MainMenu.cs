using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;


public class MainMenu : MonoBehaviour
{

    [Header("Skin Selector")]
    public Image skinPreview; // An Image component in the UI to show the fish
    public Sprite[] skinSprites; // The same list of sprites as the fish
    private int currentSkinIndex = 0;

    [Header("UI References")]
    public TextMeshProUGUI highScoreText; // For high score box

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

        // Load whatever skin they had last time
        currentSkinIndex = PlayerPrefs.GetInt("SelectedSkin", 0);
        UpdatePreview();

        // Update high score when menu launches
        UpdateHighScoreDisplay();
    }
    void UpdateHighScoreDisplay()
    {
        if (highScoreText != null)
        {
            int savedHighScore = PlayerPrefs.GetInt("HighScore", 0);
            highScoreText.text = "Highest Score: " + savedHighScore.ToString();
        }
    }


    // Reset High Score and Skins
    public void ResetHighScore()
    {
        // Sets the high score back to 0
        PlayerPrefs.SetInt("HighScore", 0);
        PlayerPrefs.Save();

        // Immediately apply to text box
        UpdateHighScoreDisplay();

        // Possible future skin unlock system
        // Also reset the selected skin to default so the player doesn't 
        //PlayerPrefs.SetInt("SelectedSkin", 0);

        // Reload the scene to update the UI buttons immediately
        //UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }

    public void NextSkin()
    {
        currentSkinIndex++;
        if (currentSkinIndex >= skinSprites.Length) currentSkinIndex = 0;
        SaveSkin();
    }

    public void PreviousSkin()
    {
        currentSkinIndex--;
        if (currentSkinIndex < 0) currentSkinIndex = skinSprites.Length - 1;
        SaveSkin();
    }

    void SaveSkin()
    {
        PlayerPrefs.SetInt("SelectedSkin", currentSkinIndex);
        PlayerPrefs.Save();
        UpdatePreview();
    }

    void UpdatePreview()
    {
        if (skinPreview != null && skinSprites.Length > 0)
        {
            skinPreview.sprite = skinSprites[currentSkinIndex];
        }
    }
}
