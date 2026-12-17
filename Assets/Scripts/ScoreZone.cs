using UnityEngine;

public class ScoreZone : MonoBehaviour
{
    private bool hasScored = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!GameManager.isGameStarted) return;
        if (other.CompareTag("Player") && !hasScored)
        {
            AudioManager.Instance.PlaySound(AudioManager.Instance.scoreSound);
            hasScored = true;
            ScoreManager.AddScore(1);
        }
    }
}