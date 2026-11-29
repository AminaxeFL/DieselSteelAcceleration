using System;
using System.Collections.Generic;
using UnityEngine;

public class BuildingSpawner : MonoBehaviour
{
    [Serializable]
    public class BuildingLayer
    {
        public string name;
        public Sprite[] sprites = new Sprite[2];
        public float parallaxX = 0.85f;
        public float parallaxY = 0.95f;
        public float baseY = -3f;
        public float cellSize = 6f;
        public float density = 0.65f;
        public float viewRadius = 40f;
        public Vector2 scaleRange = new Vector2(2f, 3.5f);
        public int sortingOrder = -500;
        public Color tint = Color.white;
        public int seedOffset = 100;
    }

    [SerializeField] private BuildingLayer[] layers =
    {
        new BuildingLayer
        {
            name = "Far",
            parallaxX = 0.92f,
            parallaxY = 0.98f,
            baseY = -2.5f,
            cellSize = 5f,
            density = 0.75f,
            viewRadius = 45f,
            scaleRange = new Vector2(1.8f, 2.6f),
            sortingOrder = -530,
            tint = new Color(0.78f, 0.82f, 0.92f, 1f),
            seedOffset = 101
        },
        new BuildingLayer
        {
            name = "Mid",
            parallaxX = 0.84f,
            parallaxY = 0.96f,
            baseY = -3f,
            cellSize = 6f,
            density = 0.65f,
            viewRadius = 45f,
            scaleRange = new Vector2(2.4f, 3.4f),
            sortingOrder = -520,
            tint = new Color(0.88f, 0.9f, 0.96f, 1f),
            seedOffset = 202
        },
        new BuildingLayer
        {
            name = "Near",
            parallaxX = 0.72f,
            parallaxY = 0.92f,
            baseY = -3.5f,
            cellSize = 7f,
            density = 0.55f,
            viewRadius = 45f,
            scaleRange = new Vector2(3f, 4.2f),
            sortingOrder = -510,
            tint = Color.white,
            seedOffset = 303
        }
    };

    [SerializeField] private Material buildingMaterial;
    [SerializeField] private string sortingLayerName = "Default";
    [SerializeField] private int seed = 54321;
    [SerializeField] private bool allowFlipX = true;

    private struct SpawnedBuilding
    {
        public GameObject go;
        public float layerX;
        public float localY;
    }

    private Dictionary<int, List<SpawnedBuilding>>[] layerCells;
    private readonly List<int> staleList = new List<int>();
    private Transform camTransform;

    private void Awake()
    {
        camTransform = Camera.main.transform;
        layerCells = new Dictionary<int, List<SpawnedBuilding>>[layers.Length];

        for (int i = 0; i < layers.Length; i++)
            layerCells[i] = new Dictionary<int, List<SpawnedBuilding>>();
    }

    private void LateUpdate()
    {
        Vector3 camPos = camTransform.position;

        for (int l = 0; l < layers.Length; l++)
            UpdateLayer(l, layers[l], layerCells[l], camPos);
    }

    private void UpdateLayer(int layerIndex, BuildingLayer layer, Dictionary<int, List<SpawnedBuilding>> cells, Vector3 camPos)
    {
        float step = Mathf.Max(layer.cellSize, 0.5f);
        float layerCenter = camPos.x * (1f - layer.parallaxX);

        int first = Mathf.FloorToInt((layerCenter - layer.viewRadius) / step);
        int last = Mathf.FloorToInt((layerCenter + layer.viewRadius) / step);

        for (int c = first; c <= last; c++)
        {
            if (!cells.ContainsKey(c))
                SpawnCell(layerIndex, layer, cells, c, step);
        }

        if (cells.Count > 0)
        {
            staleList.Clear();

            foreach (KeyValuePair<int, List<SpawnedBuilding>> pair in cells)
            {
                if (pair.Key < first - 1 || pair.Key > last + 1)
                    staleList.Add(pair.Key);
            }

            for (int i = 0; i < staleList.Count; i++)
                ClearCell(cells, staleList[i]);
        }

        float camOffsetX = camPos.x * layer.parallaxX;
        float camOffsetY = camPos.y * layer.parallaxY;

        foreach (KeyValuePair<int, List<SpawnedBuilding>> pair in cells)
        {
            List<SpawnedBuilding> list = pair.Value;
            for (int i = 0; i < list.Count; i++)
            {
                SpawnedBuilding b = list[i];
                b.go.transform.position = new Vector3(b.layerX + camOffsetX, b.localY + camOffsetY, 0f);
            }
        }
    }

    private void SpawnCell(int layerIndex, BuildingLayer layer, Dictionary<int, List<SpawnedBuilding>> cells, int cell, float step)
    {
        List<SpawnedBuilding> spawned = new List<SpawnedBuilding>(1);

        if (layer.sprites.Length > 0 && Hash(cell, layerIndex * 10 + 0 + layer.seedOffset) < layer.density)
        {
            float layerX = (cell + Hash(cell, 1 + layer.seedOffset)) * step;
            int spriteIndex = Mathf.FloorToInt(Hash(cell, 2 + layer.seedOffset) * layer.sprites.Length) % layer.sprites.Length;
            Sprite sprite = layer.sprites[spriteIndex];
            float scale = Mathf.Lerp(layer.scaleRange.x, layer.scaleRange.y, Hash(cell, 3 + layer.seedOffset));
            float bottomOffset = -sprite.bounds.min.y * scale;
            float localY = layer.baseY + bottomOffset;

            GameObject go = new GameObject("Building_" + layer.name + "_" + cell);
            go.transform.SetParent(transform, false);
            go.transform.localScale = new Vector3(scale, scale, 1f);

            SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.color = layer.tint;
            renderer.sortingLayerName = sortingLayerName;
            renderer.sortingOrder = layer.sortingOrder;

            if (buildingMaterial)
                renderer.sharedMaterial = buildingMaterial;

            if (allowFlipX && Hash(cell, 4 + layer.seedOffset) < 0.5f)
                renderer.flipX = true;

            spawned.Add(new SpawnedBuilding
            {
                go = go,
                layerX = layerX,
                localY = localY
            });
        }

        cells[cell] = spawned;
    }

    private static void ClearCell(Dictionary<int, List<SpawnedBuilding>> cells, int cell)
    {
        if (!cells.TryGetValue(cell, out List<SpawnedBuilding> spawned))
            return;

        for (int i = 0; i < spawned.Count; i++)
            Destroy(spawned[i].go);

        cells.Remove(cell);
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
