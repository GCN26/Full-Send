using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
/// <summary>
/// This script handles everything related to GlobalBlackboard's ship deck. This includes upgrades, removal, purchasing, and placement (when in mission)
/// </summary>
public class TurretMenu : MonoBehaviour
{
    public int page = 0;
    public int pageCount = 0;
    public int itemsPerPage = 8;

    public int selectedId = 0;

    public TextMeshProUGUI turretStats;
    public TextMeshProUGUI pageIndicator;

    public List<TurretMenuButton> buttons;
    public TurretMenuButton buttonPrefab;
    public RectTransform buttonParent;

    public Button next, prev;

    public List<GlobalBlackboard.ShipCard> shipCards;

    public PlayerBuildMode playerBuild;
    public PlayerMovement playerInput;
    public GameObject thisMenu;

    public ShopHandler shop;
    private int currentListIndex;

    private void Start()
    {
        getAllTurrets();
        try{
            playerBuild = FindFirstObjectByType<PlayerBuildMode>();
        }
        catch{ }
        try
        {
            playerInput = FindFirstObjectByType<PlayerMovement>();
        }
        catch { }
        try
        {
            shop = FindFirstObjectByType<ShopHandler>();
        }
        catch { }
    }
    private void Update()
    {
        shipCards = GlobalBlackboard.shipDeck;
    }
    public void upgradeShip(int upgradeIndex)
    {
        GlobalBlackboard.upgradeShip(GlobalBlackboard.shipDeck[selectedId], upgradeIndex);
        turretStats.text = returnData(GlobalBlackboard.shipDeck[selectedId]);
    }

    //Enables placement of selected turret
    public void placeTurret()
    {
        if(selectedId != -1 && playerBuild != null && playerInput != null && !GlobalBlackboard.shipDeck[selectedId].deployed)
        {
            playerBuild.tMenu = this;
            playerBuild.selectTurretType(GlobalBlackboard.shipDeck[selectedId].typeInt);
            playerBuild.currentShip = GlobalBlackboard.shipDeck[selectedId];
            playerInput.switchToBuildMode(new InputAction.CallbackContext());
            //thisMenu.SetActive(false);
            shop.placing = true;
            //GlobalBlackboard.shipDeck[selectedId].deployed = true;

            //Enter a placement mode with player build mode
        }
    }
    public void cancelTurretPlacement()
    {
        //thisMenu.SetActive(true);
        shop.placing = false;
        playerInput.switchToAttackMode(new InputAction.CallbackContext());
        playerBuild.currentShip = null;
        updateAllButtons();
    }

    public void removeSelectedTurret()
    {
        if (selectedId != -1)
        {
            
            GlobalBlackboard.money += GlobalBlackboard.shipDeck[selectedId].value; //Temp?
            GlobalBlackboard.removeFromDeck(selectedId);
            Destroy(buttons[selectedId].gameObject);
            buttons.RemoveAt(selectedId);

            if (selectedId == GlobalBlackboard.shipDeck.Count)
            {
                selectedId--;
            }

            if (selectedId != -1) turretStats.text = returnData(GlobalBlackboard.shipDeck[selectedId]);
            else turretStats.text = "";

            Debug.Log(GlobalBlackboard.shipDeck.Count - 1);

            
        }
        updateAllButtons();
    }
    //NEEDS TO BE UPDATED FOR POTENTIAL FUTURE LOCALIZATIONS
    public string returnData(GlobalBlackboard.ShipCard ship)
    {
        if (shop != null && shop.shipRef != ship) shop.enableRelevantButtons(ship);

        ship.parseValues();
        string rString = "";
        rString += "Type: " + (PlayerBuildMode.TurretTypes)ship.typeInt + "\n";
        rString += "HP: " + ship.hp + "\n";
        rString += "Damage: " + ship.bulletDamage + "\n";
        rString += "Range: " + ship.range + "\n";
        rString += "AOE: " + ship.aoeScale + "\n";
        rString += "ROF: " + ship.rateOfFire + "\n";
        rString += "Target Count: " + ship.targetCount + "\n";
        rString += "Stun Timer: " + ship.stunTimer + "\n";
        rString += "Cost: " + ship.value;

        //Debug.Log("Has Bullets: " + ship.hasBullets);
        //Debug.Log("Has Range: " + ship.hasRange);
        //Debug.Log("Has ROF: " + ship.hasROF);
        //Debug.Log("Has AOE: " + ship.hasAOE);
        //Debug.Log("Has MultiTarget: " + ship.hasTargetUpgrade);
        //Debug.Log("Has Stun: " + ship.hasStun);

        return rString;
    }
    public void updateAllButtons()
    {
        foreach (TurretMenuButton button in buttons)
        {
            button.updateButton();
        }
    }
    public TurretMenuButton addNewButton()
    {
        TurretMenuButton newButton = Instantiate(buttonPrefab, parent: buttonParent);
        newButton.slotId = currentListIndex;
        currentListIndex++;
        newButton.menu = this;
        newButton.updateButton();
        return newButton;
    }
    public void getAllTurrets()
    {
        for(int i = 0; i < GlobalBlackboard.shipDeck.Count;i++)
        {
            buttons.Add(addNewButton());
        }
        updateAllButtons();
    }
    public void buyTurret(int index)
    {
        if (GlobalBlackboard.buyShip(index))
        {
            //pageCount = (GlobalBlackboard.shipDeck.Count - 1) / itemsPerPage;
            buttons.Add(addNewButton());
            updateAllButtons();
            buttons[buttons.Count - 1].clickMe();
        }
        else
        {
            Debug.Log("lmao youre broke");
        }
    }
}
