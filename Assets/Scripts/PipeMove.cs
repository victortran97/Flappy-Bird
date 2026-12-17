using UnityEngine;

public class PipeMove : MonoBehaviour
{
    public float moveSpeed = 3f;
    private float xBound = -30f;

    void Update()
    {
        if (GameManager.isGameOver) return;

        transform.Translate(Vector2.left * moveSpeed * Time.deltaTime);

        if (transform.position.x < xBound)
        {
            Destroy(gameObject);
        }
    }
}