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

    public void shootBullet(bulletTeam team, int damage,Vector2 direction, float speed)
    {
        this.team = team;
        this.damage = damage;
        this.direction = direction;
        this.bulletSpeed = speed;

        bulletRB.AddForce(direction.normalized * bulletSpeed, ForceMode2D.Impulse);
    }
    private void OnDestroy()
    {
        GlobalBlackboard.blackboard.checkForBullets();
    }
}
