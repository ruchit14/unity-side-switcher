using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public int currentScore;
    public int highScore;
    public int inGameCurrency;

    public static ScoreManager ScoreManagerInstance;

    private void Start()
    {
        ScoreManagerInstance = this;

        highScore = SaveAndLoadData.saveData.highScore;
    }

    public void UpdateHighScore()
    {
        if (currentScore > highScore)
        {
            highScore = currentScore;
            SaveAndLoadData.saveData.highScore = highScore;
        }
    }

    public void UpdateScore()
    {
        currentScore++;
        GameplayUI.GameplayUIInstance.UpdateScoreText();
    }
}



