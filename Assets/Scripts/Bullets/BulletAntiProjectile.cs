using UnityEngine;

public class BulletAntiProjectile : BulletScript
{
    public Transform target;
    private Vector3 direction2;
    void Update()
    {
        if (target != null)
        {
            direction2 = target.position - this.transform.position;
            direction2.Normalize();
            transform.up = direction2;
        }
        transform.Translate(transform.up * bulletSpeed * Time.deltaTime, Space.World);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("EnemyBullet"))
        {
            Destroy(collision.gameObject);
            Destroy(this.gameObject);
        }
    }
}
