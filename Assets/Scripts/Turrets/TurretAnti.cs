using UnityEngine;

public class TurretAnti : TurretTurret
{
    public override void Update()
    {
        base.Update();
        UpdateTargetProjectile();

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

        if (shootTimer >= 1 / rateOfFire)
        {
            shootTimer = 0 - fireCooldown;
            OnFire();
        }
    }
}
