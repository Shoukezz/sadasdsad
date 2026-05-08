using System;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class MazeSpawnRule
{
    public MazeGenerator.CellType itemType;
    [Range(0f, 1f)] public float spawnChance = 0.3f;
    public int minDistanceFromStart = 3;
    public bool spawnOnlyOnDeadEnds = false;
    public bool spawnOnlyOnMainPaths = false;
}

public class MazeGenerator
{
    public enum CellType
    {
        Wall = 1,
        Path = 0,
        Start = 2,
        End = 3,
        Treasure = 4,
        Enemy = 5,
        Trap = 6,
        Decoration = 7
    }

    public int[,] Maze { get; private set; }
    public Vector2Int StartPosition { get; private set; }
    public Vector2Int EndPosition { get; private set; }
    public List<Vector2Int> DeadEnds { get; private set; }
    public List<Vector2Int> PathCells { get; private set; }
    public List<Vector2Int> AllPathCells { get; private set; }

    private int mazeHeight, mazeWidth;
    private System.Random random;

    public MazeGenerator(int seed = 0)
    {
        random = seed == 0 ? new System.Random() : new System.Random(seed);
        DeadEnds = new List<Vector2Int>();
        PathCells = new List<Vector2Int>();
        AllPathCells = new List<Vector2Int>();
    }

    public int[,] GenerateMazeWithDetails(int height, int width, List<MazeSpawnRule> spawnRules = null)
    {
        mazeHeight = height;
        mazeWidth = width;

        GenerateMaze(height, width);

        AnalyzeMazeStructure();

        AddStartAndEnd();

        if (spawnRules != null && spawnRules.Count > 0)
        {
            ApplySpawnRules(spawnRules);
        }

        return Maze;
    }

    public int[,] GenerateMaze(int height, int width)
    {
        mazeHeight = height;
        mazeWidth = width;
        Maze = new int[height, width];
        PathCells.Clear();
        DeadEnds.Clear();
        AllPathCells.Clear();

        // Initialize with walls
        for (int i = 0; i < height; i++)
            for (int j = 0; j < width; j++)
                Maze[i, j] = (int)CellType.Wall;

        int r = random.Next(1, height - 1);
        while (r % 2 == 0) r = random.Next(1, height - 1);

        int c = random.Next(1, width - 1);
        while (c % 2 == 0) c = random.Next(1, width - 1);

        // Starting cell
        Maze[r, c] = (int)CellType.Path;
        PathCells.Add(new Vector2Int(r, c));
        AllPathCells.Add(new Vector2Int(r, c));

        Recursion(r, c);

        return Maze;
    }

    private void Recursion(int r, int c)
    {
        int[] directions = new int[] { 1, 2, 3, 4 };
        Shuffle(directions);

        for (int i = 0; i < directions.Length; i++)
        {
            switch (directions[i])
            {
                case 1: // Up
                    if (r - 2 <= 0) continue;
                    if (Maze[r - 2, c] == (int)CellType.Wall)
                    {
                        Maze[r - 2, c] = (int)CellType.Path;
                        Maze[r - 1, c] = (int)CellType.Path;
                        PathCells.Add(new Vector2Int(r - 2, c));
                        PathCells.Add(new Vector2Int(r - 1, c));
                        AllPathCells.Add(new Vector2Int(r - 2, c));
                        AllPathCells.Add(new Vector2Int(r - 1, c));
                        Recursion(r - 2, c);
                    }
                    break;
                case 2: // Right
                    if (c + 2 >= mazeWidth - 1) continue;
                    if (Maze[r, c + 2] == (int)CellType.Wall)
                    {
                        Maze[r, c + 2] = (int)CellType.Path;
                        Maze[r, c + 1] = (int)CellType.Path;
                        PathCells.Add(new Vector2Int(r, c + 2));
                        PathCells.Add(new Vector2Int(r, c + 1));
                        AllPathCells.Add(new Vector2Int(r, c + 2));
                        AllPathCells.Add(new Vector2Int(r, c + 1));
                        Recursion(r, c + 2);
                    }
                    break;
                case 3: // Down
                    if (r + 2 >= mazeHeight - 1) continue;
                    if (Maze[r + 2, c] == (int)CellType.Wall)
                    {
                        Maze[r + 2, c] = (int)CellType.Path;
                        Maze[r + 1, c] = (int)CellType.Path;
                        PathCells.Add(new Vector2Int(r + 2, c));
                        PathCells.Add(new Vector2Int(r + 1, c));
                        AllPathCells.Add(new Vector2Int(r + 2, c));
                        AllPathCells.Add(new Vector2Int(r + 1, c));
                        Recursion(r + 2, c);
                    }
                    break;
                case 4: // Left
                    if (c - 2 <= 0) continue;
                    if (Maze[r, c - 2] == (int)CellType.Wall)
                    {
                        Maze[r, c - 2] = (int)CellType.Path;
                        Maze[r, c - 1] = (int)CellType.Path;
                        PathCells.Add(new Vector2Int(r, c - 2));
                        PathCells.Add(new Vector2Int(r, c - 1));
                        AllPathCells.Add(new Vector2Int(r, c - 2));
                        AllPathCells.Add(new Vector2Int(r, c - 1));
                        Recursion(r, c - 2);
                    }
                    break;
            }
        }
    }

    private void AnalyzeMazeStructure()
    {
        DeadEnds.Clear();

        foreach (var cell in AllPathCells)
        {
            int passageCount = 0;
            int x = cell.x;
            int y = cell.y;

            if (x > 0 && Maze[x - 1, y] != (int)CellType.Wall) passageCount++;
            if (x < mazeHeight - 1 && Maze[x + 1, y] != (int)CellType.Wall) passageCount++;
            if (y > 0 && Maze[x, y - 1] != (int)CellType.Wall) passageCount++;
            if (y < mazeWidth - 1 && Maze[x, y + 1] != (int)CellType.Wall) passageCount++;

            if (passageCount == 1)
            {
                DeadEnds.Add(cell);
            }
        }

        Debug.Log($"Found {DeadEnds.Count} dead ends and {AllPathCells.Count} path cells");
    }

    private void AddStartAndEnd()
    {
        if (AllPathCells.Count < 2) return;

        if (DeadEnds.Count > 0)
        {
            StartPosition = DeadEnds[random.Next(DeadEnds.Count)];
            DeadEnds.Remove(StartPosition);
        }
        else
        {
            StartPosition = AllPathCells[random.Next(AllPathCells.Count)];
        }

        int originalCellType = Maze[StartPosition.x, StartPosition.y];
        Maze[StartPosition.x, StartPosition.y] = (int)CellType.Start;

        Vector2Int farthestCell = StartPosition;
        int maxDistance = 0;

        foreach (var cell in AllPathCells)
        {
            if (cell == StartPosition) continue;

            int distance = Mathf.Abs(cell.x - StartPosition.x) +
                          Mathf.Abs(cell.y - StartPosition.y);

            if (distance > maxDistance)
            {
                maxDistance = distance;
                farthestCell = cell;
            }
        }

        EndPosition = farthestCell;
        Maze[EndPosition.x, EndPosition.y] = (int)CellType.End;

        Debug.Log($"Start at: {StartPosition}, End at: {EndPosition}, Distance: {maxDistance}");
    }

    private void ApplySpawnRules(List<MazeSpawnRule> spawnRules)
    {
        HashSet<Vector2Int> usedCells = new HashSet<Vector2Int>();
        int minDecorationSpacing = 2;

        usedCells.Add(StartPosition);
        usedCells.Add(EndPosition);

        foreach (var rule in spawnRules)
        {
            if (rule.itemType == CellType.Start || rule.itemType == CellType.End)
            {
                if (rule.itemType == CellType.Start)
                {
                    Maze[StartPosition.x, StartPosition.y] = (int)CellType.Start;
                }
                else if (rule.itemType == CellType.End)
                {
                    Maze[EndPosition.x, EndPosition.y] = (int)CellType.End;
                }
            }
        }

        foreach (var rule in spawnRules)
        {
            if (rule.itemType == CellType.Start || rule.itemType == CellType.End)
                continue;

            List<Vector2Int> availableCells = new List<Vector2Int>();

            foreach (var cell in AllPathCells)
            {
                if (usedCells.Contains(cell)) continue;

                if (cell == StartPosition || cell == EndPosition) continue;

                int distanceFromStart = Mathf.Abs(cell.x - StartPosition.x) +
                                       Mathf.Abs(cell.y - StartPosition.y);
                if (distanceFromStart < rule.minDistanceFromStart) continue;

                if (rule.spawnOnlyOnDeadEnds && !DeadEnds.Contains(cell)) continue;

                if (rule.spawnOnlyOnMainPaths)
                {
                    int neighbors = 0;
                    if (cell.x > 0 && Maze[cell.x - 1, cell.y] != (int)CellType.Wall) neighbors++;
                    if (cell.x < mazeHeight - 1 && Maze[cell.x + 1, cell.y] != (int)CellType.Wall) neighbors++;
                    if (cell.y > 0 && Maze[cell.x, cell.y - 1] != (int)CellType.Wall) neighbors++;
                    if (cell.y < mazeWidth - 1 && Maze[cell.x, cell.y + 1] != (int)CellType.Wall) neighbors++;

                    if (neighbors < 3) continue;
                }

                availableCells.Add(cell);
            }

            foreach (var cell in availableCells)
            {
                if (random.NextDouble() < rule.spawnChance)
                {
                    Maze[cell.x, cell.y] = (int)rule.itemType;
                    usedCells.Add(cell);

                    if (rule.itemType == CellType.Decoration)
                    {
                        for (int dx = -minDecorationSpacing; dx <= minDecorationSpacing; dx++)
                        {
                            for (int dy = -minDecorationSpacing; dy <= minDecorationSpacing; dy++)
                            {
                                int nx = cell.x + dx;
                                int ny = cell.y + dy;
                                if (nx >= 0 && nx < mazeHeight && ny >= 0 && ny < mazeWidth)
                                {
                                    usedCells.Add(new Vector2Int(nx, ny));
                                }
                            }
                        }
                    }
                }
            }
        }
    }

    public List<Vector2Int> GetCellsOfType(CellType type)
    {
        List<Vector2Int> cells = new List<Vector2Int>();

        for (int i = 0; i < mazeHeight; i++)
        {
            for (int j = 0; j < mazeWidth; j++)
            {
                if (Maze[i, j] == (int)type)
                {
                    cells.Add(new Vector2Int(i, j));
                }
            }
        }

        return cells;
    }

    private void Shuffle<T>(T[] array)
    {
        for (int i = array.Length; i > 1; i--)
        {
            int j = random.Next(i);
            T tmp = array[j];
            array[j] = array[i - 1];
            array[i - 1] = tmp;
        }
    }
}