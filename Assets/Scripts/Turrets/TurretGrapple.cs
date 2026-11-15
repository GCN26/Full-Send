using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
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
    [SerializeField]
    [System.NonSerialized] private float pullSpeed;
    private Coroutine pullCoroutine;
    private bool pullingEnemy;
    //List of targets - Min: 1, Max: 3
    [SerializeField]
    private List<GameObject> targets;

    public override void Update()
    {
        base.Update();
        if (stunned)
        {
            stunFunc();
            return;
        }

        UpdateTarget();

        if (target != null)
        {
            getFireDir(target.transform.position);
            pullTarget();
        }
        else if (target == null)
        {
            pullCoroutine = null;
            pullingEnemy = false;
            getFireDir(targetlessDirection.position);
        }
    }
    public void getFireDir(Vector3 targetPos)
    {
        var heading = targetPos - this.transform.position;
        direction = heading / heading.magnitude;
        angle = Vector3.Angle(direction, Vector3.up) * -(heading.x / Mathf.Abs(heading.x));
    }
    public void pullTarget()
    {
        if (target != null && pullCoroutine == null)
        {
            Debug.Log(target.name);
            pullCoroutine = StartCoroutine(pullEnemyEnumerator());
        }
    }
    public override void UpdateTarget()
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
            if (target != null) { target.canMove = true; }
            target = nearestEnemy;
            targetRB = target.GetComponent<Rigidbody2D>();
        }
        else
        {
            target = null;
        }
    }
    IEnumerator pullEnemyEnumerator()
    {;
        pullingEnemy = true;
        while (target != null && (transform.position-target.transform.position).sqrMagnitude > 1 && pullingEnemy)
        {
            target.canMove = false;
            //Move position of ship to new position
            target.transform.position = Vector3.MoveTowards(target.transform.position, transform.position, pullSpeed * Time.deltaTime);
            yield return null;
        }
        pullingEnemy = false;
        pullCoroutine = null;
    }
    protected override void turretDeath()
    {
        base.turretDeath();
        target.canMove = true;
    }
}
