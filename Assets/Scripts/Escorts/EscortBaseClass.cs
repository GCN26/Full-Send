using System.Collections;
using TMPro;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class EscortBaseClass : MonoBehaviour
{
    public MissionManager missionManager;
    public enum escortPlacementState
    {
        stationary,
        followPlayer
    }
    public escortPlacementState placementState;

    [SerializeField]
    [Range(0, 100)]
    private int health;

    public Vector2 escortPosition;

    public float range;
    public Transform target;

    public virtual void Update()
    {
        UpdateTarget();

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
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Bullet"))
        {
            BulletScript bullet = collision.GetComponent<BulletScript>();

            if (bullet.team == BulletScript.bulletTeam.Enemy)
            {
                health -= bullet.damage;

                Destroy(bullet.gameObject);
            }
        }
    }
    //Function will execute when escort's health is below or at zero.
    private void escortDeath()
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
    public virtual void OnFire()
    {

    }

    public void UpdateTarget()
    {
        float shortestDistance = Mathf.Infinity;
        GameObject nearestEnemy = null;
        foreach (GameObject enemy in missionManager.enemies)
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
}
