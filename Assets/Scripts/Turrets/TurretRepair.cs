using System.Collections.Generic;
using UnityEngine;

public class TurretRepair : TurretBaseClass
{
    [SerializeField]
    private int healAmount;
    public List<TurretBaseClass> turretHealTargets;
    public TurretBaseClass currentHealTarget;
    public RepairRadius radius;

    /// <summary>
    /// Sprite 0 is used when turret is idle.
    /// Sprites 1-n are used when firing 
    /// </summary>
    [SerializeField] private Sprite[] animationSprites;
    [SerializeField] private SpriteRenderer cannonRenderer;
    [SerializeField] private int frameCount;
    [SerializeField] private RepairDrone dronePrefab;
    void Start()
    {
        
    }

    public override void Update()
    {
        base.Update();
        if (cannonRenderer != null) animateCannon(shootTimer * rateOfFire, frameCount);
        if (stunned)
        {
            stunFunc();
            return;
        }

        if (turretHealTargets.Count > 0)
        {
            currentHealTarget = turretHealTargets[0];
            if (currentHealTarget.health == currentHealTarget.maxHealth)
            {
                //If turret is fully healed, remove from list
                turretHealTargets.RemoveAt(0);
                currentHealTarget = null;
                Debug.Log("Pop!");
            }
            else
            {
                shootTimer += Time.deltaTime;
            }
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
        //foreach (TurretBaseClass turret in turretHealTargets)
        //{
        //    if(turret != this || turret.turretTypeStr != "Turret_Repair") turret.Heal(healAmount);
        //}
        if(currentHealTarget != null)
        {
            //currentHealTarget.Heal(healAmount);
            RepairDrone drone = Instantiate(dronePrefab);
            drone.transform.position = this.transform.position;
            drone.repairTarget = currentHealTarget;
            drone.healAmount = healAmount;
            if (currentHealTarget.health + healAmount >= currentHealTarget.maxHealth)
            {
                turretHealTargets.Remove(currentHealTarget);
                currentHealTarget = null; 
            }
        }
    }

    protected override void turretDeath()
    {
        turretHealTargets.Clear();
        base.turretDeath();
    }
    private void animateCannon(float fireTime, int frameCount)
    {
        cannonRenderer.sprite = animationSprites[Mathf.RoundToInt(fireTime * frameCount)];
        if (fireTime == 0) cannonRenderer.sprite = animationSprites[0];
    }
}
