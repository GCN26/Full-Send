using System.Security.Cryptography;
using UnityEngine;

public class EnemyBaseClass : MonoBehaviour
{
    [SerializeField]
    [Range (0,100)]
    private int health;
    public Rigidbody2D rb;

    [SerializeField]
    private GameObject bullet;
    [SerializeField]
    private Transform shootPoint;
    [SerializeField]
    private int bulletDamage;
    [SerializeField]
    private float bulletSpeed;
    public Vector3 direction;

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
        GlobalBlackboard.blackboard.enemies.Remove(this);
        Destroy(gameObject);
        return;
    }

    public void OnFire()
    {
        GameObject bulletGO = Instantiate(bullet, shootPoint.transform.position, shootPoint.transform.rotation);
        GlobalBlackboard.blackboard.checkForBullets();

        BulletScript shotBullet = bulletGO.GetComponent<BulletScript>();
        shotBullet.shootBullet(BulletScript.bulletTeam.Enemy, bulletDamage, direction, bulletSpeed);
    }
}
