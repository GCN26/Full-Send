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
    [System.NonSerialized] public float bulletSpeed;
    [System.NonSerialized] public int bulletDamage;
    [SerializeField] private bool shieldBullet;
    [SerializeField] private bool stunBullet;

    /// <summary>
    /// Sprite 0 is used when turret is idle.
    /// Sprites 1-n are used when firing 
    /// </summary>
    [SerializeField] private Sprite[] animationSprites;
    [SerializeField] private SpriteRenderer cannonRenderer;
    private int frameSet = 0;
    [SerializeField] private int frameSetCount;
    [SerializeField] private int frameCount;

    [System.NonSerialized] public float splashAOE = 5;
    [System.NonSerialized] public float stunBulletTime = 0;

    public override void Update()
    {
        base.Update();
        if (cannonRenderer != null) animateCannon(shootTimer * rateOfFire, frameCount);

        if (stunned)
        {
            stunFunc();
            return;
        }

        UpdateTarget();
        
        if (target != null && Vector3.Distance(this.transform.position,target.transform.position) <= range)
        {
            getFireDir(target.targetPos);
            shootTimer += Time.deltaTime;
        }
        else if (target == null)
        {
            getFireDir(targetlessDirection.position);
            shootTimer = 0;
        }
        else if(Vector3.Distance(this.transform.position, target.transform.position) > range)
        {
            target = null;
        }

        if (shootTimer >= 1 / rateOfFire)
        {
            shootTimer = 0 - fireCooldown;
            OnFire();

            frameSet++;
        }
        if (frameSet >= frameSetCount) frameSet = 0;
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
        //cannonPivot.transform.rotation = Quaternion.Lerp(currentRot, newRot, turnTimer);
        cannonPivot.transform.rotation = newRot;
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

        if(turretTypeStr == "Turret_Rocket")
        {
            RocketAOE bulletAOE = shotBullet.GetComponent<RocketAOE>();
            bulletAOE.bulletScript = shotBullet;
            bulletAOE.sizeAOE = splashAOE;
            shotBullet.damage = 1;
            bulletAOE.damage = bulletDamage;
        }
        if(turretTypeStr == "Turret_Stun")
        {
            StunBullet stunB = shotBullet.GetComponent<StunBullet>();
            stunB.bulletScript = shotBullet;
            stunB.stunTime = stunBulletTime;
            stunB.sizeAOE = splashAOE;
        }
        shotBullet.shootBullet(BulletScript.bulletTeam.Player, bulletDamage, direction, bulletSpeed, shieldBullet, stunBullet: this.stunBullet, stunTime: this.stunTime);
    }
    private void animateCannon(float fireTime, int frameCount)
    {
        cannonRenderer.sprite = animationSprites[Mathf.RoundToInt(fireTime*frameCount)+(frameSet*frameCount)];
        if (fireTime == 0) cannonRenderer.sprite = animationSprites[0];
    }

    public override void UpdateTarget()
    {
        bool stunCond = (turretTypeStr == "Turret_Stun" && target != null && target.stunned);

        if (target == null || stunCond)
        {
            float shortestDistance = Mathf.Infinity;
            EnemyBaseClass nearestEnemy = null;
            foreach (EnemyBaseClass enemy in GlobalBlackboard.blackboard.enemies)
            {
                if(enemy == null) continue;
                if (!enemy.targetable) continue;
                if (turretTypeStr == "Turret_Stun" && enemy.stunned) continue;
                //if (turretTypeStr == "Turret_AntiShield" && enemy.shield <= 0) continue;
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
