using System.Collections;
using UnityEngine;

public class TurretGrapple : TurretBaseClass
{
    protected Vector3 direction;
    private float angle;
    [SerializeField]
    private GameObject cannonPivot;
    [SerializeField]
    protected GameObject shootPoint;
    private Rigidbody2D targetRB;

    public override void Update()
    {
        base.Update();
        UpdateTarget();

        if (target != null)
        {
            getFireDir(target.position);
            pullTarget();
        }
        else if (target == null)
        {
            getFireDir(targetlessDirection.position);
        }
    }
    public void getFireDir(Vector3 targetPos)
    {
        var heading = targetPos - this.transform.position;
        direction = heading / heading.magnitude;
        angle = Vector3.Angle(direction, Vector3.up) * -(heading.x / Mathf.Abs(heading.x));
        //cannonPivot.transform.localEulerAngles = new(0, 0, angle);
    }
    public void pullTarget()
    {
        if (target != null)
        {
            Vector3 targetPos = this.transform.position + direction.normalized;
            target.position = Vector3.Lerp(target.position, targetPos, .5f);
        }
    }
    public override void UpdateTarget()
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
            targetRB = target.GetComponent<Rigidbody2D>();
        }
        else
        {
            target = null;
        }
    }
}
