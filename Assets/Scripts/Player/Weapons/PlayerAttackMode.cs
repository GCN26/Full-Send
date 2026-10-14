using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.GraphicsBuffer;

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

    void Start()
    {
        if (rateOfFire <= 0) rateOfFire = 1;
    }

    void Update()
    {
        ////reticle.transform.position = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        ////reticle.transform.position = new(reticle.transform.position.x, reticle.transform.position.y, 0);

        ////Slow down turing speed
        //var heading = reticle.transform.position - player.playerObject.transform.position;
        //direction = heading / heading.magnitude;

        //if (heading.x != 0) angle = Vector3.Angle(direction, Vector3.up) * -(heading.x / Mathf.Abs(heading.x));
        //else if (heading.y != 0) angle = Vector3.Angle(direction, Vector3.up) * -(heading.y / Mathf.Abs(heading.y));
        //else angle = Vector3.Angle(direction, Vector3.right);
        //    cannonPivot.transform.localEulerAngles = new(0, 0, angle);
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
    public void OnFire()
    {
<<<<<<< Updated upstream
        if (this.enabled && fireAction.performed)
=======
        if (this.enabled && Time.timeScale != 0)
>>>>>>> Stashed changes
        {
            GameObject bulletGO = Instantiate(bullet, shootPoint.transform.position, shootPoint.transform.rotation);
            GlobalBlackboard.blackboard.checkForAllyBullets();
            BulletScript shotBullet = bulletGO.GetComponent<BulletScript>();
            shotBullet.shootBullet(BulletScript.bulletTeam.Player, bulletDamage, direction, bulletSpeed);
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
        if(target == null) currentRot = cannonPivot.transform.rotation;
        cannonPivot.transform.rotation = Quaternion.Lerp(currentRot, newRot, turnTimer);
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
