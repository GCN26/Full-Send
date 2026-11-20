using UnityEngine;

public class TurretShieldBreaker : TurretBaseClass
{
    protected Vector3 direction;
    private float angle;
    [SerializeField]
    private GameObject cannonPivot;
    [SerializeField]
    protected GameObject shootPoint;

    /// <summary>
    /// Sprite 0 is used when turret is idle.
    /// Sprites 1-n are used when firing 
    /// </summary>
    [SerializeField] private Sprite[] animationSprites;
    [SerializeField] private SpriteRenderer cannonRenderer;
    [SerializeField] private int frameCount;

    public ShieldDamageArea damageArea;
    private void Start()
    {
        fireCooldown = 1;
    }
    public override void Update()
    {
        base.Update();
        if (cannonRenderer != null)
        {
            animateCannon(shootTimer * rateOfFire, frameCount);
            cannonRenderer.sprite = animationSprites[damageArea.currentIndex];
        }

        if (stunned)
        {
            stunFunc();
            return;
        }

        UpdateTarget();

        if(target != null && target.shield <= 0 && damageArea.currentIndex == 0)
        {
            target = null;
        }

        if (target != null && Vector3.Distance(this.transform.position, target.transform.position) <= range)
        {
            getFireDir(target.transform.position);
            shootTimer += Time.deltaTime;
        }
        else if (target == null)
        {
            getFireDir(targetlessDirection.position);
            shootTimer = 0;
        }
        else if (Vector3.Distance(this.transform.position, target.transform.position) > range)
        {
            target = null;
        }

        if (shootTimer >= 1 / rateOfFire)
        {
            shootTimer = 0 - fireCooldown;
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
        //cannonPivot.transform.rotation = Quaternion.Lerp(currentRot, newRot, turnTimer);
        cannonPivot.transform.rotation = newRot;
    }
    protected override void OnFire()
    {
        base.OnFire();
        //GameObject bulletGO = Instantiate(bullet, shootPoint.transform.position, shootPoint.transform.rotation);
        GlobalBlackboard.blackboard.checkForAllyBullets();

        damageArea.chargeFunc(4);
    }
    private void animateCannon(float fireTime, int frameCount)
    {
        //cannonRenderer.sprite = animationSprites[Mathf.RoundToInt(fireTime * frameCount)];
        damageArea.chargeFunc(Mathf.RoundToInt(fireTime * 4));
        if (fireTime == 0) cannonRenderer.sprite = animationSprites[0];
    }

    public override void UpdateTarget()
    {
        if (target == null)
        {
            float shortestDistance = Mathf.Infinity;
            EnemyBaseClass nearestEnemy = null;
            foreach (EnemyBaseClass enemy in GlobalBlackboard.blackboard.enemies)
            {
                if (enemy == null) continue;
                if (!enemy.targetable) continue;
                if (enemy.shield <= 0) continue;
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