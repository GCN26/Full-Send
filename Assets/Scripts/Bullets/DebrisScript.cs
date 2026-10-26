using UnityEngine;

public class DebrisScript : MonoBehaviour
{
    [SerializeField]
    private Rigidbody2D rb;
    [SerializeField]
    private float startingAngle;
    [SerializeField]
    private float speed;
    [SerializeField]
    private float health;

    void OnEnable()
    {
        launchDebris(speed, startingAngle);
    }
    private void Update()
    {
        if(health <= 0)
        {
            destroyDebris();
        }
    }
    public void launchDebris(float speed, float startingAngle)
    {
        GlobalBlackboard.blackboard.checkForDebris();
        rb.AddForce(new Vector2(Mathf.Sin(startingAngle)*-1, Mathf.Cos(startingAngle))*speed,ForceMode2D.Impulse);
    }
    public void destroyDebris()
    {
        Destroy(this.gameObject);
    }
    private void OnDestroy()
    {
        GlobalBlackboard.blackboard.checkForDebris();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("AntiBullet"))
        {
            BulletScript bullet = collision.GetComponent<BulletScript>();
            health -= bullet.damage;
            Destroy(bullet.gameObject);
        }
    }
    public void takeDmg(int damage)
    {
        health -= damage;
    }
}
