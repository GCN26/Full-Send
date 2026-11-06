using System;
using UnityEngine;

public class PlayerShipPart : MonoBehaviour
{
    private PlayerMovement player;
    [SerializeField] private int damageMultiplier;
    void Start()
    {
        player = GetComponent<PlayerMovement>();
    }

    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("EnemyBullet"))
        {
            BulletScript bullet = collision.GetComponent<BulletScript>();
            if (bullet.team == BulletScript.bulletTeam.Enemy)
            {
                player.takeDamage(bullet.damage * damageMultiplier);
                Destroy(bullet.gameObject);
            }
        }
    }
    private void OnDestroy()
    {
        //move lists to trailParent
    }
}
