using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{

    [Header("Audio")]
    public AudioSource sfxSource;
    public AudioClip lifeDownSound;
    //public AudioClip lifeUpSound;


    public static GameManager Instance;

    public TextMeshProUGUI scoreText;
    public GameObject[] lifeIcons;

    public int score = 0; // Default score
    public int lives = 3; // Start at 3 lives
    private int missedNormalCount = 0; // Tracks the 3-miss rule


    void Start()
    {
        UpdateScoreUI(score);
        UpdateLifeUI(lives);
    }
    void Awake()
    {
        Instance = this;
    }

    // Standard Score Addition
    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreUI(score);
    }

    // Handles the "3 Misses" Rule
    public void MissedNormalBubble()
    {
        missedNormalCount++;
        if (missedNormalCount >= 3)
        {
            ChangeLives(-1); // Lose a life
            missedNormalCount = 0; // Reset
        }
    }

    // Handles Life changes (Red bubbles or 3 misses)
    public void ChangeLives(int amount)
    {

        // Play sound effects based on life change
        if (amount < 0 && sfxSource != null && lifeDownSound != null)
        {
            sfxSource.PlayOneShot(lifeDownSound);
        }
        //else if (amount > 0 && sfxSource != null && lifeUpSound != null)
        //{
        //sfxSource.PlayOneShot(lifeUpSound);
        //}

        lives += amount;
        lives = Mathf.Clamp(lives, 0, lifeIcons.Length);
        UpdateLifeUI(lives);

        if (lives <= 0)
        {
            GameOver();
        }
    }


    public void UpdateScoreUI(int currentScore)
    {
        scoreText.text = "Score: " + currentScore;
    }

    public void UpdateLifeUI(int currentLives)
    {
        for (int i = 0; i < lifeIcons.Length; i++)
        {
            lifeIcons[i].SetActive(i < currentLives);
        }
    }


    void GameOver()
    {
        // Get the current High Score from memory (default to 0)
        int currentHighScore = PlayerPrefs.GetInt("HighScore", 0);

        // If the new score is better then save it
        if (score > currentHighScore)
        {
            PlayerPrefs.SetInt("HighScore", score);
        }

        // Save the current score for the Final Score display
        PlayerPrefs.SetInt("FinalScore", score);

        // Save to disk
        PlayerPrefs.Save();

        // Load the Game Over scene by 2 = Game Over Scene
        SceneManager.LoadSceneAsync(2);
    }
}