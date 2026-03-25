using TMPro;
using UnityEngine;

public class GameplayUI : MonoBehaviour
{
    public static GameplayUI GameplayUIInstance;
    public TMP_Text scoreText;

    private void Awake()
    {
        GameplayUIInstance = this;
    }

    public void UpdateScoreText()
    {
        scoreText.text = ScoreManager.ScoreManagerInstance.currentScore.ToString();
    }
}
