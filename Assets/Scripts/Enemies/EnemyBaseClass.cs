using System.Security.Cryptography;
using UnityEngine;

public class EnemyBaseClass : MonoBehaviour
{
    [SerializeField]
    [Range (0,100)]
    private int health;
    private MissionManager missionManager;

    private void OnEnable()
    {
        missionManager = GameObject.FindGameObjectWithTag("MissionManager").GetComponent<MissionManager>();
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
        missionManager.blackboard.checkForEnemies();
        Debug.Log("Enemy Killed");
        Destroy(gameObject);
        return;
    }
}
