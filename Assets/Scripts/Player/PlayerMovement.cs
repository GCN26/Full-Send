using System.Collections;
using System.Threading;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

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
    [Range(0, 100)]
    private int health;

    public Vector3 movementVector;
    public Vector3 followVector;

    public float moveTimer;
    Coroutine moveCoroutine;

    void Start()
    {
        blackboard = GlobalBlackboard.blackboard;
    }

    void Update()
    {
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

            moveCoroutine = StartCoroutine(moveShip(movementVector, transform.position));

            if (health <= 0)
            {
                playerDeath();
            }
        }


    }

    public void OnMove(InputAction.CallbackContext moveAction)
    {
        Vector2 moveVector2 = moveAction.ReadValue<Vector2>();
        movementVector = new(moveVector2.x, moveVector2.y, 0);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("EnemyBullet"))
        {
            BulletScript bullet = collision.GetComponent<BulletScript>();
            if (bullet.team == BulletScript.bulletTeam.Enemy)
            {
                health -= bullet.damage;

                Destroy(bullet.gameObject);
            }
        }
    }
    private void playerDeath()
    {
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
        attackMode.reticle.SetActive(toggle);
    }
    IEnumerator moveShip(Vector3 moveVec, Vector3 currentPos)
    {
        Vector3Int newMoveVec = new Vector3Int((int)Mathf.Ceil(moveVec.x), (int)Mathf.Ceil(moveVec.y), 0)+new Vector3Int((int)currentPos.x,(int)currentPos.y,0);
        while ((newMoveVec - transform.position).sqrMagnitude > Mathf.Epsilon)
        {
            transform.position = Vector3.MoveTowards(transform.position, newMoveVec, moveSpeed * Time.deltaTime);
            yield return null;
        }
        transform.position = newMoveVec;
        moveCoroutine = null;
    }
}
