using System.Collections;
using System.Threading;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerMovement : MonoBehaviour
{
    //TO-DO: Separate Movement, Aiming/Shooting, and HP into different player scripts
    //All of this should not be in one script in the final build.
    //Script 1: Movement & Health
    //Script 2: Aiming & Shooting
    //Script 3: Turret Management
    public GameObject playerObject; 
    public MissionManager missionManager;
    public Blackboard blackboard;

    public PlayerAttackMode attackMode;
    public PlayerBuildMode turretBuilder;

    public float moveSpeed;

    [SerializeField]
    [Range(0, 200)]
    private int health;
    [SerializeField]
    [Range(0, 200)]
    private int maxHealth;

    Coroutine moveCoroutine;
    public Vector3 movementVector;
    public Vector2Int currentPos;
    private Vector3 prevPos;
    public float moveTimer;
    public bool playerMoving;

    public Slider healthBar;

    public PlayerInputMaps inputs;
    [SerializeField] private Reticle reticle;
    private PauseMenuScript menu;

    [System.NonSerialized] public Vector2Int playerShipOffset = new(-1, 0);

    [SerializeField] private BasicAnimLoop shipAnimator;
    [SerializeField] private Sprite[] spriteNormal, spriteUp, spriteDown;
    void Start()
    {
        menu = FindFirstObjectByType<PauseMenuScript>();
        menu.player = this;

        inputs = new();
        inputs.Enable();

        //PLAYER INPUT
        inputs.Player.Move.performed += OnMove;
        //inputs.Player.Fire.performed += turretBuilder.checkAllGridsForPlacement;
        //inputs.Player.AttackMode.performed += switchToAttackMode;
        //inputs.Player.BuildMode.performed += switchToBuildMode;
        inputs.Menu.Pause.performed += menu.pauseGame;

        blackboard = GlobalBlackboard.blackboard;
    }
    private void OnEnable()
    {
        currentPos = new((int)transform.position.x, (int)transform.position.y);
    }
    private void OnDisable()
    {
        inputs.Disable();
    }

    void Update()
    {
        if (inputs.Player.Move.WasReleasedThisFrame())
        {
            movementVector = Vector3.zero;
        }

        if (!inputs.Player.Move.IsPressed() && moveCoroutine == null) shipAnimator.sprites = spriteNormal;

        if (movementVector != Vector3.zero && moveCoroutine == null)
        {
            if (playerObject.transform.position.x > blackboard.playAreaClamps.x)
            {
                movementVector.x = Mathf.Min(movementVector.x, 0);
            }
            else if (playerObject.transform.position.x < blackboard.playAreaClamps.z)
            {
                movementVector.x = Mathf.Max(movementVector.x, 0);
            }
            if (playerObject.transform.position.y > blackboard.playAreaClamps.y)
            {
                movementVector.y = Mathf.Min(movementVector.y, 0);
            }
            else if (playerObject.transform.position.y < blackboard.playAreaClamps.w)
            {
                movementVector.y = Mathf.Max(movementVector.y, 0);
            }

            if(!playerMoving) moveCoroutine = StartCoroutine(moveShip(movementVector, transform.position));

        }

        //if (inputs.Player.Turret1.IsPressed()) switchTurret(1);
        //else if(inputs.Player.Turret2.IsPressed()) switchTurret(2);
        //else if (inputs.Player.Turret3.IsPressed()) switchTurret(3);
        //else if (inputs.Player.Turret4.IsPressed()) switchTurret(4);
        //else if (inputs.Player.Turret5.IsPressed()) switchTurret(5);

        healthBar.value = (float)health / (float)maxHealth;
        if (health <= 0)
        {
            playerDeath();
        }


    }

    public void OnMove(InputAction.CallbackContext moveAction)
    {
        Vector2 moveVector2 = moveAction.ReadValue<Vector2>();
        movementVector = new(Mathf.RoundToInt(moveVector2.x), Mathf.RoundToInt(moveVector2.y), 0);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("EnemyBullet"))
        {
            BulletScript bullet = collision.GetComponent<BulletScript>();
            if (bullet.team == BulletScript.bulletTeam.Enemy)
            {
                takeDamage(bullet.damage);
                if (bullet.hitFunc != null) bullet.hitFunc();

                Destroy(bullet.gameObject);
            }
        }
        else if (collision.CompareTag("Hazard"))
        {
            takeDamage(maxHealth / 4);
        }
    }

    public void takeDamage(int damage)
    {
        health -= damage;
    }
    private void playerDeath()
    {
        missionManager.missionActive = false;
        missionManager.stopMission("Destroyed");
        Destroy(gameObject);
    }


    //Turret Related
    //MOVE SCRIPTS
    public void switchTurretStateFollow()
    {
        foreach(TurretBaseClass turret in blackboard.turrets)
        {
            turret.placementState = TurretBaseClass.turretPlacementState.followPlayer;
        }
    }
    public void switchTurretStateStationary()
    {
        foreach (TurretBaseClass turret in blackboard.turrets)
        {
            turret.placementState = TurretBaseClass.turretPlacementState.stationary;
        }
    }

    public void buildModeToggle(bool toggle)
    {
        turretBuilder.enabled = toggle;
    }
    public void attackModeToggle(bool toggle)
    {
        attackMode.enabled = toggle;
        attackMode.cannonPivot.SetActive(toggle);
        //attackMode.reticle.SetActive(toggle);
    }
    IEnumerator moveShip(Vector3 moveVec, Vector3 currentPos)
    {
        playerMoving = true;
        prevPos = currentPos;
        Vector3Int newMoveVec = new Vector3Int((int)moveVec.x, (int)moveVec.y, 0)+new Vector3Int((int)currentPos.x,(int)currentPos.y,0);
        //Run collision check for ship and following ships
        if (!checkForCollision(new Vector2Int((int)moveVec.x,(int)moveVec.y))) playerMoving = false;

        while ((newMoveVec - transform.position).sqrMagnitude > Mathf.Epsilon && playerMoving)
        {
            //Move position of ship to new position
            transform.position = Vector3.MoveTowards(transform.position, newMoveVec, moveSpeed * Time.deltaTime);

            if (moveVec.y == 0) shipAnimator.sprites = spriteNormal;
            else if (moveVec.y > 0) shipAnimator.sprites = spriteUp;
            else if (moveVec.y < 0) shipAnimator.sprites = spriteDown;

                //Repeat for all following ships
                foreach (TurretBaseClass curretTurret in blackboard.turrets)
                {
                    if (curretTurret.placementState == TurretBaseClass.turretPlacementState.followPlayer)
                    {
                        Vector3Int myMovePos = new Vector3Int((int)moveVec.x, (int)moveVec.y, 0) + new Vector3Int((int)curretTurret.turretPosition.x, (int)curretTurret.turretPosition.y, 0);
                        curretTurret.transform.position = Vector3.MoveTowards(curretTurret.transform.position, myMovePos, moveSpeed * Time.deltaTime);
                    }
                }
            yield return null;
        }
        if (playerMoving)
        {
            transform.position = newMoveVec;
            prevPos = transform.position;
            this.currentPos = new((int)transform.position.x, (int)transform.position.y);
            foreach (TurretBaseClass curretTurret in blackboard.turrets)
            {
                if (curretTurret.placementState == TurretBaseClass.turretPlacementState.followPlayer)
                {
                    Vector3Int myMovePos = new Vector3Int((int)moveVec.x, (int)moveVec.y, 0) + new Vector3Int((int)curretTurret.turretPosition.x, (int)curretTurret.turretPosition.y, 0);
                    curretTurret.transform.position = myMovePos;
                    curretTurret.turretPosition = new(myMovePos.x, myMovePos.y);
                }
            }
        }
        else
        {
            transform.position = prevPos;
            this.currentPos = new((int)transform.position.x, (int)transform.position.y);
        }
        playerMoving = false;
        moveCoroutine = null;
        if(!inputs.Player.Move.IsPressed())shipAnimator.sprites = spriteNormal;
    }
    private bool checkForCollision(Vector2Int direction)
    {
        Vector2 dir = direction + new Vector2Int((int)transform.position.x, (int)transform.position.y) + playerShipOffset;
        Collider2D[] intersectingArr = Physics2D.OverlapBoxAll(dir, new(2.5f, .5f), 0);
        //Checks to see if movement in specified direction will collide with a stationary turret. If it does, prevent moving.
        foreach (Collider2D intersecting in intersectingArr)
        {
            if (intersecting != null && intersecting.CompareTag("Turret") && intersecting.GetComponent<TurretBaseClass>().placementState == TurretBaseClass.turretPlacementState.stationary)
            {
                return false;
            }
        }
        // Repeat this for all following ships.
        if (blackboard.turrets.Count > 0)
        {
            foreach (TurretBaseClass curretTurret in blackboard.turrets)
            {
                if (curretTurret.placementState == TurretBaseClass.turretPlacementState.followPlayer)
                {
                    if (!curretTurret.checkForCollision(direction))
                    {
                        //fix
                        return false;
                    }
                }
            }
        }
        return true;
    }
    //DEBUG FUNCTIONS - TEMP
    public void switchTurret(int type)
    {
        turretBuilder.selectTurretType(type);
    }
    public void switchToAttackMode(InputAction.CallbackContext action)
    {
        inputs.Player.Fire.performed -= turretBuilder.checkAllGridsForPlacement;
        attackModeToggle(true);
        buildModeToggle(false);
    }
    public void switchToBuildMode(InputAction.CallbackContext action)
    {
        inputs.Player.Fire.performed += turretBuilder.checkAllGridsForPlacement;
        attackModeToggle(false);
        buildModeToggle(true);
    }
    public void switchAttackWep(int type)
    {
        if (type == 0) attackMode.SwitchToAR();
        else attackMode.SwitchToSniper();
    }
}
