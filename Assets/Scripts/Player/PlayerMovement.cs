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


    void Start()
    {
        blackboard = missionManager.blackboard;
    }

    void Update()
    {
        if (movementVector != Vector3.zero)
        {
            if (playerObject.transform.position.x > missionManager.blackboard.playAreaClamps.x)
            {
                movementVector.x = Mathf.Min(movementVector.x, 0);
            }
            else if (playerObject.transform.position.x < missionManager.blackboard.playAreaClamps.z)
            {
                movementVector.x = Mathf.Max(movementVector.x, 0);
            }
            if (playerObject.transform.position.y > missionManager.blackboard.playAreaClamps.y)
            {
                movementVector.y = Mathf.Min(movementVector.y,0);
            }
            else if (playerObject.transform.position.y < missionManager.blackboard.playAreaClamps.w)
            {
                movementVector.y = Mathf.Max(movementVector.y,0);
            }
            playerObject.transform.position += movementVector.normalized * moveSpeed * Time.timeScale;
            followVector = movementVector;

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
        if (collision.CompareTag("Bullet"))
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
}
