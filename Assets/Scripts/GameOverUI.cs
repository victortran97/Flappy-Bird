using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    [Tooltip("Object cha chứa chữ Game Over và nút Restart. Tự ẩn lúc đầu, hiện lên khi game over.")]
    public GameObject gameOverPanel;

    private bool shown;

    void Start()
    {
        gameOverPanel.SetActive(false);
    }

    void Update()
    {
        if (GameManager.isGameOver && !shown)
        {
            shown = true;
            gameOverPanel.SetActive(true);
        }
    }

    // Gán hàm này vào OnClick của nút Restart
    public void Restart()
    {
        // Reset trạng thái để quay lại màn hình start
        GameManager.isGameOver = false;
        GameManager.isGameStarted = false;

        // Load lại scene hiện tại
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}