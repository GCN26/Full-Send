using FMODUnity;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class TurretBaseClass : MonoBehaviour
{
    /// <summary>
    /// Reference to index of ShipCard in deck
    /// </summary>
    public int turretIndex;
    public string turretTypeStr;
    protected MissionManager missionManager;
    public enum turretPlacementState
    {
        stationary,
        followPlayer,
        harvester
    }
    [System.NonSerialized] public turretPlacementState placementState;

    [SerializeField]
    [Range(0, 100)]
    public int health;
    [SerializeField]
    [Range(0, 100)]
    public int maxHealth;

    [System.NonSerialized] public Vector2Int turretPosition;

    [System.NonSerialized] public EnemyBaseClass target;

    [System.NonSerialized] public float range;
    [System.NonSerialized] public float baseRange;

    [System.NonSerialized] public float rateOfFire;
    [System.NonSerialized] public float baseROF;

    [System.NonSerialized] public int targetCount = 1;

    [SerializeField]
    protected Transform targetlessDirection;
    protected float shootTimer;
    protected float fireCooldown;

    [SerializeField]
    protected SplashDamage explosion;

    protected float turnTimer;
    protected Quaternion currentRot;
    public float turnSpeed = 1;

    [SerializeField] private Slider healthBar;
    private float hpLerpTimer;
    private bool tookDamage;
    private int currentHP;

    [SerializeField] protected bool stunned;
    public float stunTime = 0;
    public GameObject stunEffect;

    private Vector3 spawnOffset = new(25,0,0);
    private Vector3 spawnPos;

    [System.NonSerialized] public bool spawnProc = true;
    protected bool spawned = false;

    public Sprite[] allyShipSprites;
    public SpriteRenderer sprRender;

    [SerializeField] private EventReference deathSounds;
    [SerializeField] protected EventReference fireSounds; //Don't use other sounds for firing apart from these!

    [SerializeField] private MoneySpent damageNumbers;

    protected virtual void OnEnable()
    {
        missionManager = GameObject.FindGameObjectWithTag("MissionManager").GetComponent<MissionManager>();
        if (spawnProc)
        {
            spawnPos = transform.position;
            transform.position -= spawnOffset;
        }
        health = maxHealth;
        baseRange = range;
        if (rateOfFire <= 0) rateOfFire = 1;
    }
    public virtual void Update()
    {
        //Most update stuff in the base class relates to either enemy spawning, player ship placement, and health.
        //Specific functions for turret types should be done in their own child class as opposed to here.
        if (spawnProc)
        {
            if (turretPosition != new Vector2(transform.position.x, transform.position.y) && !spawned)
            {
                StartCoroutine(LerpShipToPos(.15f));
                spawnProc = false;
                spawned = true;
            }
        }
        else
        {
            if (!spawned)
            {
                transform.position = spawnPos;
                spawned = true;
            }
        }

        //if(placementState != turretPlacementState.followPlayer)
        //{
        //    float yVec = GlobalBlackboard.blackboard.playerObject.movementVector.y;

        //    if (yVec == 0) sprRender.sprite = allyShipSprites[0];
        //    else if (yVec > 0) sprRender.sprite = allyShipSprites[1];
        //    else if (yVec < 0) sprRender.sprite = allyShipSprites[2];
        //}
        if(placementState == turretPlacementState.followPlayer)
        {
            sprRender.enabled = false;
        }
        

        if (hpLerpTimer < 1.5 && tookDamage)
        {
            hpLerpTimer += Time.deltaTime;
            healthBar.gameObject.SetActive(true);
            healthBar.value = Mathf.Lerp(currentHP, health, hpLerpTimer) / maxHealth;
        }
        else if (hpLerpTimer >= 1.5 && tookDamage)
        {
            tookDamage = false;
            healthBar.gameObject.SetActive(false);
        }

        if(placementState == turretPlacementState.followPlayer)
        {
            range = baseRange * 2;
        }
        if (health <= 0)
        {
            turretDeath();
        }
        // Running stunFunc in the base update script will not impact any overriding functions.
        // Because of this and to prevent any issues related to a separate function taking the role of update,
        // stunning will be included in every update function of the child classes.
        //if (stunned)
        //{
        //    stunFunc();
        //}
    }
    public virtual void stunFunc()
    {
        if(stunTime > 0)
        {
            stunEffect.SetActive(true);
            stunTime -= Time.deltaTime;
            return;
        }
        else
        {
            stunEffect.SetActive(false);
            stunTime = 0;
            stunned = false;
        }
    }

    // Functions related to incoming attacks
    public void TakeDamage(int damage)
    {
        tookDamage = true;
        hpLerpTimer = 0;
        currentHP = health;



        health -= damage;
        health = Mathf.Max(health, 0);

        showDamageTaken(damage);
    }
    public void Heal(int amount)
    {
        tookDamage = true;
        hpLerpTimer = 0;
        currentHP = health;

        health += amount;
        health = Mathf.Min(health, maxHealth);

        showHealNumbers(amount);
    }
    public void GetStunned(float timeAmt)
    {
        shootTimer = 0;
        stunTime += timeAmt;
        if (stunTime > 0) stunned = true;
    }
    public void showDamageTaken(int damage)
    {
        MoneySpent money = Instantiate(damageNumbers, this.transform.position + new Vector3(Random.Range(-0.5f, 0.5f), 0.5f,0), Quaternion.identity);
        money.setText(damage.ToString(), Color.red);
        money.textDisplay.fontSize *= 2;
    }
    public void showHealNumbers(int damage)
    {
        MoneySpent money = Instantiate(damageNumbers, this.transform.position + new Vector3(Random.Range(-0.5f, 0.5f), 0.5f, 0), Quaternion.identity);
        money.setText(damage.ToString(), Color.green);
        money.textDisplay.fontSize *= 2;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("EnemyBullet"))
        {
            BulletScript bullet = collision.GetComponent<BulletScript>();

            if (bullet.team == BulletScript.bulletTeam.Enemy)
            {
                if (!bullet.stunBullet)
                {
                    TakeDamage(bullet.damage);
                }
                else
                {
                    Debug.Log("A");
                    GetStunned(1);
                }
                if (bullet.hitFunc != null) bullet.hitFunc();
                Destroy(bullet.gameObject);
            }
        }
        else if (collision.CompareTag("Hazard"))
        {
            TakeDamage(maxHealth/2);
        }
        else if (collision.CompareTag("Hazard_Comet"))
        {
            GetStunned(1.5f);
        }
    }
    protected virtual void turretDeath()
    {
        SplashDamage kaboom = Instantiate(explosion, transform.position, transform.rotation);
        kaboom.transform.localScale = transform.localScale * 2f;
        CameraShake.instance.shakeCamera(.3f, .4f);
        FMODSFXManager.instance.PlayOneShot(deathSounds, transform.position);

        GlobalBlackboard.blackboard.turrets.Remove(this);
        //GlobalBlackboard.blackboard.indexTurrets();

        GlobalBlackboard.shipDeck[turretIndex].dead = true;


        Destroy(gameObject);
        return;
    }

    //Functions related to attacking
    protected virtual void OnFire()
    {
        if(!fireSounds.IsNull) FMODSFXManager.instance.PlayOneShot(fireSounds, transform.position);
    }

    public virtual void UpdateTarget()
    {
        if (target == null)
        {
            float shortestDistance = Mathf.Infinity;
            EnemyBaseClass nearestEnemy = null;
            foreach (EnemyBaseClass enemy in GlobalBlackboard.blackboard.enemies)
            {
                if(!enemy.targetable) continue;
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
                //currentRot = cannonPivot.transform.rotation;
            }
            else
            {
                target = null;
            }
        }
    }
    //Functions related to movement
    public bool checkForCollision(Vector2Int direction)
    {
        Vector2 dir = direction + new Vector2Int(turretPosition.x,turretPosition.y);
        Collider2D intersecting = Physics2D.OverlapBox(dir, new(.5f, .5f), 0);
        if (intersecting != null && intersecting.CompareTag("Turret") && intersecting.GetComponent<TurretBaseClass>().placementState == TurretBaseClass.turretPlacementState.stationary)
        {
            return false;
        }
        return true;
    }
    IEnumerator LerpShipToPos(float duration)
    {
        float timer = 0;
        Vector3 start = this.transform.position;
        Vector3 end = new Vector3(turretPosition.x, turretPosition.y, 0);

        while (timer < duration)
        {
            transform.position = Vector3.Lerp(start, end, timer / duration);
            timer += Time.deltaTime;
            yield return null;
        }
        transform.position = end;
    }
    private void OnMouseOver()
    {
        healthBar.gameObject.SetActive(true);
    }
    private void OnMouseExit()
    {
        healthBar.gameObject.SetActive(false);
    }
}
