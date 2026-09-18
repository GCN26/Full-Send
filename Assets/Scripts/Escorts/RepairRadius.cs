using UnityEngine;

public class RepairRadius : MonoBehaviour
{
    private EscortRepair parentEscort;
    private void OnEnable()
    {
        parentEscort = transform.parent.GetComponent<EscortRepair>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Escort"))
        {
            EscortBaseClass escort = collision.GetComponent<EscortBaseClass>();
            parentEscort.escortHealTargets.Add(escort);
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Escort"))
        {
            EscortBaseClass escort = collision.GetComponent<EscortBaseClass>();
            parentEscort.escortHealTargets.Remove(escort);
        }
    }
}
