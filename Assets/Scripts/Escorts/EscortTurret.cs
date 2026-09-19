using System.Collections;
using UnityEngine;

public class EscortTurret : EscortBaseClass
{
    private Vector3 direction;
    private float angle;
    [SerializeField]
    private GameObject cannonPivot;
    [SerializeField]
    private GameObject shootPoint;

    [SerializeField]
    private GameObject bullet;
    [SerializeField]
    private float bulletSpeed;
    [SerializeField]
    private int bulletDamage;

    public override void Update()
    {
        base.Update();
        UpdateTarget();
        
        if (target != null)
        {
            getFireDir(target.position);
            shootTimer += Time.deltaTime;
        }
        else if (target == null)
        {
            getFireDir(targetlessDirection.position);
            shootTimer = 0;
        }

        if(shootTimer >= 1/rateOfFire)
        {
            shootTimer = 0-fireCooldown;
            OnFire();
        }
    }
    public void getFireDir(Vector3 targetPos)
    {
        var heading = targetPos - this.transform.position;
        direction = heading / heading.magnitude;
        angle = Vector3.Angle(direction, Vector3.up) * -(heading.x / Mathf.Abs(heading.x));
        cannonPivot.transform.localEulerAngles = new(0, 0, angle);
    }
    IEnumerator changeTargetFireDir(Vector3 targetPos)
    {
        float timer = 0;

        var heading = targetPos - this.transform.position;
        angle = Vector3.Angle(direction, Vector3.up) * -(heading.x / Mathf.Abs(heading.x));

        Vector3 start = cannonPivot.transform.localEulerAngles;
        Vector3 end = new(0, 0, angle);

        while (timer < .2f)
        {
            direction = heading / heading.magnitude;
            cannonPivot.transform.localEulerAngles = Vector3.Lerp(start, end, timer * 4);
            timer += Time.deltaTime;
            yield return null;
        }
        cannonPivot.transform.localEulerAngles = end;
    }
    protected override void OnFire()
    {
        base.OnFire();
        GameObject bulletGO = Instantiate(bullet, shootPoint.transform.position, shootPoint.transform.rotation);

        BulletScript shotBullet = bulletGO.GetComponent<BulletScript>();
        shotBullet.shootBullet(BulletScript.bulletTeam.Player, bulletDamage, direction, bulletSpeed);
    }
}
