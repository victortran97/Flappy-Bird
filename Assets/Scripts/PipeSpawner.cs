using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    public GameObject pipePrefab;
    public float spawnInterval = 2f;
    public float spawnX = 10f;
    public float minY = 2f;
    public float maxY = 5f;

    void Start()
    {
        InvokeRepeating(nameof(SpawnPipe), 1f, spawnInterval);
    }

    void SpawnPipe()
    {
        if (!GameManager.isGameStarted || GameManager.isGameOver) return;
        

        float randomY = Random.Range(minY, maxY);

        Vector3 spawnPosition = new Vector3(
            spawnX,
            randomY,
            0
        );

        Instantiate(pipePrefab, spawnPosition, Quaternion.identity);
    }
}