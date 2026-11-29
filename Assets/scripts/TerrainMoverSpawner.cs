using System.Collections.Generic;
using UnityEngine;

public class TerrainMoverSpawner : MonoBehaviour
{
    [SerializeField] private TerrainGenerator terrain;
    [SerializeField] private GameObject prefab;
    [SerializeField] private float cellSize = 8f;
    [SerializeField] private float density = 0.5f;
    [SerializeField] private float spawnAheadDistance = 26f;
    [SerializeField] private float despawnBehindDistance = 26f;
    [SerializeField] private float heightAbove = 0.5f;
    [SerializeField] private int seed = 54321;
    [SerializeField] private int sortingOrder = 0;

    private readonly HashSet<int> spawnedCells = new HashSet<int>();
    private Transform follow;

    private void Awake()
    {
        WheelSpinner car = FindAnyObjectByType<WheelSpinner>();
        follow = car.transform;
    }

    private void Update()
    {
        float center = follow.position.x;
        float step = Mathf.Max(cellSize, 0.5f);

        int first = Mathf.FloorToInt((center - despawnBehindDistance) / step);
        int last = Mathf.FloorToInt((center + spawnAheadDistance) / step);

        for (int i = first; i <= last; i++)
        {
            if (spawnedCells.Add(i))
                SpawnCell(i, step);
        }
    }

    private void SpawnCell(int cell, float step)
    {
        if (Hash(cell, 0) >= density)
            return;

        float x = (cell + Hash(cell, 1)) * step;
        float y = terrain.HeightAt(x) + heightAbove;

        GameObject go = Instantiate(prefab, new Vector3(x, y, 0f), Quaternion.identity, transform);
        go.GetComponent<SpriteRenderer>().sortingOrder = sortingOrder;
        go.GetComponent<TerrainMover>().Init(terrain, follow, despawnBehindDistance);
    }

    private float Hash(int cell, int salt)
    {
        unchecked
        {
            int n = cell * 374761393 + salt * 668265263 + seed * 1442695041;
            n = (n ^ (n >> 13)) * 1274126177;
            return (n & 0x7fffffff) / (float)0x7fffffff;
        }
    }
}
