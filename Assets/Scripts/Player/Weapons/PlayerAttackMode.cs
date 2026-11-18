using FMODUnity;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttackMode : MonoBehaviour
{
    public PlayerMovement player;

    //Aiming Related 
    public Reticle reticle;
    public Vector3 direction;
    public float angle;
    public GameObject cannonPivot;
    public GameObject shootPoint;

    [SerializeField]
    private GameObject bullet;
    [SerializeField]
    [Range(0f, 25f)]
    private float bulletSpeed;
    [SerializeField]
    [Range(0f, 10f)]
    private int bulletDamage;

    public PlayerWeaponBaseClass weapon;
    public PlayerWeaponAR weapon_AR = new();
    public PlayerWeaponSniper weapon_Sniper = new();


    [SerializeField]
    protected float range;
    public EnemyBaseClass target;

    [SerializeField]
    protected Transform targetlessDirection;
    [SerializeField]
    protected float rateOfFire;
    [SerializeField]
    protected float shootTimer;
    [SerializeField]
    protected float fireCooldown;

    private float turnTimer;
    private Quaternion currentRot;
    [SerializeField] protected EventReference fireSounds;
    void Start()
    {
        
    }

    void Update()
    {
        UpdateTarget();

        if (target != null)
        {
            getFireDir(target.transform.position);
            shootTimer += Time.deltaTime;
        }
        else if (target == null)
        {
            getFireDir(targetlessDirection.position);
            shootTimer = 0;
        }

        if (shootTimer >= 1 / rateOfFire)
        {
            shootTimer = 0 - fireCooldown;
            OnFire();
        }
    }
    public virtual void UpdateTarget()
    {
        if (target == null)
        {
            float shortestDistance = Mathf.Infinity;
            EnemyBaseClass nearestEnemy = null;
            foreach (EnemyBaseClass enemy in GlobalBlackboard.blackboard.enemies)
            {
                if (enemy == null) continue;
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
    public void getFireDir(Vector3 targetPos)
    {
        turnTimer += Time.deltaTime;
        var heading = targetPos - cannonPivot.transform.position;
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
    public void OnFire()
    {
        if (this.enabled && Time.timeScale != 0)
        {
            GameObject bulletGO = Instantiate(bullet, shootPoint.transform.position, shootPoint.transform.rotation);
            GlobalBlackboard.blackboard.checkForAllyBullets();
            BulletScript shotBullet = bulletGO.GetComponent<BulletScript>();
            shotBullet.shootBullet(BulletScript.bulletTeam.Player, bulletDamage, direction, bulletSpeed);
            if (!fireSounds.IsNull) FMODSFXManager.instance.PlayOneShot(fireSounds, transform.position);
        }
    }

    public void OnWeaponSwitch(PlayerWeaponBaseClass newWeapon)
    {
        weapon = newWeapon;
        bulletDamage = weapon.damage;
        bulletSpeed = weapon.bulletSpeed;
    }
    public void SwitchToAR()
    {
        weapon_AR.OnSwitch(this);
    }
    public void SwitchToSniper()
    {
        weapon_Sniper.OnSwitch(this);
    }
}
