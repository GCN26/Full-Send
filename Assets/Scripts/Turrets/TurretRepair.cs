using System.Collections.Generic;
using UnityEngine;

public class TurretRepair : TurretBaseClass
{
    [SerializeField]
    private int healAmount;
    public List<TurretBaseClass> turretHealTargets;
    public RepairRadius radius;

    void Start()
    {
        
    }

    public override void Update()
    {
        base.Update();
        if (turretHealTargets.Count > 0)
        {
            shootTimer += Time.deltaTime;
        }
        else
        {
            shootTimer = 0;
        }

        if (shootTimer >= 1/rateOfFire)
        {
            shootTimer = 0;
            OnFire();
        }
    }

    protected override void OnFire()
    {
        base.OnFire();
        foreach (TurretBaseClass turret in turretHealTargets)
        {
            if(turret != this || turret.turretTypeStr != "Turret_Repair") turret.Heal(healAmount);
        }
    }

    protected override void turretDeath()
    {
        turretHealTargets.Clear();
        base.turretDeath();
    }
}
