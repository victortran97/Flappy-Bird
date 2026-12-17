using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    public float flapForce = 5f;     
    public float tiltSpeed = 5f;

    public float yBound = -10f;
    private Rigidbody2D rb;
    private float defaultGravity;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        // Temporary store the original value of Gravity Scale at Menu screen
        defaultGravity = rb.gravityScale;
        rb.gravityScale = 0f;
        Debug.Log(defaultGravity);
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        //If the game hasn't started yet
        if (!GameManager.isGameStarted)
        {
            if (Keyboard.current.spaceKey.wasPressedThisFrame ||
                Mouse.current.leftButton.wasPressedThisFrame)
            {
                GameManager.isGameStarted = true;
                rb.gravityScale = defaultGravity;
                Debug.Log(defaultGravity);
            }

            return;
        }
        if (GameManager.isGameOver) return;

        if (transform.position.y < yBound)
        {
            AudioManager.Instance.PlaySound(AudioManager.Instance.fallSound);
            Debug.Log("GAME OVER: MinY");
            GameOver();
            return;
        }

        // Bấm Space hoặc click chuột trái để bay lên
        if (Keyboard.current.spaceKey.wasPressedThisFrame ||
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            // Gán thẳng vận tốc để lần nào bay cũng cao như nhau
            rb.linearVelocity = new Vector2(0f, flapForce);

            AudioManager.Instance.PlaySound(AudioManager.Instance.flapSound);
        }

        // Nghiêng đầu chim lên khi bay, chúi xuống khi rơi
        float angle = Mathf.Clamp(rb.linearVelocity.y * tiltSpeed, -90f, 30f);
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Pipe"))
        {
            AudioManager.Instance.PlaySound(AudioManager.Instance.hitSound);
            Debug.Log("GAME OVER: PIPE");
            GameOver();
        }
    }

    void GameOver()
    {
        GetComponent<Collider2D>().enabled = false;
        GameManager.isGameOver = true;
    }
}