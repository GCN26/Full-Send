using UnityEngine;

public class TurretCannon : TurretBaseClass
{
    protected Vector3 direction;
    private float angle;
    [SerializeField]
    private GameObject cannonPivot;
    [SerializeField]
    protected GameObject shootPoint;

    [SerializeField]
    protected GameObject bullet;
    [System.NonSerialized] public float bulletSpeed = 1;
    [System.NonSerialized] public int bulletDamage = 1;
    [SerializeField] private bool shieldBullet;

    [SerializeField] private Sprite[] animationSprites;
    [SerializeField] private SpriteRenderer cannonRenderer;
    [SerializeField] private int frameCount;

    private GameObject trackBullet;
    [SerializeField] private GameObject beamPrefab;
    private GameObject beam;
    private float beamTimer;
    private float beamTimeMax = 3f;
    private bool stayOnSprite = false;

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

        if (target != null)
        {
            getFireDir(target.transform.position);
            shootTimer += Time.deltaTime;
        }
        else if (target == null)
        {
            turnTimer = 0;
            getFireDir(targetlessDirection.position);
            shootTimer -= Time.deltaTime;
            shootTimer = Mathf.Max(0, shootTimer);
        }

        if (shootTimer >= 1 / rateOfFire)
        {
            shootTimer = 0 - fireCooldown;
            OnFire();
        }

        if (beam != null)
        {
            beam.transform.localScale = new Vector3(1, Mathf.Abs(Vector3.Distance(trackBullet.transform.position, shootPoint.transform.position))*bulletSpeed, 1);
            beamTimer += Time.deltaTime;

            if(beamTimer >= beamTimeMax)
            {
                beamTimer = 0;
                Destroy(beam.gameObject);
                Destroy(trackBullet.gameObject);
                beam = null;
                shootTimer = 0;
            }

        }
        else
        {
            stayOnSprite = false;
        }
    }
    public void getFireDir(Vector3 targetPos)
    {
        turnTimer += Time.deltaTime*turnSpeed;
        var heading = targetPos - this.transform.position;
        direction = heading / heading.magnitude;
        float angle;
        if (heading.x != 0) angle = Vector3.Angle(direction, Vector3.up) * -(heading.x / Mathf.Abs(heading.x));
        else if (heading.y != 0) angle = Vector3.Angle(direction, Vector3.up) * -(heading.y / Mathf.Abs(heading.y));
        else angle = Vector3.Angle(direction, Vector3.right);
        Quaternion newRot = Quaternion.Euler(0, 0, angle);
        if (target == null) currentRot = cannonPivot.transform.rotation;
        cannonPivot.transform.rotation = Quaternion.Lerp(currentRot, newRot,turnTimer);
        //cannonPivot.transform.rotation = newRot;
    }
    protected override void OnFire()
    {
        if (beam == null)
        {
            stayOnSprite = true;

            base.OnFire();
            GameObject bulletGO = Instantiate(bullet, shootPoint.transform.position, shootPoint.transform.rotation);
            GlobalBlackboard.blackboard.checkForAllyBullets();

            BulletScript shotBullet = bulletGO.GetComponent<BulletScript>();
            shotBullet.shootBullet(BulletScript.bulletTeam.Player, bulletDamage, direction, bulletSpeed);
            trackBullet = shotBullet.gameObject;

            beam = Instantiate(beamPrefab, shootPoint.transform.position, shootPoint.transform.rotation);
            beam.transform.SetParent(cannonPivot.transform);
        }
    }
    private void animateCannon(float fireTime, int frameCount)
    {
        cannonRenderer.sprite = animationSprites[Mathf.RoundToInt(fireTime * frameCount)];
        if (fireTime == 0) cannonRenderer.sprite = animationSprites[0];
        if (stayOnSprite) cannonRenderer.sprite = animationSprites[7];
    }
    public override void UpdateTarget()
    {
        if (target == null)
        {
            turnTimer = 0;
            float shortestDistance = Mathf.Infinity;
            EnemyBaseClass nearestEnemy = null;
            foreach (EnemyBaseClass enemy in GlobalBlackboard.blackboard.enemies)
            {
                if (!enemy.targetable) continue;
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
