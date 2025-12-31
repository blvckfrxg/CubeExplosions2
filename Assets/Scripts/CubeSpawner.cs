using UnityEngine;

public class CubeSpawner : MonoBehaviour
{
    private const float DefaultSpawnHeight = 5f;

    [SerializeField] private Cube cubePrefab;

    public Cube Spawn(Vector3 position)
    {
        return Spawn(position, Quaternion.identity);
    }

    public Cube Spawn(Vector3 position, Quaternion rotation)
    {
        Cube cube = Instantiate(cubePrefab, position, rotation);
        return cube;
    }

    public Cube SpawnInitial()
    {
        Vector3 spawnPosition = new Vector3(0f, DefaultSpawnHeight, 0f);
        return Spawn(spawnPosition);
    }

    public void InitializeCube(Cube cube, float parentSplitChance, float scale)
    {
        if (cube != null)
        {
            cube.Initialize(parentSplitChance, scale);
        }
    }
}
