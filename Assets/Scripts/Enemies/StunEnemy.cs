using System.Net.Sockets;
using UnityEngine;
using static EnemyBaseClass;

public class StunEnemy : EnemyBaseClass
{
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
        shotBullet.shootBullet(BulletScript.bulletTeam.Enemy, 0, direction, bulletSpeed, stunBullet: true);
    }
}
