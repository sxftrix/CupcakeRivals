using UnityEngine;

public class CupcakeSpawner : MonoBehaviour
{
    public GameObject cupcakePrefab;
    public GameObject goldenCupcakePrefab;
    public float spawnInterval = 2f;

    [Range(0f, 1f)]
    public float goldenChance = 0.15f;

    public float minX = -7f;
    public float maxX = 7f;
    public float minZ = -4f;
    public float maxZ = 4f;
    public float spawnHeight = 0.1f;

    private float timer;

    void Update()
    {
        // Don't spawn anything until the player clicks Start
        if (GameManager.instance == null || !GameManager.instance.HasGameStarted)
            return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            SpawnCupcake();
            timer = 0f;
        }
    }

    void SpawnCupcake()
    {
        float x = Random.Range(minX, maxX);
        float z = Random.Range(minZ, maxZ);
        Vector3 spawnPos = new Vector3(x, spawnHeight, z);

        bool spawnGolden = Random.value < goldenChance;

        if (spawnGolden)
            Instantiate(goldenCupcakePrefab, spawnPos, Quaternion.identity);
        else
            Instantiate(cupcakePrefab, spawnPos, Quaternion.identity);
    }
}