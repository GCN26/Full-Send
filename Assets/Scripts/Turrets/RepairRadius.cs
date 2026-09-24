using UnityEngine;

public class RepairRadius : MonoBehaviour
{
    private TurretRepair parentTurret;
    private void OnEnable()
    {
        parentTurret = transform.parent.GetComponent<TurretRepair>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Turret"))
        {
            TurretBaseClass turret = collision.GetComponent<TurretBaseClass>();
            parentTurret.turretHealTargets.Add(turret);
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Turret"))
        {
            TurretBaseClass turret = collision.GetComponent<TurretBaseClass>();
            parentTurret.turretHealTargets.Remove(turret);
        }
    }
}
