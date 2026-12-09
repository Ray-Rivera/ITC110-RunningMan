
using UnityEngine;
using TMPro;

public class ScoreCounter : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI HighScore;

    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI coinText;

    public int numberOfCoins = 0;
    public float pointsPerSecond = 100f;

    private float currentScore = 0f;
    private float timeSurvived = 0f;
    private bool playerAlive = true;

    private void Start()
    {
        UpdateHighScoreText();
    }

    void Update()
    {
        if (playerAlive)
        {
            // Count survival time
            timeSurvived += Time.deltaTime;

            // Count actual score
            currentScore += pointsPerSecond * Time.deltaTime;

            if (scoreText != null)
            {
                scoreText.text = "Score: " +
                    Mathf.FloorToInt(currentScore);
            }

            CheckHighScore();
        }
    }

    public void StopScoring()
    {
        playerAlive = false;

        // Save actual game results
        PlayerPrefs.SetInt("FinalScore",
            Mathf.FloorToInt(currentScore));

        PlayerPrefs.SetInt("CoinsCollected",
            numberOfCoins);

        PlayerPrefs.SetFloat("TimeSurvived",
            timeSurvived);

        CheckHighScore();

        PlayerPrefs.Save();
    }

    void CheckHighScore()
    {
        int score = Mathf.FloorToInt(currentScore);

        if (score > PlayerPrefs.GetInt("HighScore", 0))
        {
            PlayerPrefs.SetInt("HighScore", score);

            UpdateHighScoreText();
        }
    }

    void UpdateHighScoreText()
    {
        if (HighScore != null)
        {
            HighScore.text = "HighScore: " +
                PlayerPrefs.GetInt("HighScore", 0);
        }
    }
}
