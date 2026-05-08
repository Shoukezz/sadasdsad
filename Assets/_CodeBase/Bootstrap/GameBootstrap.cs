using System.Collections.Generic;
using UnityEngine;

public class GameBootstrap : MonoBehaviour
{
    [Header("Maze Settings")]
    [SerializeField] private int _mazeWidth = 31;
    [SerializeField] private int _mazeHeight = 31;
    [SerializeField] private GameObject _diedUI;
    [SerializeField] private GameObject _winUI;
    [SerializeField] private HealthView _healthView;

    [Header("Spawn Rules Configuration")]
    public List<MazeSpawnRule> spawnRules = new List<MazeSpawnRule>()
    {
        new MazeSpawnRule()
        {
            itemType = MazeGenerator.CellType.Start,
            spawnChance = 1.0f,
            minDistanceFromStart = 0
        },
        new MazeSpawnRule()
        {
            itemType = MazeGenerator.CellType.End,
            spawnChance = 1.0f,
            minDistanceFromStart = 10
        },
        new MazeSpawnRule()
        {
            itemType = MazeGenerator.CellType.Treasure,
            spawnChance = 0.3f,
            minDistanceFromStart = 5,
            spawnOnlyOnDeadEnds = true
        },
        new MazeSpawnRule()
        {
            itemType = MazeGenerator.CellType.Enemy,
            spawnChance = 0.2f,
            minDistanceFromStart = 3,
            spawnOnlyOnMainPaths = true
        },
        new MazeSpawnRule()
        {
            itemType = MazeGenerator.CellType.Trap,
            spawnChance = 0.15f,
            minDistanceFromStart = 2
        },
        new MazeSpawnRule()
        {
            itemType = MazeGenerator.CellType.Decoration,
            spawnChance = 0.1f,
            minDistanceFromStart = 1
        }
    };

    private MazeFactory _mazeFactory;
    private GameObject _player;

    void Awake()
    {
        SetupUI();

        CreateMaze();
        SpawnPlayer();

        EventBus.Instance.OnPlayerDied += ShowDiedUI;
        EventBus.Instance.OnPlayerWon += ShowWinUI;
    }


    public void PlayAgain()
    {
        SetupUI();

        ClearOldWorld();
        CreateMaze();
        SpawnPlayer();
    }


    private void CreateMaze()
    {
        _mazeFactory = gameObject.AddComponent<MazeFactory>();
        _mazeFactory.spawnRules = spawnRules;
        _mazeFactory.CreateMaze(_mazeHeight, _mazeWidth);
    }

    private void SpawnPlayer()
    {
        Transform spawn = GameObject.FindWithTag("PlayerSpawnPoint").transform;

        PlayerFactory playerFactory = new PlayerFactory();
        _player = playerFactory.CreatePlayer(spawn.position);

        Health health = _player.GetComponent<Health>();

        health.Initialize();           
        _healthView.Initialize(health);
    }

    private void ClearOldWorld()
    {
        if (_mazeFactory != null)
        {
            _mazeFactory.ClearMaze();
            Destroy(_mazeFactory);
        }

        if (_player != null)
            Destroy(_player);
        else
        {
            GameObject oldPlayer = GameObject.FindGameObjectWithTag("Player");
            if (oldPlayer != null)
                Destroy(oldPlayer);
        }
    }

    private void SetupUI()
    {
        CloseDiedUI();
        CloseWinUI();
        SetCursor(false);
    }

    private void SetCursor(bool active)
    {
        Cursor.lockState = active ? CursorLockMode.Confined : CursorLockMode.Locked;
        Cursor.visible = active;
    }

    private void ShowDiedUI()
    {
        _diedUI.SetActive(true);
        SetCursor(true);
    }

    private void ShowWinUI()
    {
        _winUI.SetActive(true);
        SetCursor(true);
    }

    private void CloseDiedUI()
    {
        _diedUI.SetActive(false);
    }

    private void CloseWinUI()
    {
        _winUI.SetActive(false);
    }


    private void OnDisable()
    {
        if (EventBus.Instance == null) return;

        EventBus.Instance.OnPlayerDied -= ShowDiedUI;
        EventBus.Instance.OnPlayerWon -= ShowWinUI;
    }
}