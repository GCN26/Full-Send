using System.Collections;
using UnityEngine;

public class TurretTurret : TurretBaseClass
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
    [SerializeField]
    protected int bulletDamage;

    public override void Update()
    {
        base.Update();
        UpdateTarget();
        
        if (target != null)
        {
            getFireDir(target.transform.position);
            shootTimer += Time.deltaTime * turnSpeed;
        }
        else if (target == null)
        {
            getFireDir(targetlessDirection.position);
            shootTimer = 0;
        }

        if(shootTimer >= 1/rateOfFire)
        {
            shootTimer = 0-fireCooldown;
            OnFire();
        }
    }
    public void getFireDir(Vector3 targetPos)
    {
        turnTimer += Time.deltaTime;
        var heading = targetPos - this.transform.position;
        direction = heading / heading.magnitude;
        float angle;
        if (heading.x != 0) angle = Vector3.Angle(direction, Vector3.up) * -(heading.x / Mathf.Abs(heading.x));
        else if (heading.y != 0) angle = Vector3.Angle(direction, Vector3.up) * -(heading.y / Mathf.Abs(heading.y));
        else angle = Vector3.Angle(direction, Vector3.right);
        Quaternion newRot = Quaternion.Euler(0, 0, angle);
        if (target == null) currentRot = cannonPivot.transform.rotation;
        cannonPivot.transform.rotation = Quaternion.Lerp(currentRot, newRot, turnTimer);
    }
    IEnumerator changeTargetFireDir(Vector3 targetPos)
    {
        float timer = 0;

        var heading = targetPos - this.transform.position;
        angle = Vector3.Angle(direction, Vector3.up) * -(heading.x / Mathf.Abs(heading.x));

        Vector3 start = cannonPivot.transform.localEulerAngles;
        Vector3 end = new(0, 0, angle);

        while (timer < .2f)
        {
            direction = heading / heading.magnitude;
            cannonPivot.transform.localEulerAngles = Vector3.Lerp(start, end, timer * 4);
            timer += Time.deltaTime;
            yield return null;
        }
        cannonPivot.transform.localEulerAngles = end;
    }
    protected override void OnFire()
    {
        base.OnFire();
        GameObject bulletGO = Instantiate(bullet, shootPoint.transform.position, shootPoint.transform.rotation);
        GlobalBlackboard.blackboard.checkForAllyBullets();

        BulletScript shotBullet = bulletGO.GetComponent<BulletScript>();
        shotBullet.shootBullet(BulletScript.bulletTeam.Player, bulletDamage, direction, bulletSpeed);
    }

    public void upgradeDamage(int addDmg)
    {
        bulletDamage += addDmg;
    }

    public override void UpdateTarget()
    {
        if (target == null)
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
                turnTimer = 0;
                currentRot = cannonPivot.transform.rotation;
            }
            else
            {
                target = null;
            }
        }
    }
}
