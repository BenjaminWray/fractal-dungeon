using UnityEngine;
using Random = UnityEngine.Random;

public class Enemy : MonoBehaviour
{
    public Vector2 moveDirection;
    private RoomManager _roomManager;
    private SpriteRenderer _spriteRenderer;
    private Player _player;
    private bool canFollowPlayer;

    private void Start()
    {
        moveDirection = new[] { Vector2.right, Vector2.left, Vector2.up, Vector2.down }[Random.Range(0, 4)];
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _spriteRenderer.flipX = moveDirection.x > 0;
        _roomManager = GameObject.FindGameObjectWithTag("Room Manager").GetComponent<RoomManager>();
        _player = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
        canFollowPlayer = Random.value < 0.25;
    }

    public void Move()
    {
        if (canFollowPlayer) MoveTowardsPlayer();
        else MoveInDirection();
    }

    private void MoveInDirection()
    {
        if (_roomManager == null) return;
        
        Vector2Int newEnemyPosition = Room.WorldToRoom((Vector2)transform.position + moveDirection);
        if (Room.IsOutOfBounds(newEnemyPosition) || !_roomManager.currentRoom.CanStandOnTile(newEnemyPosition))
        {
            moveDirection *= -1;
            _spriteRenderer.flipX = moveDirection.x > 0;
        }
        else if (newEnemyPosition == Room.WorldToRoom(_player.transform.position))
        {
            moveDirection *= -1;
            _spriteRenderer.flipX = moveDirection.x > 0;
            _player.TakeDamage();
        }
        else
        {
            transform.Translate(moveDirection);
        }
    }

    private void MoveTowardsPlayer()
    {
        if (Random.value < 0.4f) return;
        
        if (_roomManager == null) return;

        Vector2Int displacement = Vector2Int.zero;

        Vector2Int playerPos = Room.WorldToRoom(_player.transform.position);
        Vector2Int vectorToPlayer = playerPos - Room.WorldToRoom(transform.position);
        if (Mathf.Abs(vectorToPlayer.x) > Mathf.Abs(vectorToPlayer.y)) displacement.x = vectorToPlayer.x / Mathf.Abs(vectorToPlayer.x);
        else displacement.y = vectorToPlayer.y / Mathf.Abs(vectorToPlayer.y);
        
        Vector2Int newEnemyPosition = Room.WorldToRoom((Vector2)transform.position + displacement);
        if (newEnemyPosition == playerPos)
        {
            _player.TakeDamage();
        }
        else
        {
            transform.Translate((Vector2)displacement);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        other.GetComponent<Player>().TakeDamage();
    }
}
