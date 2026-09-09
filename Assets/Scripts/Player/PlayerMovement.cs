using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    //TO-DO: Separate Movement, Aiming/Shooting, and HP into different player scripts
    //All of this should not be in one script in the final build.
    public GameObject playerObject; 
    public MissionManager missionManager;

    public float moveSpeed;

    public Vector3 movementVector;
    public Vector3 followVector;

    //Aiming Related 
    public GameObject reticle;
    public Vector3 direction;
    public float angle;
    public GameObject cannonPivot;
    public GameObject shootPoint;

    [SerializeField]
    private GameObject bullet;
    [SerializeField]
    [Range (0f, 25f)]
    private float bulletSpeed;
    [SerializeField]
    [Range(0f, 10f)]
    private int bulletDamage;

    [SerializeField]
    [Range(0, 100)]
    private int health;

    void Start()
    {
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
            playerObject.transform.position += movementVector.normalized * moveSpeed;
            followVector = movementVector;

            if (health <= 0)
            {
                playerDeath();
            }
        }

        reticle.transform.position = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        reticle.transform.position = new(reticle.transform.position.x, reticle.transform.position.y, 0);

        //Aiming Related
        var heading = reticle.transform.position - playerObject.transform.position;
        direction = heading / heading.magnitude;
        angle = Vector3.Angle(direction, Vector3.up) * -(heading.x/Mathf.Abs(heading.x));
        cannonPivot.transform.localEulerAngles = new(0, 0, angle);
    }

    public void OnMove(InputAction.CallbackContext moveAction)
    {
        Vector2 moveVector2 = moveAction.ReadValue<Vector2>();
        movementVector = new(moveVector2.x, moveVector2.y, 0);
    }
    public void OnFire(InputAction.CallbackContext fireAction)
    {
        if (fireAction.performed)
        {
            GameObject bulletGO = Instantiate(bullet, shootPoint.transform.position, shootPoint.transform.rotation);

            BulletScript shotBullet = bulletGO.GetComponent<BulletScript>();
            shotBullet.shootBullet(BulletScript.bulletTeam.Player, bulletDamage, direction, bulletSpeed);
        }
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
}
