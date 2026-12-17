using UnityEngine;

public class BackgroundScroller : MonoBehaviour
{
    public float moveSpeed = 2f;
    private Vector2 startPos;
    private float repeatWidth;


    private void Start()
    {
        startPos = transform.position;
        repeatWidth = GetComponent<BoxCollider>().size.x/2;
        Debug.Log(repeatWidth);
        Debug.Log(startPos.x);
    }
    void Update()
    {
        if (GameManager.isGameOver) return;

        transform.Translate(Vector2.left * moveSpeed * Time.deltaTime);


        if (transform.position.x < startPos.x - repeatWidth)
        {
            //transform.position += Vector3.right * backgroundWidth * 2f;
            transform.position = startPos;
        }
    }
}


