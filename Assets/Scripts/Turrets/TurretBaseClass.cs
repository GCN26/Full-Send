using System.Collections;
using UnityEngine;

public class TurretBaseClass : MonoBehaviour
{
    public int turretIndex;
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
    public EnemyBaseClass target;

    [SerializeField]
    protected Transform targetlessDirection;
    [SerializeField]
    protected float rateOfFire;
    [SerializeField]
    protected float shootTimer;
    [SerializeField]
    protected float fireCooldown;

    [SerializeField]
    protected ShipExplode explosion;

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
        else if (collision.CompareTag("Hazard"))
        {
            TakeDamage(maxHealth/2);
        }
    }
    //Function will execute when turret's health is below or at zero.
    protected virtual void turretDeath()
    {
        ShipExplode kaboom = Instantiate(explosion, transform.position, transform.rotation);
        kaboom.scaleVec = transform.localScale * 3f;

        GlobalBlackboard.blackboard.turrets.Remove(this);
        GlobalBlackboard.blackboard.indexTurrets();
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
        EnemyBaseClass nearestEnemy = null;
        foreach (EnemyBaseClass enemy in GlobalBlackboard.blackboard.enemies)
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
            target = nearestEnemy;
        }
        else
        {
            target = null;
        }
    }
    public bool checkForCollision(Vector2Int direction)
    {
        Vector2 dir = direction + new Vector2Int(turretPosition.x,turretPosition.y);
        Collider2D intersecting = Physics2D.OverlapBox(dir, new(.5f, .5f), 0);
        if (intersecting != null && intersecting.CompareTag("Turret") && intersecting.GetComponent<TurretBaseClass>().placementState == TurretBaseClass.turretPlacementState.stationary)
        {
            return false;
        }
        return true;
    }
}
