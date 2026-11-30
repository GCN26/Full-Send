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

    [System.NonSerialized] public int bulletDamage;
    [System.NonSerialized] public Transform targetBullet;

    public List<Transform> targets = new();
    public LineRenderer linePrefab;

    [SerializeField] private Sprite[] animationSprites;
    [SerializeField] private SpriteRenderer cannonRenderer;
    [SerializeField] private int frameCount;
    public override void Update()
    {
        base.Update();
        animateCannon(shootTimer * rateOfFire, frameCount);
        if (stunned)
        {
            stunFunc();
            return;
        }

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
        base.OnFire();
        //GameObject bulletGO = Instantiate(bullet, targetBullet.transform.position, shootPoint.transform.rotation);

        //BulletAntiProjectile shotBullet = bulletGO.GetComponent<BulletAntiProjectile>();
        //float spd = bulletSpeed;
        //if (targetBullet.CompareTag("Hazard")) spd *= 2;
        //shotBullet.shootBullet(BulletScript.bulletTeam.Player, bulletDamage, direction, spd);
        //shotBullet.target = targetBullet;
        LineRenderer line = Instantiate(linePrefab);
        line.transform.position = Vector3.zero;

        if (targetBullet != null)
        {
            targets.Add(targetBullet);
            if(targetCount > 1) UpdateTargetTargetProjectile(targetBullet.gameObject);

            Debug.Log(targets.Count);
            line.positionCount = targets.Count + 1;

            line.SetPosition(0, shootPoint.transform.position);
            for (int i = 0; i < targets.Count; i++)
            {
                line.SetPosition(i + 1, targets[i].position);
            }

            foreach(var thisBullet in targets)
            {
                if (thisBullet.CompareTag("EnemyBullet")) Destroy(thisBullet.gameObject);
                else if (thisBullet.CompareTag("Hazard")) thisBullet.GetComponent<DebrisScript>().takeDmg(bulletDamage);
                else if (thisBullet.CompareTag("Hazard_Comet")) thisBullet.GetComponent<DebrisScript>().takeDmg(bulletDamage);
            }

            targets.Clear();
        }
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
        Debug.Log("Loop:" + loop + ", targetCount: " + targetCount);
        if (loop < targetCount - 1)
        {
            if (prevBullets == null) prevBullets = new GameObject[0];

            GameObject[] pBarray = new GameObject[Mathf.Max(1, prevBullets.Length+1)];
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

                float distanceToEnemy = Vector3.Distance(currentBullet.transform.position, bullet.transform.position);
                if (distanceToEnemy < shortestDistance && currentBullet != bullet && !pBarray.Contains(bullet))
                {
                    shortestDistance = distanceToEnemy;
                    nearestEnemy = bullet;
                }
            }

            if (nearestEnemy != null && shortestDistance <= range) //NOTE - Replace magic number
            {
                //targetBullet = nearestEnemy.transform;
                targets.Add(nearestEnemy.transform);
                UpdateTargetTargetProjectile(nearestEnemy, loop + 1, pBarray);
            }
            else
            {
                targetBullet = null;
            }
        }
    }
    private void animateCannon(float fireTime, int frameCount)
    {
        fireTime = Mathf.Max(fireTime, 0);
        cannonRenderer.sprite = animationSprites[Mathf.RoundToInt(fireTime * frameCount)];
        if (fireTime == 0) cannonRenderer.sprite = animationSprites[0];
    }
}
