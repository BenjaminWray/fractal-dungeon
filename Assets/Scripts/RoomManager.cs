using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class RoomManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI depthMeter;
    [SerializeField] private Image ctrlIcon;
    [SerializeField] private TextMeshProUGUI growText;

    public GameObject roomPrefab; // The prefab that acts as a base all rooms will be created from
    
    public static readonly Vector2Int RoomOffset = new(-6, -6);
    
    private readonly Stack<Room> _roomStack = new(); // Stores info about all rooms the current room is contained in
    public Room currentRoom; // The room the player is currently in
    
    public Tile.TileType GetTileInParent(Vector2Int tilePosition) => _roomStack.Peek().GetTile(tilePosition);

    private void Start()
    {
        // Instantiate starting room from prefab and generate the starting room
        CreateNewCurrentRoom(Tile.TileType.Root, Vector2Int.zero, true);
        UpdateGrowIndicator();
    }

    private void CreateNewCurrentRoom(Tile.TileType roomType, Vector2Int positionInParent, bool generateTilePrefabs = false)
    {
        currentRoom = Instantiate(roomPrefab, Vector3.zero, Quaternion.identity, transform).GetComponent<Room>();
        if (generateTilePrefabs) currentRoom.CreateTilePrefabDictionary();
        int seed = _roomStack.TryPeek(out Room parent) ? parent.roomSeed : Random.Range(Int32.MinValue, 0);
        seed += positionInParent.x + positionInParent.y * Room.RoomSize;
        currentRoom.Initialize(roomType, positionInParent, seed);
        currentRoom.gameObject.name = $"{_roomStack.Count} {roomType} ({positionInParent.x}, {positionInParent.y})";
    }

    public void MoveToAdjacentRoom(Vector2Int direction)
    {
        // If there are no rooms left on the stack then the player must have left the root room and escaped the dungeon
        if (_roomStack.Count == 0)
        {
            currentRoom.gameObject.SetActive(false);
            currentRoom.ClearEnemies();
            SceneManager.LoadScene("Scenes/YouEscaped");
            return;
        }
        
        // Get position of the tile in the parent room we are trying to move to
        Vector2Int adjacentRoomPosition = currentRoom.positionInParent + direction;
        
        // Get rid of the current room and pop the parent from the stack
        currentRoom.ClearEnemies();
        Destroy(currentRoom.gameObject);
        currentRoom = _roomStack.Pop();
        
        // Get the adjacent tile
        Tile.TileType adjacentTile = currentRoom.GetTile(adjacentRoomPosition);
        if (adjacentTile == Tile.TileType.Null)
        {
            MoveToAdjacentRoom(direction);
            adjacentRoomPosition -= direction * Room.RoomSize;
            adjacentTile = currentRoom.GetTile(adjacentRoomPosition);
        }
        
        // Push the parent tile back onto the stack
        currentRoom.gameObject.SetActive(false);
        currentRoom.ClearEnemies();
        _roomStack.Push(currentRoom);
        
        // Create a new room from the adjacent tile
        CreateNewCurrentRoom(adjacentTile, adjacentRoomPosition);
        
        UpdateGrowIndicator();
    }
    
    public void ShrinkPlayer(Vector2Int playerPosition)
    {
        // Get the parent tile the player is standing on
        Tile.TileType parentTile = currentRoom.GetTile(playerPosition);
        
        // Disable the current room and push it to the stack
        currentRoom.gameObject.SetActive(false);
        currentRoom.ClearEnemies();
        _roomStack.Push(currentRoom);

        // Create and initialize new room from the parent tile
        CreateNewCurrentRoom(parentTile, playerPosition);

        UpdateDepthMeter();
        UpdateGrowIndicator(true);
    }

    public bool GrowPlayer()
    {
        // Prevent the player from growing if there is no parent or if the parent cannot be stood on by the player
        if (!_roomStack.TryPeek(out Room parentRoom)) return false;
        if (!parentRoom.CanStandOnTile(currentRoom.positionInParent)) return false;

        // Replace the current room with the parent and enable it
        currentRoom.ClearEnemies();
        Destroy(currentRoom.gameObject);
        currentRoom = _roomStack.Pop();
        currentRoom.gameObject.SetActive(true);
        currentRoom.SpawnEnemies();

        UpdateDepthMeter();
        UpdateGrowIndicator();
        
        return true;
    }

    private void UpdateDepthMeter() => depthMeter.text = $"Depth: {_roomStack.Count}";

    private void UpdateGrowIndicator(bool isShrink = false)
    {
        Color newColor = new Color(.5f, .5f, .5f, .5f);
        if (isShrink) newColor = Color.white;
        else if (_roomStack.TryPeek(out Room parent)) if (parent.CanStandOnTile(currentRoom.positionInParent)) newColor = Color.white;
        growText.color = newColor;
        ctrlIcon.color = newColor;
    }
}
