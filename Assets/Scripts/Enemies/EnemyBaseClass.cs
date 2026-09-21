using System.Security.Cryptography;
using UnityEngine;

public class EnemyBaseClass : MonoBehaviour
{
    [SerializeField]
    [Range (0,100)]
    private int health;

    private void OnEnable()
    {
    }
    private void Update()
    {
        if(health <= 0)
        {
            enemyDeath();
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Bullet"))
        {
            BulletScript bullet = collision.GetComponent<BulletScript>();

            health -= bullet.damage;

            Destroy(bullet.gameObject);
        }
    }
    //Function will execute when enemy's health is below or at zero.
    private void enemyDeath()
    {
        this.gameObject.tag = "Untagged";
        Debug.Log(this.gameObject.tag);
        GlobalBlackboard.blackboard.checkForEnemies();
        Debug.Log("Enemy Killed");
        Destroy(gameObject);
        return;
    }
}
