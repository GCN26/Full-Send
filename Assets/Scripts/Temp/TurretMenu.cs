using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TurretMenu : MonoBehaviour
{
    public int page = 0;
    public int pageCount = 0;
    public int itemsPerPage = 8;

    public int selectedId = 0;

    public TextMeshProUGUI turretStats;

    public List<TurretMenuButton> buttons;
    public Button next, prev;

    public List<GlobalBlackboard.ShipCard> shipCards;

    public PlayerBuildMode playerBuild;

    private void OnEnable()
    {
        try{
            playerBuild = FindFirstObjectByType<PlayerBuildMode>();
        }
        catch{ }
        GlobalBlackboard.newDeck();
        pageCount = (GlobalBlackboard.shipDeck.Count-1) / itemsPerPage;
    }
    private void Update()
    {
        shipCards = GlobalBlackboard.shipDeck;
    }

    public void nextPage()
    {
        if (page < pageCount)
        {
            page++;
            foreach (TurretMenuButton button in buttons)
            {
                button.setPage(page);
            }
        }
    }
    public void prevPage()
    {
        if (page > 0)
        {
            page--;
            foreach (TurretMenuButton button in buttons)
            {
                button.setPage(page);
            }
        }
    }

    public void placeTurret()
    {
        if(selectedId != -1 && !GlobalBlackboard.shipDeck[selectedId].deployed)
        {
            //GlobalBlackboard.shipDeck[selectedId].deployed = true;

            //Enter a placement mode with player build mode
        }
    }

    public void removeSelectedTurret()
    {
        if (selectedId != -1)
        {
            GlobalBlackboard.money += GlobalBlackboard.shipDeck[selectedId].value; //Temp?
            GlobalBlackboard.removeFromDeck(selectedId);

            if(selectedId == GlobalBlackboard.shipDeck.Count)
            {
                selectedId--;
            }

            if (selectedId != -1) turretStats.text = returnData(GlobalBlackboard.shipDeck[selectedId]);
            else turretStats.text = "";

            Debug.Log(GlobalBlackboard.shipDeck.Count - 1);
            pageCount = (GlobalBlackboard.shipDeck.Count - 1) / itemsPerPage;
            if (pageCount < page)
            {
                page = pageCount;
                foreach (TurretMenuButton button in buttons)
                {
                    button.setPage(page);
                }
            }

            
        }
        foreach (TurretMenuButton button in buttons)
        {
            button.updateButton();
        }
    }
    public string returnData(GlobalBlackboard.ShipCard ship)
    {
        ship.parseValues();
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
}
