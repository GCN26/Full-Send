using System.Collections;
using UnityEngine;

public class TurretHarvester : TurretBaseClass
{
    public GameObject targetScrap;
    public Coroutine moveCoroutine;
    private bool isMoving;
    private Vector3 prevPos;
    public float moveSpeed = 5;

    public int carriedScrap = 0;
    public int pickupNum = 0;

    public readonly int maxPickupNum = 5;
    public readonly float playerDepositDist = 3;
    private readonly Vector3 playerDepositCoordOffset = new Vector3(-2, 0, 0);

    private PlayerMovement player;
    private Vector3 randomPos;

    protected override void OnEnable()
    {
        player = GlobalBlackboard.blackboard.playerObject;
        getRandomPos();
        base.OnEnable();
        GlobalBlackboard.blackboard.addNewHarvester(this);
    }
    public override void Update()
    {
        if(placementState != turretPlacementState.harvester) placementState = turretPlacementState.harvester;

        base.Update();
        if (stunned)
        {
            stunFunc();
            return;
        }

        if (spawned)
        {
            if (targetScrap != null && pickupCheck())
            {
                UpdateTarget();
                moveToTarget();
            }
            else if (!pickupCheck())
            {
                moveToPlayer();
                tryDeposit();
            }
            else if (targetScrap == null && pickupNum > 0)
            {
                moveToPlayer();
                tryDeposit();
                UpdateTarget();
            }
            else
            {
                if (player.missionManager.missionActive) moveToRandomPos();
                UpdateTarget();
            }

            if(isMoving && (randomPos - transform.position).sqrMagnitude > Mathf.Epsilon)
            {
                getRandomPos();
            }
        }


        
    }
    public override void UpdateTarget()
    {
        //Fix targeting to be unique per turret
        if (targetScrap == null)
        {
            float shortestDistance = Mathf.Infinity;
            GameObject nearestScrap = null;
            foreach (GameObject scrap in GlobalBlackboard.blackboard.scrapPickups)
            {
                if (scrap == null) continue;
                if(!checkOtherHarvesters(scrap)) {
                    continue;
                }
                float distanceToScrap = Vector3.Distance(transform.position, scrap.transform.position);
                if (distanceToScrap < shortestDistance)
                {
                    shortestDistance = distanceToScrap;
                    nearestScrap = scrap;
                }
            }

            if (nearestScrap != null && shortestDistance <= range)
            {
                targetScrap = nearestScrap;
                //turnTimer = 0;
                //currentRot = cannonPivot.transform.rotation;
            }
            else
            {
                targetScrap = null;
            }
        }
    }
    protected void moveToTarget()
    {
        if (targetScrap != null && !isMoving)
        {
            Vector3 direction = targetScrap.transform.position - this.transform.position;

            //direction = new Vector3(direction.x / Mathf.Abs(direction.x), direction.y / Mathf.Abs(direction.y), 0);
            direction.Normalize();
            direction = new Vector3(Mathf.RoundToInt(direction.x), Mathf.RoundToInt(direction.y), 0);
            //if (!checkForCollision(Vector2Int.zero)) direction += new Vector3(Random.Range(-1, 2), Random.Range(-1, 2), 0);
            if (moveCoroutine == null) moveCoroutine = StartCoroutine(moveShip(direction, this.transform.position));
        }
    }
    protected void moveToPlayer()
    {
        if (player != null && !isMoving)
        {
            Vector3 direction = player.transform.position + playerDepositCoordOffset - this.transform.position;

            //direction = new Vector3(direction.x / Mathf.Abs(direction.x), direction.y / Mathf.Abs(direction.y), 0);
            direction.Normalize();
            direction = new Vector3(Mathf.RoundToInt(direction.x), Mathf.RoundToInt(direction.y), 0);
            //if (!checkForCollision(Vector2Int.zero)) direction += new Vector3(Random.Range(-1, 2), Random.Range(-1, 2), 0);
            if (moveCoroutine == null) moveCoroutine = StartCoroutine(moveShip(direction, this.transform.position));
        }
    }
    protected void moveToRandomPos()
    {
        if (!isMoving)
        {
            Vector3 direction = randomPos - this.transform.position;

            //direction = new Vector3(direction.x / Mathf.Abs(direction.x), direction.y / Mathf.Abs(direction.y), 0);
            direction.Normalize();
            direction = new Vector3(Mathf.RoundToInt(direction.x), Mathf.RoundToInt(direction.y), 0);
            //if (!checkForCollision(Vector2Int.zero)) direction += new Vector3(Random.Range(-1, 2), Random.Range(-1, 2), 0);
            if (moveCoroutine == null) moveCoroutine = StartCoroutine(moveShip(direction, this.transform.position));
        }
    }
    IEnumerator moveShip(Vector3 moveVec, Vector3 currentPos)
    {
        isMoving = true;
        prevPos = currentPos;
        //if (!checkForCollision(new Vector2Int((int)moveVec.x, (int)moveVec.y)))
        //{
        //    if (!checkForCollision(new Vector2Int((int)moveVec.x, 0))) moveVec.x = 0;
        //    if (!checkForCollision(new Vector2Int(0, (int)moveVec.y))) moveVec.y = 0;
        //}
        if (moveVec.x == 0 && moveVec.y == 0) isMoving = false;

        Vector3Int newMoveVec = new Vector3Int((int)moveVec.x, (int)moveVec.y, 0) + new Vector3Int((int)currentPos.x, (int)currentPos.y, 0);
        //targetPos = newMoveVec;

        while ((newMoveVec - transform.position).sqrMagnitude > Mathf.Epsilon && isMoving)
        {
            if (!stunned)
            {
                //AnimateEnemy(moveVec.y);
                //Move position of ship to new position
                transform.position = Vector3.MoveTowards(transform.position, newMoveVec, moveSpeed * Time.deltaTime);
                //Debug.Log(newMoveVec);
                if (moveVec.y == 0) sprRender.sprite = allyShipSprites[0];
                else if (moveVec.y > 0) sprRender.sprite = allyShipSprites[1];
                else if (moveVec.y < 0) sprRender.sprite = allyShipSprites[2];
            }
            yield return null;
        }

        if (isMoving)
        {
            transform.position = newMoveVec;
            prevPos = transform.position;
            turretPosition = new((int)transform.position.x, (int)transform.position.y);
        }
        else
        {
            transform.position = prevPos;
            turretPosition = new((int)transform.position.x, (int)transform.position.y);
        }
        isMoving = false;
        moveCoroutine = null;
        sprRender.sprite = allyShipSprites[0];
    }
    protected override void turretDeath()
    {
        base.turretDeath();
        GlobalBlackboard.blackboard.updateHarvesters();
    }
    public void pickupScrap(int scrapValue)
    {
        carriedScrap += scrapValue;
        pickupNum++;
    }
    public bool pickupCheck()
    {
        return pickupNum < maxPickupNum;
    }
    public void tryDeposit()
    {
        if(Vector3.Distance(this.transform.position,player.transform.position) < playerDepositDist)
        {
            GlobalBlackboard.blackboard.getScrap(carriedScrap);
            carriedScrap = 0;
            pickupNum = 0;
        }
    }
    public bool checkOtherHarvesters(GameObject scrap)
    {
        foreach(GameObject otherHarvester in GlobalBlackboard.blackboard.harvesters)
        {
            if(otherHarvester != this.gameObject)
            {
                TurretHarvester otherH = otherHarvester.GetComponent<TurretHarvester>();
                if (scrap == otherH.targetScrap) return false;
            }
        }
        return true;
    }
    public void getRandomPos()
    {
        randomPos = new Vector3((int)Random.Range(GlobalBlackboard.blackboard.worldClamps.z, GlobalBlackboard.blackboard.worldClamps.x), (int)Random.Range(GlobalBlackboard.blackboard.worldClamps.w, GlobalBlackboard.blackboard.worldClamps.y), 0);
    }
}
