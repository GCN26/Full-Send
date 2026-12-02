using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// Global Blackboard keeps track of information required between multiple scenes such as player owned turrets, money, and map generation seed.
/// </summary>
public class GlobalBlackboard : MonoBehaviour
{

    //Mission Blackboard
    public static Blackboard blackboard = new Blackboard();
    public static int seed = 0;
    public static int money = 5000;
    public static int savedId = 0;
    public static List<bool> savedActiveStates = new();
    public static int lastFaction = 0;

    public static List<ShipCard> shipDeck = new();

    public static bool spendMoney(int amount)
    {
        if(money >= amount)
        {
            money -= amount;
            return true;
        }
        return false;
    }
    public static void upgradeShip(ShipCard ship, int upgradeIndex)
    {
        switch (upgradeIndex)
        {
            case 0:
                if (ship.healthUpgradeCount < 3 && spendMoney(BaseTurretValues.healthUpgradeCost))
                {
                    ship.upgradeHealth();
                }
                break;
            case 1:
                if(ship.damageUpgradeCount < 3 && spendMoney(BaseTurretValues.damageUpgradeCost))
                {
                    ship.upgradeDamage();
                }
                break;
            case 2:
                if(ship.rangeUpgradeCount < 3 && spendMoney(BaseTurretValues.rangeUpgradeCost))
                {
                    ship.upgradeRange();
                }
                break;
            case 3:
                if(ship.rofUpgradeCount < 3 && spendMoney(BaseTurretValues.rofUpgradeCost))
                {
                    ship.upgradeROF();
                }
                break;
            case 4:
                if(ship.aoeUpgradeCount < 3 && spendMoney(BaseTurretValues.aoeUpgradeCost))
                {
                    ship.upgradeAOE();
                }
                break;
            case 5: 
                if(ship.targetCountUpgradeCount < 3 && spendMoney(BaseTurretValues.targetCountUpgradeCost))
                {
                    ship.upgradeTargetCount();
                }
                break;
            case 6:
                if (ship.stunUpgradeCount < 3 && spendMoney(BaseTurretValues.stunUpgradeCost))
                {
                    ship.upgradeStun();
                }
                break;
        }
        ship.parseValues();
    }

    public static void newDeck()
    {
        shipDeck.Clear();
        populateBasicDeck(4, 2, 0, 1, 1,2,1);
    }
    public static void populateBasicDeck(int gunnerCount, int rocketCount, int grappleCount, int antiCount, int repairCount, int heavyCount, int shieldCount)
    {
        for(int i = 0; i < gunnerCount; i++)
        {
            shipDeck.Add(addShip(1));
        }
        for (int i = 0; i < rocketCount; i++)
        {
            shipDeck.Add(addShip(2));
        }
        for (int i = 0; i < grappleCount; i++)
        {
            shipDeck.Add(addShip(3));
        }
        for (int i = 0; i < antiCount; i++)
        {
            shipDeck.Add(addShip(4));
        }
        for (int i = 0; i < repairCount; i++)
        {
            shipDeck.Add(addShip(5));
        }
        for (int i = 0; i < heavyCount; i++)
        {
            shipDeck.Add(addShip(6));
        }
        for (int i = 0; i < shieldCount; i++)
        {
            shipDeck.Add(addShip(7));
        }
    }
    public static bool buyShip(int index)
    {
        if(money >= baseTurrets[index].cost)
        {
            money -= baseTurrets[index].cost;
            shipDeck.Add(addShip(index));
            return true;
        }
        return false;
    }
    public static ShipCard addShip(int typeInt)
    {
        ShipCard newShip = new ShipCard(typeInt);
        newShip.hp = baseTurrets[typeInt].hp;
        newShip.range = baseTurrets[typeInt].range;
        newShip.rateOfFire = baseTurrets[typeInt].rateOfFire;
        newShip.bulletSpeed = baseTurrets[typeInt].bulletSpeed;
        newShip.bulletDamage = baseTurrets[typeInt].bulletDamage;
        newShip.targetCount = baseTurrets[typeInt].targetCount;
        newShip.stunTimer = baseTurrets[typeInt].stunTimer;
        return newShip;
    }
    public static void cleanShips()
    {
        foreach (ShipCard ship in shipDeck)
        {
            if (ship.dead)
            {
                shipDeck.Remove(ship);
            }
            else
            {
                ship.deployed = false;
            }
        }
    }
    public static ShipCard removeFromDeck(int index)
    {
        ShipCard current = shipDeck[index];
        shipDeck.RemoveAt(index);
        return current;
    }

    [System.Serializable]
    public class ShipCard
    {
        public string shipTypeName;
        public PlayerBuildMode.TurretTypes type;
        public int typeInt;
        public bool deployed;
        public bool dead;

        //Honestly if the upgrade counts are being used these could be exclusively used for display
        public int hp;
        public float range;
        public float aoeScale;

        public float rateOfFire;

        public float bulletSpeed; //Bullet speed if projectile turret, pull speed if grapple
        public float bulletDamage; //Damage if attacking turret, healing if repair

        public int targetCount; //Ignore if unaffected by upgrade
        public float stunTimer; //Ignore if unable to stun

        public int value; //Total cost of upgrades - used for scrap deploy cost

        //Min 0, Max 3
        public int healthUpgradeCount;
        public int damageUpgradeCount;
        public int rangeUpgradeCount;
        public int rofUpgradeCount;
        public int aoeUpgradeCount;
        public int targetCountUpgradeCount;
        public int stunUpgradeCount;

        public bool hasBullets = false;
        public bool hasRange = false;
        public bool hasROF = false;
        public bool hasAOE = false;
        public bool hasTargetUpgrade = false;
        public bool hasStun = false;

        public ShipCard(int type, int healthUpCo = 0, int damageUpCo = 0, int rangeUpCo = 0, int rofUpCo = 0, int aoeUpCo = 0, int targetCUpCo = 0, int stunUpCo = 0)
        {
            this.type = (PlayerBuildMode.TurretTypes)type;
            typeInt = type;
            healthUpgradeCount = healthUpCo;
            damageUpgradeCount = damageUpCo;
            rangeUpgradeCount = rangeUpCo;
            rofUpgradeCount = rofUpCo;
            aoeUpgradeCount = aoeUpCo;
            targetCountUpgradeCount = targetCUpCo;
            stunUpgradeCount = stunUpCo;

            switch (type)
            {
                case 1:
                    shipTypeName = "Light Gunner";
                    hasBullets = true;
                    hasRange = true;
                    hasROF = true;
                    break;
                case 2:
                    shipTypeName = "Rocket";
                    hasBullets = true;
                    hasRange = true;
                    hasROF = true;
                    hasAOE = true;
                    break;
                case 3:
                    shipTypeName = "Grapple";
                    hasRange = true;
                    hasTargetUpgrade = true;
                    break;
                case 4:
                    shipTypeName = "Anti-Projectile";
                    hasBullets = true;
                    hasRange = true;
                    hasTargetUpgrade = true;
                    hasROF = true;
                    break;
                case 5:
                    shipTypeName = "Repair";
                    hasAOE = true;
                    hasROF = true;
                    break;
                case 6:
                    shipTypeName = "Heavy Gunner";
                    hasBullets = true;
                    hasRange = true;
                    hasROF = true;
                    break;
                case 7:
                    shipTypeName = "Shieldbreaker";
                    hasRange = true;
                    hasROF = true;
                    hasAOE = true;
                    break;
                case 8:
                    shipTypeName = "Cannon";
                    hasBullets = true;
                    hasRange = true;
                    hasROF = true;
                    break;
                case 9:
                    shipTypeName = "Harvester";
                    break;
                case 10:
                    shipTypeName = "Stun";
                    hasRange = true;
                    hasAOE = true;
                    hasROF = true;
                    hasStun = true;
                    break;

                default: break;
            }
        }
        //Don't handle costs in these scripts
        public void upgradeHealth()
        {
            //This check will also be in place for shop, just in case here
            if(healthUpgradeCount < 3)
            {
                healthUpgradeCount++;
            }
        }
        public void upgradeDamage()
        {
            if (damageUpgradeCount < 3)
            {
                damageUpgradeCount++;
            }
        }
        public void upgradeRange()
        {
            if (rangeUpgradeCount < 3)
            {
                rangeUpgradeCount++;
            }
        }
        public void upgradeROF()
        {
            if (rofUpgradeCount < 3)
            {
                rofUpgradeCount++;
            }
        }
        public void upgradeAOE()
        {
            if (aoeUpgradeCount < 3)
            {
                aoeUpgradeCount++;
            }
        }
        public void upgradeTargetCount()
        {
            if (targetCountUpgradeCount < 3)
            {
                targetCountUpgradeCount++;
            }
        }
        public void upgradeStun()
        {
            if (stunUpgradeCount < 3)
            {
                stunUpgradeCount++;
            }
        }

        public void parseValues()
        {
            hp = baseTurrets[typeInt].hp + BaseTurretValues.hpUpgrades[healthUpgradeCount];
            if (hasBullets) bulletDamage = Mathf.CeilToInt((float)baseTurrets[typeInt].bulletDamage * BaseTurretValues.damageUpgrades[damageUpgradeCount]);
            if (hasRange) range = baseTurrets[typeInt].range * BaseTurretValues.rangeUpgrades[rangeUpgradeCount];
            if (hasROF) rateOfFire = baseTurrets[typeInt].rateOfFire * BaseTurretValues.rofUpgrades[rofUpgradeCount];
            if (hasAOE && typeInt == 2) aoeScale = 5 * BaseTurretValues.aoeUpgrades[aoeUpgradeCount];
            else if (hasAOE && typeInt == 5) aoeScale = baseTurrets[typeInt].range * BaseTurretValues.aoeUpgrades[aoeUpgradeCount];
            else if (hasAOE && typeInt == 7) aoeScale = 1 * BaseTurretValues.aoeUpgrades[aoeUpgradeCount];
            else if (hasAOE && typeInt == 10) aoeScale = 1 * BaseTurretValues.aoeUpgrades[aoeUpgradeCount];
            if (hasTargetUpgrade) targetCount = baseTurrets[typeInt].targetCount + BaseTurretValues.targetCountUpgrades[targetCountUpgradeCount];
            if (hasStun) stunTimer = baseTurrets[typeInt].stunTimer * BaseTurretValues.stunUpgrades[stunUpgradeCount];
            value = baseTurrets[typeInt].cost + (healthUpgradeCount * BaseTurretValues.healthUpgradeCost) + (damageUpgradeCount * BaseTurretValues.damageUpgradeCost) + (rangeUpgradeCount * BaseTurretValues.rangeUpgradeCost) + (rofUpgradeCount * BaseTurretValues.rofUpgradeCost) + (aoeUpgradeCount * BaseTurretValues.aoeUpgradeCost) + (targetCountUpgradeCount * BaseTurretValues.targetCountUpgradeCost);
        }
    }
    public class BaseTurretValues
    {
        public int type;
        public int hp;

        public float bulletSpeed; //Bullet speed if projectile turret, pull speed if grapple
        public int bulletDamage; //Damage if attacking turret, healing if repair

        //Range if normal turret, AoE Scale if Repair
        public float range;
        public float aoeScale;

        public float rateOfFire;

        public int targetCount; //Ignore if unaffected by upgrade
        public float stunTimer; //Ignore if unable to stun

        public int cost;

        public static int healthUpgradeCost = 75;
        public static int damageUpgradeCost = 50;
        public static int rangeUpgradeCost = 50;
        public static int rofUpgradeCost = 50;
        public static int aoeUpgradeCost = 75;
        public static int targetCountUpgradeCost = 100;
        public static int stunUpgradeCost = 50;

        //Upgrade Values
        public static int[] hpUpgrades = {0, 10, 20, 30}; //ADDITITIVE
        public static float[] damageUpgrades = { 1, 1.25f, 1.5f, 1.75f };//MULTIPLICATIVE - Because damage is an int, we round up for calculations.
        public static float[] rangeUpgrades = { 1, 1.25f, 1.75f, 2.5f }; //MULTIPLICATIVE
        public static float[] rofUpgrades = { 1, 1.25f, 1.5f, 2 }; //MULTIPLICATIVE
        public static float[] aoeUpgrades = { 1, 1.33f, 1.66f, 2 }; //MULTIPLICATIVE
        public static int[] targetCountUpgrades = { 0,1,2,4 }; //ADDITITIVE
        public static float[] stunUpgrades = { 1, 1.33f, 1.66f, 2 };//MULTIPLICATIVE

        public BaseTurretValues(int type, int hp, float range, float rateOfFire, float bulletSpeed, int bulletDamage, int targetCount, float stunTimer, int cost)
        {
            this.type = type;
            this.hp = hp;
            this.range = range;
            this.rateOfFire = rateOfFire;
            this.bulletSpeed = bulletSpeed;
            this.bulletDamage = bulletDamage;
            this.targetCount = targetCount;
            this.stunTimer = stunTimer;
            this.cost = cost;
        }
    }
    //Turret Parameters
    public static BaseTurretValues[] baseTurrets = {
        //  #   HP      Rng/AoE RoF     BulSpe  Dmg     Trg#    Stun    BaseCost
        new(0,  25,     5,      0.33f,  7,      8,      0,      0,      50),    //Base - Just to not break shit
        new(1,  25,     9,      4,      7,      8,      0,      0,      100),   //Gunner
        new(2,  50,     15,     0.3f,   10,     20,     0,      0,      150),   //Rocket
        new(3,  25,     10,     0,      0,      0,      1,      0,      100),   //Grapple
        new(4,  35,     15,     2,      10,     5,      1,      0,      150),   //Anti Projectile
        new(5,  25,     3.5f,   0.5f,   10,     0,      0,      0,      200),   //Repair
        new(6,  25,     12,     3,      7,      12,     0,      0,      120),   //Heavy Gunner
        new(7,  75,     3,      1f,     7,      12,     0,      0,      100),   //Anti Shield
        new(8,  75,     20,     0.15f,  7,      1,      0,      0,      200),   //Cannon
        new(9,  100,    100,    0,      0,      0,      1,      0,      200),   //Harvester
        new(10, 25,     10,     3,      12,     0,      0,      1,      100)    //Stun
    };

    // NOTES ABOUT BASE TURRET VALUES
    //
    // Parameters 
    //
    // For most turrets, only one of Range or AOE is used. Because rocket utilizes both range and AOE, it has the AOE value baked in as a unique variable.
}
