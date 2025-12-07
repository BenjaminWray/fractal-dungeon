using UnityEngine;

public class Sword : MonoBehaviour
{
    private EnemyManager _enemyManager;
    private Player _player;

    private void Start()
    {
        _enemyManager = GameObject.FindGameObjectWithTag("Enemy Manager").GetComponent<EnemyManager>();
        _player = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            other.enabled = false;
            _enemyManager.KillEnemy(other.GetComponent<Enemy>());
            if (Random.value < 0.5f) _player.Heal();
        }
    }
}
