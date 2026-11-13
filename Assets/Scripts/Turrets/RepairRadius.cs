using System.Collections.Generic;
using UnityEngine;

public class RepairRadius : MonoBehaviour
{
    private TurretRepair parentTurret;
    public List<TurretBaseClass> turretList = new();
    private void OnEnable()
    {
        parentTurret = transform.parent.GetComponent<TurretRepair>();
    }
    private void Update()
    {
        foreach (var t in turretList)
        {
            if (t.health < t.maxHealth && !parentTurret.turretHealTargets.Contains(t))
            {
                parentTurret.turretHealTargets.Add(t);
            }
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Turret"))
        {
            TurretBaseClass turret = collision.GetComponent<TurretBaseClass>();

            if (!turretList.Contains(turret) && turret.GetType() != typeof(TurretRepair)) turretList.Add(turret);
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Turret"))
        {
            TurretBaseClass turret = collision.GetComponent<TurretBaseClass>();
            turretList.Remove(turret);
            parentTurret.turretHealTargets.Remove(turret);
            if(parentTurret.currentHealTarget == turret) parentTurret.currentHealTarget = null;
        }
    }
}
