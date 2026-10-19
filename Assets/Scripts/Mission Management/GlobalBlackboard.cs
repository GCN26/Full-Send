using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class GlobalBlackboard : MonoBehaviour
{
    //Mission Blackboard
    public static Blackboard blackboard = new Blackboard();
    public static int seed = 0;
    public static int money = 1000;
    public static int savedId = 0;
    public static List<bool> savedActiveStates;

    public static List<ShipCard> shipDeck;
    
    public ShipCard buyShip(int type)
    {
        return new ShipCard(type);
    }
    public void upgradeShip(out ShipCard ship, int upgradeIndex)
    {
        switch (upgradeIndex)
        {
        }
    }

    public int healthUpgradeCost = 75;
    public int damageUpgradeCost = 100;
    public int rangeUpgradeCost = 100;
    public int rofUpgradeCost = 100;
    public int aoeUpgradeCost = 150;
    public int targetCountUpgradeCost = 200;
    public int stunUpgradeCount = 150;

    [System.Serializable]
    public class ShipCard
    {
        public PlayerBuildMode.TurretTypes type;
        public bool deployed;

        //Honestly if the upgrade counts are being used these could be exclusively used for display
        public int hp;
        public float range;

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
        //Get v

        public ShipCard(int type, int healthUpCo = 0, int damageUpCo = 0, int rangeUpCo = 0, int rofUpCo = 0, int aoeUpCo = 0, int targetCUpCo = 0, int stunUpCo = 0)
        {
            this.type = (PlayerBuildMode.TurretTypes)type;
            healthUpgradeCount = healthUpCo;
            damageUpgradeCount = damageUpCo;
            rangeUpgradeCount = rangeUpCo;
            rofUpgradeCount = rofUpCo;
            aoeUpgradeCount = aoeUpCo;
            targetCountUpgradeCount = targetCUpCo;
            stunUpgradeCount = stunUpCo;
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
    }
    public class BaseTurretValues
    {
        public int hp;
        public float range; //Range if normal turret, AoE Scale if Repair

        public float rateOfFire;

        public float bulletSpeed; //Bullet speed if projectile turret, pull speed if grapple
        public float bulletDamage; //Damage if attacking turret, healing if repair

        public int targetCount; //Ignore if unaffected by upgrade
        public float stunTimer; //Ignore if unable to stun

        public int cost;

        public BaseTurretValues(int hp, float range, float rateOfFire, float bulletSpeed, float bulletDamage, int targetCount, float stunTimer, int cost)
        {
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
    public BaseTurretValues[] baseTurrets = {
        new(25,5,0.33f,7,8,0,0,50), //Base - Just to not break shit
        new(25,5,0.33f,7,8,0,0,100), //Gunner
        new(50,15,0.2f,9.9f,10,0,0,150), //Rocket
        new(25,10,0,0,0,1,0,100), //Grapple
        new(35,15,5,10,5,1,0,150), //Anti
        new(25,3.7f,1,10,0,0,0,200) //Repair
    };
}
