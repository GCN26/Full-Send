using System.Collections.Generic;
using UnityEngine;

public class EscortRepair : EscortBaseClass
{
    [SerializeField]
    private int healAmount;
    public List<EscortBaseClass> escortHealTargets;

    void Start()
    {
        
    }

    public override void Update()
    {
        base.Update();
        if (escortHealTargets.Count > 0)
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
        foreach (EscortBaseClass escort in escortHealTargets)
        {
            escort.Heal(healAmount);
        }
    }

    protected override void escortDeath()
    {
        escortHealTargets.Clear();
        base.escortDeath();
    }
}
