using UnityEngine;

public class EscortTurret : EscortBaseClass
{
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

    public void getFireDir(Vector3 targetPos)
    {
        var heading = targetPos - this.transform.position;
        direction = heading / heading.magnitude;
        angle = Vector3.Angle(direction, Vector3.up) * -(heading.x / Mathf.Abs(heading.x));
        cannonPivot.transform.localEulerAngles = new(0, 0, angle);
    }
    public override void OnFire()
    {
        base.OnFire();
        getFireDir(GameObject.FindGameObjectWithTag("Player").transform.position);
        GameObject bulletGO = Instantiate(bullet, shootPoint.transform.position, shootPoint.transform.rotation);

        BulletScript shotBullet = bulletGO.GetComponent<BulletScript>();
        shotBullet.shootBullet(BulletScript.bulletTeam.Player, bulletDamage, direction, bulletSpeed);
    }
}
