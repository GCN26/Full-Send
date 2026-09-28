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

    void Start()
    {
        
    }

    void Update()
    {
        //reticle.transform.position = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        //reticle.transform.position = new(reticle.transform.position.x, reticle.transform.position.y, 0);

        //Slow down turing speed
        var heading = reticle.transform.position - player.playerObject.transform.position;
        direction = heading / heading.magnitude;
        if (heading.x != 0)
        {
            angle = Vector3.Angle(direction, Vector3.up) * -(heading.x / Mathf.Abs(heading.x));
        }
        else if(heading.y > 0)
        {
            angle = Vector3.Angle(direction, Vector3.up);
        }
        else if (heading.y < 0)
        {
            angle = Vector3.Angle(direction*-1, Vector3.up);
        }
        cannonPivot.transform.localEulerAngles = new(0, 0, angle);
    }
    public void OnFire(InputAction.CallbackContext fireAction)
    {
        if (this.enabled && fireAction.performed)
        {
            GameObject bulletGO = Instantiate(bullet, shootPoint.transform.position, shootPoint.transform.rotation);
            GlobalBlackboard.blackboard.checkForAllyBullets();
            BulletScript shotBullet = bulletGO.GetComponent<BulletScript>();
            shotBullet.shootBullet(BulletScript.bulletTeam.Player, bulletDamage, direction, bulletSpeed);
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
