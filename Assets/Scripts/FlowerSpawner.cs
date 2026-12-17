
using UnityEngine;

public class FlowerSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject flowerPrefab;
    public BoxCollider2D spawnArea;

    public float spawnInterval = 3f;
    public int maxFlowers = 10;

    private float spawnTimer = 0f;
    private int flowersSpawned = 0;

    private void Update()
    {
        if (flowersSpawned >= maxFlowers)
            return;

        spawnTimer += Time.deltaTime;

        if (spawnTimer >= spawnInterval)
        {
            SpawnFlower();
            spawnTimer = 0f;
        }
    }

    private void SpawnFlower()
    {
        Bounds bounds = spawnArea.bounds;

        float randomX = Random.Range(
            bounds.min.x, bounds.max.x);

        float randomY = Random.Range(
            bounds.min.y, bounds.max.y);

        Vector3 spawnPosition = new Vector3(
            randomX, randomY, 0f);

        Instantiate(
            flowerPrefab,
            spawnPosition,
            Quaternion.identity
        );

        flowersSpawned++;
    }
}
