using UnityEngine;
using static PlayerBuildMode;

public class GunnerEnemy : EnemyBaseClass
{
    public bool isRocket = false;
    public override void Update()
    {
        base.Update();
        if (stunned)
        {
            stunFunc();
            return;
        }

        switch (enemyState)
        {
            case EnemyState.attack:
                UpdateTarget();
                moveToTarget();

                if (Vector3.Distance(transform.position, targetTurret.transform.position) <= range)
                {
                    getFireDir(targetTurret.transform.position);

                    if (shootTimer >= 1 / rateOfFire)
                    {
                        shootTimer = 0;
                        OnFire();
                    }
                    else
                    {
                        shootTimer += Time.deltaTime;
                    }
                }
                else
                {
                    getFireDir(targetlessDirection.transform.position);
                    shootTimer = 0;
                }
                break;
        }
    }
    public override void OnFire()
    {
        GameObject bulletGO = Instantiate(bullet, shootPoint.transform.position, shootPoint.transform.rotation);
        FMODSFXManager.instance.PlayOneShot(fireSounds, transform.position);
        GlobalBlackboard.blackboard.checkForBullets();

        BulletScript shotBullet = bulletGO.GetComponent<BulletScript>();
        shotBullet.shootBullet(BulletScript.bulletTeam.Enemy, bulletDamage, direction, bulletSpeed);
        if (isRocket)
        {
            RocketAOE bulletAOE = shotBullet.GetComponent<RocketAOE>();
            bulletAOE.bulletScript = shotBullet;
            bulletAOE.sizeAOE = 5;
            shotBullet.damage = 1;
            bulletAOE.damage = bulletDamage;
        }
    }
}
