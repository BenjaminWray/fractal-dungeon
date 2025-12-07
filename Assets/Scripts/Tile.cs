using UnityEngine;

public class Tile : MonoBehaviour
{
    private Player _player;
    private SpriteRenderer _spriteRenderer;
    
    // Enum of all tiles in the game
    public enum TileType
    {
        Null, // used for when the program can't find the tile it's looking for
        Root,
        Floor,
        Wall,
        Door,
        SwordChest,
        KeyChest,
        Path,
        Pyramid,
        PyramidWall,
        PyramidEntrance,
        PyramidInterior,
        PyramidFloor,
        Bush
    }
    
    public TileType tileType; // identifies the tile
    public bool isFloor; // if true the player stand on this tile
    
    [SerializeField] private Sprite altSprite;
    [SerializeField] private Player.Item chestItem;
    
    private void Start()
    {
        _player = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        
        if (tileType is TileType.SwordChest or TileType.KeyChest)
        {
            if (_player.inventory.Contains(chestItem))
            {
                _spriteRenderer.sprite = altSprite;
            }
        }
        else if (tileType == TileType.Door && _player.inventory.Contains(Player.Item.Key))
        {
            UnlockDoor();
        }
    }

    public void UnlockDoor()
    {
        if (tileType != TileType.Door) return;

        isFloor = true;
        _spriteRenderer.sprite = altSprite;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (tileType is TileType.KeyChest or TileType.SwordChest)
        {
            if (!other.CompareTag("Player")) return;
            _player.GetItem(chestItem);
            _spriteRenderer.sprite = altSprite;
        }
        else if (tileType == TileType.Bush)
        {
            if (!other.CompareTag("Sword")) return;
            _spriteRenderer.sprite = altSprite;
            isFloor = true;
        }
    }
}
