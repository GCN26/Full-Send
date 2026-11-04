using System.Collections;
using UnityEngine;

public class NewEnemyBaseClass : MonoBehaviour
{
    public Blackboard blackboard;

    public GameObject cannonPivot;
    public SpriteRenderer shipSprite, cannonSprite;
    public GameObject targetTurret;

    public Sprite[] enemyShipSprites;

    public enum EnemyState
    {
        spawning,
        attack,
        fleeRight
    }
    public EnemyState enemyState;

    //Movement
    [SerializeField] private Vector3 spawnPosition, spawnOffset;
    private Vector3 movePos, currentPos, prevPos;
    [SerializeField] private Vector3 followOffset;
    private Vector3 targetPos;
    public bool enemyMoving;
    [SerializeField] private float moveSpeed = 1;

    public Coroutine moveCoroutine = null;


    void Start()
    {
        enemyState = EnemyState.spawning;

        blackboard = GlobalBlackboard.blackboard;
    }

    void Update()
    {
        switch (enemyState)
        {
            case EnemyState.attack:
                UpdateTarget();
                moveToTarget();
                break;
            case EnemyState.spawning:
                break;
            case EnemyState.fleeRight:
                break;
        }
    }

    void moveToTarget()
    {
        if(targetTurret != null && !enemyMoving)
        {
            Vector3 direction = targetTurret.transform.position - this.transform.position;
            if (direction.y > 0)
            {
                //If Enemy is below turret

                Debug.Log("Enemy below target");
                followOffset = new Vector3(0, -2, 0);
            }
            else if(direction.y < 0)
            {
                //If Enemy is above turret
                Debug.Log("Enemy above target");
                followOffset = new Vector3(0, 2, 0);
            }
            else
            {
                //If Enemy is on same Y coord as turret, look at x
                if (direction.x > 0)
                {
                    //If Enemy is left of turret
                    Debug.Log("Enemy left of target");
                    followOffset = new Vector3(-2, 0, 0);

                }
                else if (direction.x < 0)
                {
                    //If Enemy is right of turret
                    Debug.Log("Enemy right of target");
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
        //Vector3Int newMoveVec = new Vector3Int((int)moveVec.x, (int)moveVec.y, 0) + new Vector3Int((int)currentPos.x, (int)currentPos.y, 0);
        if (!checkForCollision(new Vector2(moveVec.x, moveVec.y)))
        {
            if (!checkForCollision(new Vector2(moveVec.x, 0))) moveVec.x = 0;
            if (!checkForCollision(new Vector2(0, moveVec.y))) moveVec.y = 0;
            //else enemyMoving = false;
        }
        if (moveVec.x == 0 && moveVec.y == 0) enemyMoving = false;

        Vector3Int newMoveVec = new Vector3Int((int)moveVec.x, (int)moveVec.y, 0) + new Vector3Int((int)currentPos.x, (int)currentPos.y, 0);
        //if (!checkForCollision(new Vector2Int((int)moveVec.x, (int)moveVec.y))) enemyMoving = false;

        while ((newMoveVec - transform.position).sqrMagnitude > Mathf.Epsilon && enemyMoving)
        {
            //Move position of ship to new position
            transform.position = Vector3.MoveTowards(transform.position, newMoveVec, moveSpeed * Time.deltaTime);
                //Debug.Log(newMoveVec);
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
        Collider2D[] intersectingArr = Physics2D.OverlapBoxAll(dir, new(.75f, .75f), 0);
        //Checks to see if movement in specified direction will collide with a stationary turret. If it does, prevent moving.
        foreach (Collider2D intersecting in intersectingArr)
        {
            if (intersecting != null && intersecting.CompareTag("Enemy"))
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
            if (Vector3.Distance(transform.position, blackboard.playerObject.transform.position) < shortestDistance)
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
}
