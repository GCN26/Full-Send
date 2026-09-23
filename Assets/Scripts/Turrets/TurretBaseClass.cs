using System.Collections;
using TMPro;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class TurretBaseClass : MonoBehaviour
{
    protected MissionManager missionManager;
    public enum turretPlacementState
    {
        stationary,
        followPlayer
    }
    public turretPlacementState placementState;

    [SerializeField]
    [Range(0, 100)]
    private int health;
    [SerializeField]
    [Range(0, 100)]
    private int maxHealth;

    public Vector2Int turretPosition;

    [SerializeField]
    protected float range;
    public Transform target;

    [SerializeField]
    protected Transform targetlessDirection;
    [SerializeField]
    protected float rateOfFire;
    [SerializeField]
    protected float shootTimer;
    [SerializeField]
    protected float fireCooldown;

    private void OnEnable()
    {
        health = maxHealth;
        if (rateOfFire <= 0) rateOfFire = 1;
        missionManager = GameObject.FindGameObjectWithTag("MissionManager").GetComponent<MissionManager>();
    }
    public virtual void Update()
    {
        //UpdateTarget();

        if(placementState == turretPlacementState.stationary)
        {
            if(turretPosition != new Vector2(transform.position.x, transform.position.y))
            {
                StartCoroutine(LerpShipToPos(.15f));
            }
        }
        else if(placementState == turretPlacementState.followPlayer)
        {
            //replace move code
        }
        if (health <= 0)
        {
            turretDeath();
        }
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        health = Mathf.Max(health, 0);
    }
    public void Heal(int amount)
    {
        health += amount;
        health = Mathf.Min(health, maxHealth);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("EnemyBullet"))
        {
            BulletScript bullet = collision.GetComponent<BulletScript>();

            if (bullet.team == BulletScript.bulletTeam.Enemy)
            {
                TakeDamage(bullet.damage);

                Destroy(bullet.gameObject);
            }
        }
    }
    //Function will execute when turret's health is below or at zero.
    protected virtual void turretDeath()
    {
        Debug.Log("Turret Killed");
        Destroy(gameObject);
        return;
    }

    //REPLACE WHEN WORKING ON AI
    IEnumerator LerpShipToPos(float duration)
    {
        float timer = 0;
        Vector3 start = this.transform.position;
        Vector3 end = new Vector3(turretPosition.x, turretPosition.y, 0);

        while (timer < duration)
        {
            transform.position = Vector3.Lerp(start, end, timer / duration);
            timer += Time.deltaTime;
            yield return null;
        }
        transform.position = end;
    }
    protected virtual void OnFire()
    {

    }

    public virtual void UpdateTarget()
    {
        float shortestDistance = Mathf.Infinity;
        GameObject nearestEnemy = null;
        foreach (GameObject enemy in GlobalBlackboard.blackboard.enemies)
        {
            float distanceToEnemy = Vector3.Distance(transform.position, enemy.transform.position);
            if (distanceToEnemy < shortestDistance)
            {
                shortestDistance = distanceToEnemy;
                nearestEnemy = enemy;
            }
        }

        if (nearestEnemy != null && shortestDistance <= range)
        {
            target = nearestEnemy.transform;
        }
        else
        {
            target = null;
        }
    }
    public void UpdateTargetProjectile()
    {
        float shortestDistance = Mathf.Infinity;
        GameObject nearestEnemy = null;
        foreach (GameObject bullet in GlobalBlackboard.blackboard.enemyBullets)
        {
            float distanceToEnemy = Vector3.Distance(transform.position, bullet.transform.position);
            if (distanceToEnemy < shortestDistance)
            {
                shortestDistance = distanceToEnemy;
                nearestEnemy = bullet;
            }
        }

        if (nearestEnemy != null && shortestDistance <= range)
        {
            target = nearestEnemy.transform;
        }
        else
        {
            target = null;
        }
    }
    public bool checkForCollision(Vector2Int direction)
    {
        Vector2 dir = direction + new Vector2Int(turretPosition.x,turretPosition.y);
        Debug.Log(dir);
        Collider2D intersecting = Physics2D.OverlapBox(dir, new(.5f, .5f), 0);
        if (intersecting != null && intersecting.CompareTag("Turret") && intersecting.GetComponent<TurretBaseClass>().placementState == TurretBaseClass.turretPlacementState.stationary)
        {
            Debug.Log("A");
            return false;
        }
        return true;
    }
}
