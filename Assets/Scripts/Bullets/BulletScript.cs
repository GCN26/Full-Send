using UnityEngine;

public class BulletScript : MonoBehaviour
{
    public Rigidbody2D bulletRB;
    public enum bulletTeam
    {
        Player,
        Ally,
        Enemy
    }
    public bulletTeam team;
    public int damage;
    public Vector2 direction;
    public float bulletSpeed;
    public bool shieldBullet;
    public bool stunBullet;
    public float stunTime;

    public delegate void OnBulletHitTarget();
    public OnBulletHitTarget hitFunc;

    public void shootBullet(bulletTeam team, int damage,Vector2 direction, float speed, bool shieldBullet = false, bool stunBullet = false, float stunTime = 0)
    {
        this.team = team;
        this.damage = damage;
        this.direction = direction;
        this.bulletSpeed = speed;
        this.shieldBullet = shieldBullet;
        this.stunBullet = stunBullet;
        this.stunTime = stunTime;

        bulletRB.AddForce(direction.normalized * bulletSpeed, ForceMode2D.Impulse);
    }
    private void OnDestroy()
    {
        if (team == bulletTeam.Enemy) GlobalBlackboard.blackboard.checkForBullets();
        else GlobalBlackboard.blackboard.checkForAllyBullets();
    }
}
