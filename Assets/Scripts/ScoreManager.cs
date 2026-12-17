using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static int score = 0;
    public static ScoreManager Instance;

    public TMP_Text scoreText;

    void Awake()
    {
        Instance = this;
        ResetScore();
    }

    void Update()
    {
        scoreText.gameObject.SetActive(GameManager.isGameStarted);
    }

    public static void AddScore(int amount)
    {
        score += amount;
        Instance.UpdateScoreText();
    }

    public static void ResetScore()
    {
        score = 0;

        if (Instance != null)
        {
            Instance.UpdateScoreText();
        }
    }

    void UpdateScoreText()
    {
        scoreText.text = score.ToString();
    }
}