using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static bool isGameOver = false;
    public static bool isGameStarted = false;
    
    void Awake()
    {
        isGameStarted = false;
        isGameOver = false;
        ScoreManager.ResetScore();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void StartGame()
    {
        isGameStarted = true;
    }
}
