using UnityEngine;
using TMPro;

public class FinalScoreDisplay : MonoBehaviour
{

    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI highScoreText;
    void Start()
    {
        // Get both scores
        int finalScore = PlayerPrefs.GetInt("FinalScore", 0);
        int highScore = PlayerPrefs.GetInt("HighScore", 0);

        // Update the UI
        finalScoreText.text = "Score: " + finalScore.ToString();
        highScoreText.text = "High Score: " + highScore.ToString();

        // "New Record!" message if new high score
        if (finalScore >= highScore && finalScore > 0)
        {
            highScoreText.text = "New Best: " + finalScore.ToString();
        }
    }
}