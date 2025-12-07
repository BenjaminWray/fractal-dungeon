using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Room : MonoBehaviour
{
    public int roomSeed;
    public const int RoomSize = 13;
    private Tile.TileType _roomType;
    public Vector2Int positionInParent;

    private RoomManager _roomManager;
    private EnemyManager _enemyManager;
    public List<GameObject> tilePrefabs;
    private static readonly Dictionary<Tile.TileType, GameObject> TileObjects = new();
    private readonly Tile.TileType[,] _tiles = new Tile.TileType[RoomSize, RoomSize];
    private readonly Tile[,] _tileObjects = new Tile[RoomSize, RoomSize];
    private readonly Tile.TileType[] _enemyRooms = { Tile.TileType.Floor, Tile.TileType.Path, Tile.TileType.PyramidFloor, Tile.TileType.PyramidWall, Tile.TileType.PyramidInterior};
    private readonly Tile.TileType[] _wallTiles = { Tile.TileType.Wall, Tile.TileType.PyramidWall, Tile.TileType.Bush, Tile.TileType.Door };
    private readonly Tile.TileType[] _interiorTiles = { Tile.TileType.PyramidEntrance, Tile.TileType.PyramidInterior };
    private readonly Tile.TileType[] _exteriorTiles = { Tile.TileType.Path, Tile.TileType.Floor, Tile.TileType.KeyChest, Tile.TileType.SwordChest, Tile.TileType.Bush };
    [SerializeField] private float pyramidChance;
    
    // Convert position in world to position on grid
    public static Vector2Int WorldToRoom(Vector2 worldPosition) => new Vector2Int((int)worldPosition.x, (int)worldPosition.y) - RoomManager.RoomOffset;
    
    // Convert position on grid to position in world
    public static Vector2 RoomToWorld(Vector2Int roomPosition) => roomPosition + RoomManager.RoomOffset;

    // Checks if player should be able to stand at a given position
    public bool CanStandOnTile(Vector2Int tilePosition) => _tileObjects[tilePosition.x, tilePosition.y].isFloor;

    // Returns tile at a given position
    public Tile.TileType GetTile(Vector2Int tilePosition) => IsOutOfBounds(tilePosition) ? Tile.TileType.Null : _tiles[tilePosition.x, tilePosition.y];

    public static bool IsOutOfBounds(Vector2Int tilePosition) => tilePosition.x is < 0 or > RoomSize - 1 || tilePosition.y is < 0 or > RoomSize - 1;

    // Creates the dictionary that maps the room type to its game object
    public void CreateTilePrefabDictionary()
    {
        if (TileObjects.Count > 0) return;
        
        foreach (GameObject tilePrefab in tilePrefabs)
        {
            TileObjects.Add(tilePrefab.GetComponent<Tile>().tileType, tilePrefab);
        }
    }
    
    private void Awake()
    {
        _roomManager = GameObject.FindGameObjectWithTag("Room Manager").GetComponent<RoomManager>();
        _enemyManager = GameObject.FindGameObjectWithTag("Enemy Manager").GetComponent<EnemyManager>();
    }
    
    // Set up the room and build it for the first time
    public void Initialize(Tile.TileType tileType, Vector2Int parentPosition, int seed)
    {
        _roomType = tileType;
        positionInParent = parentPosition;
        roomSeed = seed;
        GenerateRoom();
        BuildRoom();
    }

    // Generate a room based on the room type
    private void GenerateRoom()
    {
        Random.InitState(roomSeed);
        for (int x = 0; x < RoomSize; x++)
        {
            for (int y = 0; y < RoomSize; y++)
            {
                _tiles[x, y] = _roomType switch
                {
                    Tile.TileType.Root => GenerateRoot(x, y),
                    Tile.TileType.Wall => GenerateWall(x, y, Tile.TileType.Wall, Tile.TileType.Floor),
                    Tile.TileType.Door => GenerateDoor(x, y),
                    Tile.TileType.Pyramid => GeneratePyramid(x, y),
                    Tile.TileType.Path => GeneratePath(x, y),
                    Tile.TileType.PyramidWall => GenerateWall(x, y, Tile.TileType.PyramidWall, Tile.TileType.PyramidFloor),
                    Tile.TileType.PyramidEntrance => GeneratePyramidInterior(x, y),
                    Tile.TileType.PyramidInterior => GeneratePyramidInterior(x, y),
                    Tile.TileType.SwordChest or Tile.TileType.KeyChest => GenerateChest(x, y, Tile.TileType.Floor),
                    Tile.TileType.Bush => GenerateWall(x, y, Tile.TileType.Bush, Tile.TileType.Floor),
                    _ => _roomType
                };
            }
        }

        if (_roomType == Tile.TileType.Floor)
        {
            if (Random.value < pyramidChance)
            {
                int randomX = Random.Range(1, RoomSize - 1);
                int randomY = Random.Range(1, RoomSize - 1);
                _tiles[randomX, randomY] = Tile.TileType.Pyramid;
                _tiles[randomX, randomY - 1] = Tile.TileType.Path;
            }
        }
    }

    private Tile.TileType GenerateChest(int x, int y, Tile.TileType floor)
    {
        return x == 6 && y == 6 ? _roomType : floor;
    }
    
    private Tile.TileType GeneratePyramidInterior(int x, int y)
    {
        // corners
        if (x == 0 && y == 0) return Tile.TileType.PyramidWall;
        if (x == 0 && y == RoomSize - 1) return Tile.TileType.PyramidWall;
        if (x == RoomSize - 1 && y == 0) return Tile.TileType.PyramidWall;
        if (x == RoomSize - 1 && y == RoomSize - 1) return Tile.TileType.PyramidWall;
        
        // edges
        Vector2Int direction = Vector2Int.zero;
        if (x == 0 && y is > 0 and < RoomSize - 1) direction = Vector2Int.left;
        if (x == RoomSize - 1 && y is > 0 and < RoomSize - 1) direction = Vector2Int.right;
        if (y == 0 && x is > 0 and < RoomSize - 1) direction = Vector2Int.down;
        if (y == RoomSize - 1 && x is > 0 and < RoomSize - 1) direction = Vector2Int.up;

        if (direction != Vector2Int.zero) return TileNextToInterior(direction) ? Tile.TileType.PyramidFloor : Tile.TileType.PyramidWall;
        
        return Tile.TileType.PyramidFloor;
    }

    private Tile.TileType GeneratePath(int x, int y)
    {
        return (x, y) switch
        {
            (6, _) => Tile.TileType.Path,
            _ => Tile.TileType.Floor
        };
    }

    private Tile.TileType GeneratePyramid(int x, int y)
    {
        return (x, y) switch
        {
            (6, 6) => Tile.TileType.SwordChest,
            (6, 9) => Tile.TileType.Bush,
            (6, 7) or (6, 3) => Tile.TileType.PyramidEntrance,
            (>= 5 and <= 7, >= 5 and <= 7) => Tile.TileType.PyramidWall,
            (>= 4 and <= 8, >= 4 and <= 8) => Tile.TileType.PyramidInterior,
            (>= 3 and <= 9, >= 3 and <= 9) => Tile.TileType.PyramidWall,
            (6, < 3) => Tile.TileType.Path,
            _ => Tile.TileType.Floor
        };
    }

    private Tile.TileType GenerateRoot(int x, int y)
    {
        if (x == 3 && y == 3) return Tile.TileType.KeyChest;
        if (x is >= 2 and <= 4 && y is >= 2 and <= 4) return Tile.TileType.Bush;
        if (x == RoomSize / 2 && y == RoomSize - 1) return Tile.TileType.Door;
        if (x == 0 || y == 0 || x == RoomSize - 1 || y == RoomSize - 1) return Tile.TileType.Wall;
        return _tiles[x, y] = Tile.TileType.Floor;
    }

    private Tile.TileType GenerateWall(int x, int y, Tile.TileType wallTile, Tile.TileType floorTile)
    {
        int nextToFloorCount = 0;

        if ((x, y) is (0, 0)) if (!TileNextToWall(new Vector2Int(-1, -1), wallTile != Tile.TileType.Bush)) nextToFloorCount++;
        if ((x, y) is (0, RoomSize - 1)) if (!TileNextToWall(new Vector2Int(-1, 1), wallTile != Tile.TileType.Bush)) nextToFloorCount++;
        if ((x, y) is (RoomSize - 1, 0)) if (!TileNextToWall(new Vector2Int(1, -1), wallTile != Tile.TileType.Bush)) nextToFloorCount++;
        if ((x, y) is (RoomSize - 1, RoomSize - 1)) if (!TileNextToWall(new Vector2Int(1, 1), wallTile != Tile.TileType.Bush)) nextToFloorCount++;
        if ((x, y) is (0, _)) if (!TileNextToWall(new Vector2Int(-1, 0), wallTile != Tile.TileType.Bush)) nextToFloorCount++;
        if ((x, y) is (RoomSize - 1, _)) if (!TileNextToWall(new Vector2Int(1, 0), wallTile != Tile.TileType.Bush)) nextToFloorCount++;
        if ((x, y) is (_, 0)) if (!TileNextToWall(new Vector2Int(0, -1), wallTile != Tile.TileType.Bush)) nextToFloorCount++;
        if ((x, y) is (_, RoomSize - 1)) if (!TileNextToWall(new Vector2Int(0, 1), wallTile != Tile.TileType.Bush)) nextToFloorCount++;

        return nextToFloorCount > 0 ? floorTile: wallTile;
    }

    private Tile.TileType GenerateDoor(int x, int y)
    {
        if (y == 1) return Tile.TileType.Door;
        return Tile.TileType.Floor;
    }

    private bool TileNextToWall(Vector2Int direction, bool includeInterior = true)
    {
        Tile.TileType tile = _roomManager.GetTileInParent(positionInParent + direction);
        if (_wallTiles.Contains(tile)) return true;
        if (includeInterior && _interiorTiles.Contains(tile)) return true;
        return false;
    }

    private bool TileNextToInterior(Vector2Int direction)
    {
        Tile.TileType tile = _roomManager.GetTileInParent(positionInParent + direction);
        if (_interiorTiles.Contains(tile)) return true;
        if (_exteriorTiles.Contains(tile)) return true;
        return false;
    }

    private void BuildRoom()
    {
        for (int x = 0; x < RoomSize; x++)
        {
            for (int y = 0; y < RoomSize; y++)
            {
                _tileObjects[x, y] = Instantiate(TileObjects[_tiles[x,y]], new Vector2(x, y) + RoomManager.RoomOffset, Quaternion.identity, transform).GetComponent<Tile>();
            }
        }
        
        if (_enemyRooms.Contains(_roomType)) _enemyManager.SpawnEnemies(this);
    }

    public void SpawnEnemies() => _enemyManager.SpawnEnemies(this);
    
    public void ClearEnemies() => _enemyManager.ClearEnemies();
}
