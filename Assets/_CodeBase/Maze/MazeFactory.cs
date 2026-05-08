using System.Collections.Generic;
using UnityEngine;

public class MazeFactory : MonoBehaviour
{
    [Header("Maze Settings")]
    public int width = 31;
    public int height = 31;
    const float cellSize = 4.8f;
    public int seed = 0;

    [Header("Spawn Rules")]
    public List<MazeSpawnRule> spawnRules = new List<MazeSpawnRule>();

    [Header("Layer Offsets")]
    public float pathYOffset = 0f;
    public float itemYOffset = 0.5f;
    public float wallYOffset = 0f;

    private MazeGenerator generator;
    private int[,] currentMaze;

    enum CellShape
    {
        DeadEnd,
        Corridor,
        Corner,
        TJunction,
        Crossroad
    }

    public static GameObject InstantiatePrefab(string path, Vector3 at, Quaternion rotation = default)
    {
        var prefab = Resources.Load<GameObject>(path);
        if (prefab == null)
        {
            Debug.LogError($"Prefab not found at path: {path}");
            return null;
        }
        return Object.Instantiate(prefab, at, rotation);
    }

    public void CreateMaze(int height, int width)
    {
        this.height = height;
        this.width = width;

        if (spawnRules.Count == 0)
            CreateDefaultSpawnRules();

        generator = new MazeGenerator(seed);
        currentMaze = generator.GenerateMazeWithDetails(height, width, spawnRules);

        InstantiateMazeObjects();
    }

    private void CreateDefaultSpawnRules()
    {
        spawnRules = new List<MazeSpawnRule>
        {
            new MazeSpawnRule { itemType = MazeGenerator.CellType.Start, spawnChance = 1f },
            new MazeSpawnRule { itemType = MazeGenerator.CellType.End, spawnChance = 1f },
            new MazeSpawnRule { itemType = MazeGenerator.CellType.Treasure, spawnChance = 0.15f },
            new MazeSpawnRule { itemType = MazeGenerator.CellType.Enemy, spawnChance = 0.1f },
            new MazeSpawnRule { itemType = MazeGenerator.CellType.Trap, spawnChance = 0.08f },
            new MazeSpawnRule { itemType = MazeGenerator.CellType.Decoration, spawnChance = 0.05f }
        };
    }

    private void InstantiateMazeObjects()
    {
        GameObject mazeParent = new GameObject("Generated Maze");
        GameObject wallsParent = new GameObject("Walls");
        GameObject pathsParent = new GameObject("Paths");
        GameObject itemsParent = new GameObject("Items");

        wallsParent.transform.parent = mazeParent.transform;
        pathsParent.transform.parent = mazeParent.transform;
        itemsParent.transform.parent = mazeParent.transform;

        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                Vector3 cellCenter = new Vector3(
                    j * cellSize - (width * cellSize) / 2 + cellSize / 2,
                    0,
                    i * cellSize - (height * cellSize) / 2 + cellSize / 2
                );

                int cellType = currentMaze[i, j];

                // PATH
                if (cellType != 1)
                {
                    var path = InstantiatePrefab(Constants.pathPrefab, new Vector3(cellCenter.x, pathYOffset, cellCenter.z));
                    if (path) path.transform.parent = pathsParent.transform;
                }

                // WALLS
                if (cellType == 1)
                {
                    TrySpawnWall(i, j, cellCenter, Vector3.forward, 180, wallsParent);
                    TrySpawnWall(i, j, cellCenter, Vector3.back, 0, wallsParent);
                    TrySpawnWall(i, j, cellCenter, Vector3.right, 90, wallsParent);
                    TrySpawnWall(i, j, cellCenter, Vector3.left, -90, wallsParent);
                }

                // ITEMS
                if (cellType >= 2)
                {
                    SpawnItem(i, j, cellType, cellCenter, itemsParent);
                }
            }
        }
    }

    private void TrySpawnWall(int i, int j, Vector3 center, Vector3 dir, float rotY, GameObject parent)
    {
        int ni = i + (int)dir.z;
        int nj = j + (int)dir.x;

        if (ni < 0 || nj < 0 || ni >= height || nj >= width || currentMaze[ni, nj] != 1)
        {
            Vector3 pos = center + dir * (cellSize / 2);
            pos.y = wallYOffset;

            var wall = InstantiatePrefab(Constants.wallPrefab, pos, Quaternion.Euler(0, rotY, 0));
            if (wall) wall.transform.parent = parent.transform;
        }
    }

    private CellShape GetCellShape(int i, int j, out bool n, out bool s, out bool e, out bool w)
    {
        n = !IsWall(i + 1, j);
        s = !IsWall(i - 1, j);
        e = !IsWall(i, j + 1);
        w = !IsWall(i, j - 1);

        int count = (n ? 1 : 0) + (s ? 1 : 0) + (e ? 1 : 0) + (w ? 1 : 0);

        if (count == 1) return CellShape.DeadEnd;
        if (count == 2)
        {
            if ((n && s) || (e && w)) return CellShape.Corridor;
            return CellShape.Corner;
        }
        if (count == 3) return CellShape.TJunction;

        return CellShape.Crossroad;
    }

    private void SpawnItem(int i, int j, int cellType, Vector3 center, GameObject parent)
    {
        Vector3 pos = center;
        pos.y = itemYOffset;

        CellShape shape = GetCellShape(i, j, out bool n, out bool s, out bool e, out bool w);
        Quaternion rot = Quaternion.identity;

        switch (shape)
        {
            case CellShape.DeadEnd:
                if (n) rot = Quaternion.Euler(0, 0, 0);
                else if (s) rot = Quaternion.Euler(0, 180, 0);
                else if (e) rot = Quaternion.Euler(0, -90, 0);
                else if (w) rot = Quaternion.Euler(0, 90, 0);
                break;

            case CellShape.Corridor:
                rot = (n && s) ? Quaternion.identity : Quaternion.Euler(0, 90, 0);
                break;

            case CellShape.Corner:
                if (n && e) rot = Quaternion.Euler(0, -45, 0);
                else if (e && s) rot = Quaternion.Euler(0, -135, 0);
                else if (s && w) rot = Quaternion.Euler(0, 135, 0);
                else if (w && n) rot = Quaternion.Euler(0, 45, 0);
                break;

            case CellShape.TJunction:
                if (!n) rot = Quaternion.Euler(0, 180, 0);
                else if (!s) rot = Quaternion.Euler(0, 0, 0);
                else if (!e) rot = Quaternion.Euler(0, 90, 0);
                else if (!w) rot = Quaternion.Euler(0, -90, 0);
                break;

            case CellShape.Crossroad:
                rot = Quaternion.identity;
                break;
        }

        GameObject obj = null;

        switch (cellType)
        {
            case 2: obj = InstantiatePrefab(Constants.spawnPointPrefab, pos, rot); break;
            case 3: obj = InstantiatePrefab(Constants.endPointPrefab, pos, rot); break;
            case 4: obj = InstantiatePrefab(Constants.treasurePrefab, pos, rot); break;
            case 5: obj = InstantiatePrefab(Constants.enemyPrefab, pos, rot); break;

            case 6: // Trap
                Quaternion trapRot = rot;

                if (shape == CellShape.Corridor)
                    trapRot *= Quaternion.Euler(0, 180, 0);

                obj = InstantiatePrefab(Constants.trapPrefab, pos, trapRot);
                break;

            case 7: obj = InstantiatePrefab(Constants.decorationPrefab, pos, rot); break;
        }

        if (obj)
            obj.transform.parent = parent.transform;
    }

    private bool IsWall(int i, int j)
    {
        if (i < 0 || j < 0 || i >= height || j >= width)
            return false;

        return currentMaze[i, j] == 1;
    }

    public void ClearMaze()
    {
        var maze = GameObject.Find("Generated Maze");
        if (maze) Destroy(maze);
    }

    public void RegenerateMaze()
    {
        ClearMaze();
        CreateMaze(height, width);
    }
}