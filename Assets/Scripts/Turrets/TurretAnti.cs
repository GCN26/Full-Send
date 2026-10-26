using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TurretAnti : TurretBaseClass
{
    protected Vector3 direction;
    private float angle;
    [SerializeField]
    private GameObject cannonPivot;
    [SerializeField]
    protected GameObject shootPoint;

    [SerializeField]
    protected GameObject bullet;
    [SerializeField]
    protected float bulletSpeed;
    public int bulletDamage;
    public Transform targetBullet;

    public int targetCount = 1;

    public List<Transform> targets = new();
    public LineRenderer linePrefab;
    public override void Update()
    {
        base.Update();
        UpdateTargetProjectile();

        if (targetBullet != null)
        {
            //getFireDir(targetBullet.position);
            shootTimer += Time.deltaTime;
        }
        else if (targetBullet == null)
        {
            //getFireDir(targetlessDirection.position);
            shootTimer = 0;
        }

        if (shootTimer >= 1 / rateOfFire)
        {
            shootTimer = 0 - fireCooldown;
            OnFire();
        }
    }
    public void getFireDir(Vector3 targetPos)
    {
        var heading = targetPos - this.transform.position;
        direction = heading / heading.magnitude;
        angle = Vector3.Angle(direction, Vector3.up) * -(heading.x / Mathf.Abs(heading.x));
        cannonPivot.transform.localEulerAngles = new(0, 0, angle);
    }
    protected override void OnFire()
    {
        //base.OnFire();
        //GameObject bulletGO = Instantiate(bullet, targetBullet.transform.position, shootPoint.transform.rotation);

        //BulletAntiProjectile shotBullet = bulletGO.GetComponent<BulletAntiProjectile>();
        //float spd = bulletSpeed;
        //if (targetBullet.CompareTag("Hazard")) spd *= 2;
        //shotBullet.shootBullet(BulletScript.bulletTeam.Player, bulletDamage, direction, spd);
        //shotBullet.target = targetBullet;
        LineRenderer line = Instantiate(linePrefab);
        targets.Add(targetBullet);
        UpdateTargetTargetProjectile(targetBullet.gameObject);
        Debug.Log(targets.Count);
        line.positionCount = targets.Count + 1;
        line.SetPosition(0, this.gameObject.transform.position);
        for (int i = 0; i < targets.Count; i++)
        {
            line.SetPosition(i+1, targets[i].transform.position);
        }
        targets.Clear();
    }
    public void UpdateTargetProjectile()
    {
        float shortestDistance = Mathf.Infinity;
        GameObject nearestEnemy = null;
        foreach (GameObject bullet in GlobalBlackboard.blackboard.antiTargets)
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
            targetBullet = nearestEnemy.transform;
        }
        else
        {
            targetBullet = null;
        }
    }
    public void UpdateTargetTargetProjectile(GameObject currentBullet, int loop = 0, GameObject[] prevBullets = null)
    {
        if (loop < targetCount - 1)
        {
            GameObject[] pBarray = new GameObject[Mathf.Max(1, prevBullets.Length)];
            for (int i = 0; i < prevBullets.Length - 1; i++)
            {
                pBarray[i] = prevBullets[i];
            }
            pBarray[pBarray.Length - 1] = currentBullet;

            float shortestDistance = Mathf.Infinity;
            GameObject nearestEnemy = null;
            foreach (GameObject bullet in GlobalBlackboard.blackboard.antiTargets)
            {
                //If this bullet has already been hit, skip
                if (pBarray.Contains(bullet)) continue;

                float distanceToEnemy = Vector3.Distance(currentBullet.transform.position, bullet.transform.position);
                if (distanceToEnemy < shortestDistance)
                {
                    shortestDistance = distanceToEnemy;
                    nearestEnemy = bullet;
                }
            }

            if (nearestEnemy != null && shortestDistance <= range / 2) //NOTE - Replace magic number
            {
                //targetBullet = nearestEnemy.transform;
                targets.Add(targetBullet);
                UpdateTargetTargetProjectile(targetBullet.gameObject, loop + 1, pBarray);
            }
            else
            {
                targetBullet = null;
            }
        }
    }
}
