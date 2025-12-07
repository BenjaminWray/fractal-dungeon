using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public class EnemyManager : MonoBehaviour
{
    private GameObject _player;
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private float spawnChance;
    private readonly List<Tile.TileType> _validSpawnTiles = new() {Tile.TileType.Floor, Tile.TileType.PyramidFloor, Tile.TileType.Path};

    private readonly List<Enemy> _spawnedEnemies = new();

    private void Start()
    {
        _player = GameObject.FindGameObjectWithTag("Player");
    }

    public void SpawnEnemies(Room room)
    {
        Random.InitState(room.roomSeed);
        for (int x = 0; x < Room.RoomSize; x++)
        {
            for (int y = 0; y < Room.RoomSize; y++)
            {
                if (Room.RoomToWorld(new Vector2Int(x, y)) == (Vector2)_player.transform.position) continue;
                if (!_validSpawnTiles.Contains(room.GetTile(new Vector2Int(x, y)))) continue;
                if (Random.value < spawnChance)
                {
                    _spawnedEnemies.Add(Instantiate(enemyPrefab, new Vector2(x, y) + RoomManager.RoomOffset, Quaternion.identity, transform).GetComponent<Enemy>());
                }
            }
        }
    }

    public void MoveEnemies()
    {
        foreach (Enemy enemy in _spawnedEnemies)
        {
            enemy.Move();
        }
    }

    public void ClearEnemies()
    {
        foreach (Enemy enemy in _spawnedEnemies) Destroy(enemy.gameObject);
        _spawnedEnemies.Clear();
    }

    public Enemy GetEnemyAtPosition(Vector2 position)
    {
        return _spawnedEnemies.FirstOrDefault(enemy => (Vector2)enemy.transform.position == position);
    }

    public void KillEnemy(Enemy enemyToKill)
    {
        _spawnedEnemies.Remove(enemyToKill);
        Destroy(enemyToKill.gameObject);
    }
}
