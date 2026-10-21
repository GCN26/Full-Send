using TMPro;
using UnityEngine;

public class TestUpgradeDisplay : MonoBehaviour
{
    public GlobalBlackboard.ShipCard ship1, ship2, ship3, ship4;
    public TextMeshProUGUI s1Dis, s2Dis, s3Dis,s4Dis;

    public GlobalBlackboard.ShipCard shipUp;
    public TextMeshProUGUI sUp,moneyDis;

    private void Start()
    {
        GlobalBlackboard.money = 100000;
        ship1 = new(1);
        ship1.parseValues();
        s1Dis.text = returnData(ship1);
        ship2 = new(1, 1, 1, 1, 1);
        ship2.parseValues();
        s2Dis.text = returnData(ship2);
        ship3 = new(1, 2,2,2,2);
        ship3.parseValues();
        s3Dis.text = returnData(ship3);
        ship4 = new(1, 3, 3, 3, 3);
        ship4.parseValues();
        s4Dis.text = returnData(ship4);

        shipUp = new(1);
        shipUp.parseValues();
        sUp.text = returnData(shipUp);
    }

    public string returnData(GlobalBlackboard.ShipCard ship)
    {
        string rString = "";
        rString += "Type: " + (PlayerBuildMode.TurretTypes)ship.typeInt + "\n";
        rString += "HP: " + ship.hp + "\n";
        rString += "Damage: " + ship.bulletDamage + "\n";
        rString += "Range: " + ship.range + "\n";
        rString += "ROF: " + ship.rateOfFire + "\n";
        rString += "Target Count: " + ship.targetCount + "\n";
        rString += "Stun Timer: " + ship.stunTimer + "\n";
        rString += "Cost: " + ship.value;
        return rString;
    }

    public void upgradeFuncs()
    {
        shipUp.parseValues();
        sUp.text = returnData(shipUp);
        moneyDis.text = "Money: " + GlobalBlackboard.money;
    }
    public void upgradeSHP()
    {
        shipUp.upgradeHealth();
        upgradeFuncs();
    }
    public void upgradeSDamage()
    {
        shipUp.upgradeDamage();
        upgradeFuncs();
    }
    public void upgradeSRange()
    {
        shipUp.upgradeRange();
        upgradeFuncs();
    }
    public void upgradeSROF()
    {
        shipUp.upgradeROF();
        upgradeFuncs();
    }
}
