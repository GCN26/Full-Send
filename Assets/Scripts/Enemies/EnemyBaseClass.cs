using System.Collections;
using Unity.Behavior;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class EnemyBaseClass : MonoBehaviour
{
    public Blackboard blackboard;
    public MissionManager manager;

    public GameObject cannonPivot;
    public SpriteRenderer shipSprite, cannonSprite;
    public GameObject targetTurret;

    [SerializeField] protected Transform shootPoint;

    public Sprite[] enemyShipSprites; //0 = idle, 1 = moving up, 2 = moving down;
    [SerializeField] protected Sprite[] enemySpritesAT, enemySpritesS, enemySpritesWS; 

    [SerializeField]
    protected SplashDamage explosion;
    public enum EnemyState
    {
        spawning,
        attack,
        fleeRight
    }
    public EnemyState enemyState;

    //Movement
    [SerializeField] private Vector3 spawnOffset;
    private Vector3 spawnPosition;
    private Vector3 movePos, currentPos, prevPos;
    [SerializeField] private Vector3 followOffset;
    public Vector3 targetPos;
    private bool enemyMoving;
    [SerializeField] private float moveSpeed = 1;
    private float tempMoveSpeed;

    public bool canMove = true;

    public bool stunned = false;
    public float stunTime = 0;
    public GameObject stunEffect;

    public Coroutine moveCoroutine = null;

    [SerializeField] [Range(0, 100)] private int health;
    [SerializeField]
    [Range(0, 50)] public int shield;

    [SerializeField] protected GameObject bullet;
    [SerializeField] protected int bulletDamage;
    [SerializeField] protected float bulletSpeed;
    [SerializeField] protected float range = 5;
    public Vector3 direction;

    [SerializeField] protected Transform targetlessDirection;
    [SerializeField] protected float shootTimer;
    [SerializeField] protected float rateOfFire = 1;

    [SerializeField] ScrapBurst scrapObject;

    [SerializeField] private FMODUnity.EventReference deathSounds;
    [SerializeField] protected FMODUnity.EventReference fireSounds;

    [SerializeField] private GameObject shieldObject;
    [SerializeField] private MoneySpent damageNumbers;

    private float dotTimer = 0;
    private float actualDamageTimerCheck = 0;
    private readonly float dotRate = 0.25f;//Every 0.25 seconds, an enemy afflicted by Damage Over Time will take damage
    public int dotDamage = 1;

    public bool targetable; // True if on camera, false otherwise.

    void Start()
    {
        enemyState = EnemyState.spawning;
        spawnPosition = transform.position;
        transform.position += spawnOffset;

        targetPos = transform.position;

        blackboard = GlobalBlackboard.blackboard;
        
        manager = FindFirstObjectByType<MissionManager>();
        switch (manager.currentMission.faction)
        {
            case 0: enemyShipSprites = enemySpritesAT; break;
            case 1: enemyShipSprites = enemySpritesS; break;
            case 2: enemyShipSprites = enemySpritesWS; break;
        }
        if (enemyShipSprites.Length > 0) shipSprite.sprite = enemyShipSprites[0];
    }

    public virtual void Update()
    {
        if (!targetable)
        {
            targetable = (transform.position.x > blackboard.worldClamps.z && transform.position.x < blackboard.worldClamps.x && transform.position.y < blackboard.worldClamps.y && transform.position.y > blackboard.worldClamps.w);
        }
        if (dotTimer > 0)
        {
            dotTimer -= Time.deltaTime;
            actualDamageTimerCheck += Time.deltaTime;
            if(actualDamageTimerCheck >= dotRate)
            {
                actualDamageTimerCheck = 0;
                TakeDamage(dotDamage);
            }
        }
        else
        {
            dotTimer = 0;
            actualDamageTimerCheck = 0;
        }
        if (health <= 0)
        {
            enemyDeath();
        }
        switch (enemyState)
        {
            case EnemyState.attack:
                UpdateTarget();
                moveToTarget();
                    break;
            case EnemyState.spawning:
                if (moveCoroutine == null && tempMoveSpeed == 0)
                {
                    tempMoveSpeed = moveSpeed;
                    moveSpeed = moveSpeed *3;
                    moveCoroutine = StartCoroutine(moveShip(spawnOffset*-1, transform.position));
                }
                else if ((spawnPosition - transform.position).sqrMagnitude <= Mathf.Epsilon)
                {
                    moveSpeed = tempMoveSpeed;
                    enemyState = EnemyState.attack;
                }
                    break;
            case EnemyState.fleeRight:
                break;
        }
        shieldObject.SetActive(shield > 0);
    }

    protected void moveToTarget()
    {
        if(targetTurret != null && !enemyMoving)
        {
            Vector3 direction = targetTurret.transform.position - this.transform.position;
            if (direction.y > 0)
            {
                //If Enemy is below turret

                followOffset = new Vector3(0, -2, 0);
            }
            else if(direction.y < 0)
            {
                //If Enemy is above turret
                followOffset = new Vector3(0, 2, 0);
            }
            else
            {
                //If Enemy is on same Y coord as turret, look at x
                if (direction.x > 0)
                {
                    //If Enemy is left of turret
                    followOffset = new Vector3(-2, 0, 0);

                }
                else if (direction.x < 0)
                {
                    //If Enemy is right of turret
                    followOffset = new Vector3(2, 0, 0);
                }
                else
                {
                    followOffset = Vector3.zero;
                }

            }
            direction = (targetTurret.transform.position + followOffset) - this.transform.position;

            //direction = new Vector3(direction.x / Mathf.Abs(direction.x), direction.y / Mathf.Abs(direction.y), 0);
            direction.Normalize();
            direction = new Vector3(Mathf.RoundToInt(direction.x), Mathf.RoundToInt(direction.y), 0);
            if (!checkForCollision(Vector2.zero)) direction += new Vector3(Random.Range(-1, 2), Random.Range(-1, 2), 0);
            if(moveCoroutine == null) moveCoroutine = StartCoroutine(moveShip(direction, this.transform.position));
        }
    }

    IEnumerator moveShip(Vector3 moveVec, Vector3 currentPos)
    {
        enemyMoving = true;
        prevPos = currentPos;
        if (!checkForCollision(new Vector2(moveVec.x, moveVec.y)))
        {
            if (!checkForCollision(new Vector2(moveVec.x, 0))) moveVec.x = 0;
            if (!checkForCollision(new Vector2(0, moveVec.y))) moveVec.y = 0;
        }
        if (moveVec.x == 0 && moveVec.y == 0) enemyMoving = false;

        Vector3Int newMoveVec = new Vector3Int((int)moveVec.x, (int)moveVec.y, 0) + new Vector3Int((int)currentPos.x, (int)currentPos.y, 0);
        targetPos = newMoveVec;

        while ((newMoveVec - transform.position).sqrMagnitude > Mathf.Epsilon && enemyMoving)
        {
            if (!stunned || enemyState == EnemyState.spawning)
            {
                AnimateEnemy(moveVec.y);
                //Move position of ship to new position
                transform.position = Vector3.MoveTowards(transform.position, newMoveVec, moveSpeed * Time.deltaTime);
                //Debug.Log(newMoveVec);
            }
            yield return null;
        }

        if (enemyMoving)
        {
            transform.position = newMoveVec;
            prevPos = transform.position;
            this.currentPos = new((int)transform.position.x, (int)transform.position.y);
        }
        else
        {
            transform.position = prevPos;
            this.currentPos = new((int)transform.position.x, (int)transform.position.y);
        }
        enemyMoving = false;
        moveCoroutine = null;
    }
    private bool checkForCollision(Vector2 direction)
    {
        Vector2 dir = direction + new Vector2((int)transform.position.x, (int)transform.position.y);
        Collider2D[] intersectingArr = Physics2D.OverlapBoxAll(dir, new(.5f, .5f), 0);
        //Checks to see if movement in specified direction will collide with a stationary turret. If it does, prevent moving.
        foreach (Collider2D intersecting in intersectingArr)
        {
            if (intersecting != null && intersecting.CompareTag("Enemy") && intersecting.gameObject != this.gameObject)
            {
                return false;
            }
        }
        return true;
    }
    public virtual void UpdateTarget()
    {
        if (targetTurret == null)
        {
            float shortestDistance = Mathf.Infinity;
            GameObject nearestEnemy = null;
            foreach (TurretBaseClass enemy in GlobalBlackboard.blackboard.turrets)
            {
                float distanceToEnemy = Vector3.Distance(transform.position, enemy.transform.position);
                if (distanceToEnemy < shortestDistance)
                {
                    shortestDistance = distanceToEnemy;
                    nearestEnemy = enemy.gameObject;
                }
            }
            if (blackboard.playerObject != null && Vector3.Distance(transform.position, blackboard.playerObject.transform.position) < shortestDistance)
            {
                shortestDistance = Vector3.Distance(transform.position, blackboard.playerObject.transform.position);
                nearestEnemy = blackboard.playerObject.gameObject;
            }

            if (nearestEnemy != null)
            {
                targetTurret = nearestEnemy.gameObject;
                //turnTimer = 0;
                //currentRot = cannonPivot.transform.rotation;
            }
            else
            {
                targetTurret = null;
            }
        }
    }
    private void enemyDeath()
    {
        SplashDamage kaboom = Instantiate(explosion, transform.position, transform.rotation);
        kaboom.transform.localScale = transform.localScale * 2f;
        FMODSFXManager.instance.PlayOneShot(deathSounds, transform.position);
        CameraShake.instance.shakeCamera(.1f, .1f);

        GlobalBlackboard.blackboard.kills++;
        GlobalBlackboard.blackboard.enemies.Remove(this);
        dropScrap();
        Destroy(gameObject);
        return;
    }
    public void dropScrap()
    {
        ScrapBurst s1 = Instantiate(scrapObject, transform.position, Quaternion.identity);
        s1.direction = new Vector2(0, 1);
        ScrapBurst s2 = Instantiate(scrapObject, transform.position, Quaternion.identity);
        s2.direction = new Vector2(.7f, -.7f);
        ScrapBurst s3 = Instantiate(scrapObject, transform.position, Quaternion.identity);
        s3.direction = new Vector2(-.7f, -.7f);
        blackboard.updateScrapObjects();
    }
    public virtual void OnFire()
    {
        GameObject bulletGO = Instantiate(bullet, shootPoint.transform.position, shootPoint.transform.rotation);
        FMODSFXManager.instance.PlayOneShot(fireSounds, transform.position);
        GlobalBlackboard.blackboard.checkForBullets();

        BulletScript shotBullet = bulletGO.GetComponent<BulletScript>();
        shotBullet.shootBullet(BulletScript.bulletTeam.Enemy, bulletDamage, direction, bulletSpeed);
    }
    public void getFireDir(Vector3 targetPos)
    {
        var heading = targetPos - this.transform.position;
        direction = heading / heading.magnitude;
        float angle;
        if (heading.x != 0) angle = Vector3.Angle(direction, Vector3.up) * -(heading.x / Mathf.Abs(heading.x));
        else if (heading.y != 0) angle = Vector3.Angle(direction, Vector3.up) * -(heading.y / Mathf.Abs(heading.y));
        else angle = Vector3.Angle(direction, Vector3.right);
        Quaternion newRot = Quaternion.Euler(0, 0, angle);
        cannonPivot.transform.rotation = newRot;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Bullet"))
        {
            BulletScript bullet = collision.GetComponent<BulletScript>();
            if (bullet.team == BulletScript.bulletTeam.Ally || bullet.team == BulletScript.bulletTeam.Player)
            {
                if(bullet.hitFunc != null) bullet.hitFunc();
                if (bullet.stunBullet)
                {
                    Debug.Log("Stunned");
                    GetStunned(bullet.stunTime);
                }
                if (shield <= 0)
                {
                    if (!bullet.shieldBullet)
                    {
                        TakeDamage(bullet.damage);
                    }
                }
                else
                {
                    if (bullet.shieldBullet)
                    {
                        TakeShieldDamage(bullet.damage);
                    }
                }

                Destroy(bullet.gameObject);
            }
        }
        else if (collision.CompareTag("Hazard"))
        {
            //DebrisScript bullet = collision.GetComponent<DebrisScript>();

            enemyDeath();
        }
        else if (collision.CompareTag("CannonBeam"))
        {
            //enemyDeath();
            if(dotTimer <= 0)
            {
                dotTimer = 2;
                dotDamage = collision.transform.parent.GetComponentInParent<TurretCannon>().bulletDamage;
            }
        }
        else if (collision.CompareTag("Hazard_Comet"))
        {
            GetStunned(1.5f);
        }
        else if (collision.CompareTag("StunAOE"))
        {
            StunAOE stun = collision.GetComponent<StunAOE>();
            if(stun.team == BulletScript.bulletTeam.Ally || stun.team == BulletScript.bulletTeam.Player)
            {
                GetStunned(stun.stunTime);
            }
        }
        else if (collision.CompareTag("ShieldBreakArea"))
        {
            TakeShieldDamage(10);
        }
    }
    public void TakeDamage(int damage)
    {
        health -= damage;
        showDamageTaken(damage);
    }
    public void TakeShieldDamage(int damage)
    {
        shield -= damage;
    }
    public void showDamageTaken(int damage)
    {
        MoneySpent money = Instantiate(damageNumbers, this.transform.position + new Vector3(Random.Range(-0.5f, 0.5f), 0.5f, 0), Quaternion.identity);
        money.setText(damage.ToString(), Color.white);
        money.textDisplay.fontSize *= 2.5f;
    }
    public void GetStunned(float timeAmt)
    {
        shootTimer = 0;
        stunTime = timeAmt;
        if (stunTime > 0) stunned = true;
    }
    public virtual void stunFunc()
    {
        if (enemyState != EnemyState.spawning)
        {
            if (stunTime > 0)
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
    }
    public void AnimateEnemy(float yVec)
    {
        if (enemyShipSprites.Length > 2)
        {
            if (yVec == 0) shipSprite.sprite = enemyShipSprites[0];
            else if (yVec > 0) shipSprite.sprite = enemyShipSprites[1];
            else if (yVec < 0) shipSprite.sprite = enemyShipSprites[2];
        }
    }
}
