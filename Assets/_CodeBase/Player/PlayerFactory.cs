using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerFactory
{
    private const string _playerPrefab = "Player";

    public static GameObject InstantiatePrefab(string path, Vector3 at)
    {
        var prefab = Resources.Load<GameObject>(path);
        if (prefab == null)
        {
            Debug.LogError($"Prefab not found at path: {path}");
            return null;
        }
        return Object.Instantiate(prefab, at, Quaternion.identity);
    }

    public GameObject CreatePlayer(Vector3 position)
    {
        return InstantiatePrefab(_playerPrefab, position);
    }
}
