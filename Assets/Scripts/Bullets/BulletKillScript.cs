using UnityEngine;

public class BulletKillScript : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Bullet")||collision.CompareTag("EnemyBullet")||collision.CompareTag("AntiBullet"))
        {
            Destroy(collision.gameObject);
        }
    }
}
