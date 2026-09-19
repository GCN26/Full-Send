using System.Collections;
using TMPro;
using UnityEngine;

public class EscortBaseClass : MonoBehaviour
{
    protected MissionManager missionManager;
    public enum escortPlacementState
    {
        stationary,
        followPlayer
    }
    public escortPlacementState placementState;

    [SerializeField]
    [Range(0, 100)]
    private int health;
    [SerializeField]
    [Range(0, 100)]
    private int maxHealth;

    public Vector2 escortPosition;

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

        if(placementState == escortPlacementState.stationary)
        {
            if(escortPosition != new Vector2(transform.position.x, transform.position.y))
            {
                StartCoroutine(LerpShipToPos(.15f));
            }
        }
        else if(placementState == escortPlacementState.followPlayer)
        {
            if(missionManager.blackboard.playerObject.movementVector != Vector3.zero) gameObject.transform.position += missionManager.blackboard.playerObject.followVector.normalized * missionManager.blackboard.playerObject.moveSpeed;
        }
        if (health <= 0)
        {
            escortDeath();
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
        if (collision.CompareTag("Bullet"))
        {
            BulletScript bullet = collision.GetComponent<BulletScript>();

            if (bullet.team == BulletScript.bulletTeam.Enemy)
            {
                TakeDamage(bullet.damage);

                Destroy(bullet.gameObject);
            }
        }
    }
    //Function will execute when escort's health is below or at zero.
    protected virtual void escortDeath()
    {
        Debug.Log("Escort Killed");
        Destroy(gameObject);
        return;
    }

    //REPLACE WHEN WORKING ON AI
    IEnumerator LerpShipToPos(float duration)
    {
        float timer = 0;
        Vector3 start = this.transform.position;
        Vector3 end = new Vector3(escortPosition.x, escortPosition.y, 0);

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

    public void UpdateTarget()
    {
        float shortestDistance = Mathf.Infinity;
        GameObject nearestEnemy = null;
        foreach (GameObject enemy in missionManager.blackboard.enemies)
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
        foreach (GameObject bullet in missionManager.blackboard.bullets)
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
}
