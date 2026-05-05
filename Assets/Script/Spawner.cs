using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject cubePrefab; 
    public int totalCubes = 10;   
    public Vector2 spawnRange = new Vector2(15, 15);

    void Start()
    {
        for (int i = 0; i < totalCubes; i++)
        {
            Vector3 randomPos = new Vector3(
                Random.Range(-spawnRange.x, spawnRange.x),
                1, // Tinggi agar pas di atas Plane
                Random.Range(-spawnRange.y, spawnRange.y)
            );

            Instantiate(cubePrefab, randomPos, Quaternion.identity);
        }
    }
}