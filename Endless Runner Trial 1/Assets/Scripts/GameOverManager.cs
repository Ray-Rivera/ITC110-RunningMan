
using UnityEngine;
using TMPro;

public class GameOverManager : MonoBehaviour
{
    public TMP_Text yourScoreText;
    public TMP_Text highestScoreText;
    public TMP_Text coinsCollectedText;
    public TMP_Text timeSurvivedText;

    void Start()
    {
        int score = PlayerPrefs.GetInt("FinalScore", 0);
        int highest = PlayerPrefs.GetInt("HighScore", 0);
        int coins = PlayerPrefs.GetInt("CoinsCollected", 0);

        float time = PlayerPrefs.GetFloat("TimeSurvived", 0f);

        int minutes = Mathf.FloorToInt(time / 60);
        int seconds = Mathf.FloorToInt(time % 60);

        if (yourScoreText != null)
            yourScoreText.text = "Your Score: " + score;

        if (highestScoreText != null)
            highestScoreText.text = "Highest Score: " + highest;

        if (coinsCollectedText != null)
            coinsCollectedText.text = "Coins Collected: " + coins;

        if (timeSurvivedText != null)
            timeSurvivedText.text = "Time Survived: " +
                minutes.ToString("00") + ":" +
                seconds.ToString("00");
    }
}
