using UnityEngine;

public class AntiProjEnemy : EnemyBaseClass
{
    private float angle;

    [SerializeField]
    protected GameObject bullet;
    [SerializeField]
    protected float bulletSpeed;
    public int bulletDamage;
    public Transform targetBullet;

    private float shootTimer;
    [SerializeField] private float rateOfFire;
    [SerializeField] private float range;

    public override void Update()
    {
        base.Update();
        UpdateTargetProjectile();

        if (targetBullet != null)
        {
            getFireDir(targetBullet.position);
            shootTimer += Time.deltaTime;
        }
        else if (targetBullet == null)
        {
            //getFireDir(targetlessDirection.position);
            shootTimer = 0;
        }

        if (shootTimer >= 1 / rateOfFire)
        {
            shootTimer = 0;
            OnFire();
        }
    }
    public void getFireDir(Vector3 targetPos)
    {
        var heading = targetPos - this.transform.position;
        direction = heading / heading.magnitude;
        angle = Vector3.Angle(direction, Vector3.up) * -(heading.x / Mathf.Abs(heading.x));
        pivot.transform.localEulerAngles = new(0, 0, angle);
    }
    protected new void OnFire()
    {
        //base.OnFire();
        GameObject bulletGO = Instantiate(bullet, shootPoint.transform.position, shootPoint.transform.rotation);

        BulletAntiProjectile shotBullet = bulletGO.GetComponent<BulletAntiProjectile>();
        float spd = bulletSpeed;
        if (targetBullet.CompareTag("Hazard")) spd *= 2;
        shotBullet.shootBullet(BulletScript.bulletTeam.Player, bulletDamage, direction, spd);
        shotBullet.target = targetBullet;
    }

    public void UpdateTargetProjectile()
    {
        float shortestDistance = Mathf.Infinity;
        GameObject nearestEnemy = null;
        foreach (GameObject bullet in GlobalBlackboard.blackboard.allyBullets)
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
}
