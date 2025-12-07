using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    [SerializeField] private Collider2D swordCollider;
    [SerializeField] private Sprite holdingSword;
    [SerializeField] private Sprite swingingSword;
    [SerializeField] private SpriteRenderer stab;

    [SerializeField] private Image swordIcon;
    [SerializeField] private Image keyIcon;
    
    [SerializeField] private TextMeshProUGUI swordText;
    [SerializeField] private Image zIcon;

    public enum Item
    {
        Sword,
        Key
    }

    private const int MaxHealth = 5; 
    private int _health = MaxHealth;
    [SerializeField] private RectTransform healthBar;
    
    public List<Item> inventory = new();
    
    private Vector2 _attackDirection = Vector2.right;

    private SpriteRenderer _spriteRenderer;
    private RoomManager _roomManager;
    private EnemyManager _enemyManager;

    private void Start()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _roomManager = GameObject.FindGameObjectWithTag("Room Manager").GetComponent<RoomManager>();
        _enemyManager = GameObject.FindGameObjectWithTag("Enemy Manager").GetComponent<EnemyManager>();
    }

    public void GetItem(Item newItem)
    {
        if (inventory.Contains(newItem)) return;
        inventory.Add(newItem);
        switch (newItem)
        {
            case Item.Sword:
                swordIcon.color = Color.white;
                swordText.color = Color.white;
                zIcon.color = Color.white;
                _spriteRenderer.sprite = holdingSword;
                break;
            case Item.Key:
                keyIcon.color = Color.white;
                foreach (GameObject g in GameObject.FindGameObjectsWithTag("Door")) g.GetComponent<Tile>().UnlockDoor();
                break;
        }
    }

    public void TakeDamage()
    {
        _health--;
        healthBar.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, _health);
        if (_health <= 0) SceneManager.LoadScene("Scenes/YouDied");
    }

    public void Heal()
    {
        if (_health == MaxHealth) return;
        _health++;
        healthBar.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, _health);
    }
    
    public void OnMove(InputValue value)
    {
        Vector2 direction = value.Get<Vector2>();
        if ((direction.x == 0) == (direction.y == 0)) return; // if direction is diagonal or zero then do nothing

        // Update attack direction and positioning
        _attackDirection = direction;
        stab.transform.localPosition = _attackDirection;
        stab.transform.right = _attackDirection;

        Vector2 newPlayerWorldPosition = (Vector2)transform.position + direction;
        Vector2Int newPlayerRoomPosition = Room.WorldToRoom(newPlayerWorldPosition);
        if (_enemyManager.GetEnemyAtPosition(newPlayerWorldPosition) == null)
        {
            if (Room.IsOutOfBounds(newPlayerRoomPosition))
            {
                MoveToAdjacentRoom(newPlayerRoomPosition);
            }
            else if (_roomManager.currentRoom.CanStandOnTile(newPlayerRoomPosition))
            {
                if (direction.y == 0) _spriteRenderer.flipX = direction.x < 0; //if moving horizontally, make sprite face in move direction
                transform.Translate(direction); // move player 1 space
            }
        }
        
        _enemyManager.MoveEnemies();
        
        Physics2D.Simulate(0);
    }

    public void OnSword(InputValue value)
    {
        if (!inventory.Contains(Item.Sword)) return;
        
        if (value.isPressed)
        {
            _spriteRenderer.sprite = swingingSword;
            stab.enabled = true;
            swordCollider.enabled = true;
            Physics2D.Simulate(0);
            _enemyManager.MoveEnemies();
            Physics2D.Simulate(0);
        }
        else
        {
            _spriteRenderer.sprite = holdingSword;
            swordCollider.enabled = false;
            stab.enabled = false;
        }
    }

    private void MoveToAdjacentRoom(Vector2Int newPlayerPosition)
    {
        Vector2Int direction = (newPlayerPosition.x, newPlayerPosition.y) switch
        {
            (< 0, _) => Vector2Int.left,
            (>= Room.RoomSize, _) => Vector2Int.right,
            (_, < 0) => Vector2Int.down,
            (_, >= Room.RoomSize) => Vector2Int.up,
            _ => Vector2Int.zero
        };

        if (direction == Vector2Int.zero) return;
        
        _roomManager.MoveToAdjacentRoom(direction);
        transform.position -= new Vector3(direction.x, direction.y, 0) * (Room.RoomSize - 1);
    }
    
    public void OnShrink(InputValue value)
    {
        _roomManager.ShrinkPlayer(Room.WorldToRoom(transform.position));
        transform.position = Vector2.zero;
    }

    public void OnGrow(InputValue value)
    {
        Vector2 growPosition = Room.RoomToWorld(_roomManager.currentRoom.positionInParent);
        if (!_roomManager.GrowPlayer()) return;
        transform.position = growPosition;
    }
}
