using UnityEngine;

public class PlatformSpawner : MonoBehaviour
{
    public GameObject platformPrefab;
    public float spawnX = 12f;
    public float minY = -2.5f;
    public float maxY = 1.5f;
    public float timeBetweenSpawns = 1.5f;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= timeBetweenSpawns)
        {
            timer = 0f;
            SpawnPlatform();
        }
    }

    void SpawnPlatform()
    {
        float randomY = Random.Range(minY, maxY);
        Instantiate(platformPrefab, new Vector3(spawnX, randomY, 0f), Quaternion.identity);
    }
}