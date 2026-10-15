using UnityEngine;

public class SafeAreaUpgrades : MonoBehaviour
{
    public MissionManager manager;
    public Blackboard blackboard;

    //public int[] rangeUpgrades, damageUpgrades, rofUpgrades, speedUpgrades;

    public int damageCost, rofCost, rangeCost, speedCost;

    //NOTE / TEMP - These functions currently only upgrade ACTIVE turrets. This does not apply to non-placed turrets.
    //This is not as big of an issue as it seems as these are temp functions. The final versions will include functions that upgrade a turret independently from all others.
    //Additionally, some method of saving turrets will need to be created.

    private void Start()
    {
        blackboard = GlobalBlackboard.blackboard;
    }
    public void upgradeRange(string name, float amt)
    {
        foreach(TurretBaseClass turret in blackboard.turrets)
        {
            if (turret.turretTypeStr == name) turret.range += amt;
        }
    }
    public void upgradeAoE(string name, float amt)
    {
        foreach (TurretBaseClass turret in blackboard.turrets)
        {
            if (turret.gameObject.GetComponent<TurretRepair>() != null)
            {
                TurretRepair t2 = turret.gameObject.GetComponent<TurretRepair>();
                t2.radius.gameObject.transform.localScale += new Vector3(amt, amt,0);
            }
        }
    }
    public void upgradeFireRate(string name, float amt)
    {
        foreach (TurretBaseClass turret in blackboard.turrets)
        {
            if (turret.turretTypeStr == name) turret.rateOfFire += amt;
        }
    }
    public void upgradeDamage(string name, int amt)
    {
        foreach (TurretBaseClass turret in blackboard.turrets)
        {
            if(turret.gameObject.GetComponent<TurretTurret>() != null)
            {
                TurretTurret t2 = turret.gameObject.GetComponent<TurretTurret>();
                t2.bulletDamage += amt;
            }
        }
    }
    public void upgradeBulletSpeed(string name, float amt)
    {
        foreach (TurretBaseClass turret in blackboard.turrets)
        {
            if (turret.gameObject.GetComponent<TurretTurret>() != null)
            {
                TurretTurret t2 = turret.gameObject.GetComponent<TurretTurret>();
                t2.bulletSpeed += amt;
            }
        }
    }

    public void rangePurchase(int type)
    {
        if (GlobalBlackboard.money >= rangeCost)
        {
            GlobalBlackboard.money -= rangeCost;
            manager.playerMoneyDisplay.text = "Money: " + GlobalBlackboard.money;
            switch (type)
            {
                case 1: upgradeRange("Turret_Turret", 3); break;
                case 2: upgradeRange("Turret_Rocket", 3); break;
                case 3: upgradeRange("Turret_Grapple", 3); break;
                case 4: upgradeRange("Turret_Anti", 3); break;
                case 5: upgradeAoE("Turret_Repair", 1.5f); break;
            }
        }
    }
    public void rofPurchase(int type)
    {
        if (GlobalBlackboard.money >= rofCost)
        {
            GlobalBlackboard.money -= rofCost;
            manager.playerMoneyDisplay.text = "Money: " + GlobalBlackboard.money;
            switch (type)
            {
                case 1: upgradeFireRate("Turret_Turret", 0.2f); break;
                case 2: upgradeFireRate("Turret_Rocket", 0.2f); break;
                //No grapple upgrades
                case 4: upgradeFireRate("Turret_Anti", 0.2f); break;
                case 5: upgradeFireRate("Turret_Repair", 0.2f); break;
            }
        }
    }
    public void damagePurchase(int type)
    {
        if (GlobalBlackboard.money >= damageCost)
        {
            GlobalBlackboard.money -= damageCost;
            manager.playerMoneyDisplay.text = "Money: " + GlobalBlackboard.money;
            switch (type)
            {
                case 1: upgradeDamage("Turret_Turret", 3); break;
                case 2: upgradeDamage("Turret_Rocket", 3); break;
                //No grapple upgrades
                case 4: upgradeDamage("Turret_Anti", 3); break;
                    //No repair upgrades
            }
        }
    }
}
