using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class ShopHandler : MonoBehaviour
{
    public TurretMenu menu;
    [SerializeField] private ShopButton buttonPrefab;
    [SerializeField] private Transform shopButtonContainer;

    [SerializeField] private TextMeshProUGUI moneyDisplay;

    public upgrade[] upgrades;
    private List<ShopButton> shopButtons = new();

    private GlobalBlackboard.ShipCard shipRef;

    void Start()
    {
        updateMoney();
        setUpShop();
    }
    private void OnDisable()
    {
        shipRef = null;
        foreach(ShopButton bttn in shopButtons)
        {
            bttn.thisButton.interactable = false;
        }
        menu.selectedId = -1;
        menu.turretStats.text = "";
        foreach (TurretMenuButton button in menu.buttons)
        {
            button.updateButton();
            button.thisButton.image.color = Color.white;
        }
    }

    public void setUpShop()
    {
        upgrades[0].cost = GlobalBlackboard.BaseTurretValues.healthUpgradeCost;
        upgrades[1].cost = GlobalBlackboard.BaseTurretValues.damageUpgradeCost;
        upgrades[2].cost = GlobalBlackboard.BaseTurretValues.rangeUpgradeCost;
        upgrades[3].cost = GlobalBlackboard.BaseTurretValues.rofUpgradeCost;
        upgrades[4].cost = GlobalBlackboard.BaseTurretValues.aoeUpgradeCost;
        upgrades[5].cost = GlobalBlackboard.BaseTurretValues.targetCountUpgradeCost;

        for (int i = 0; i < upgrades.Length; i++)
        {
            upgrades[i].id = i;
            ShopButton button = Instantiate(buttonPrefab, shopButtonContainer);
            button.handler = this;

            button.buttonSetup(upgrades[i]);
            shopButtons.Add(button);
            button.thisButton.interactable = false;
        }
    }
    public void updateMoney()
    {
        moneyDisplay.text = "Money: " + GlobalBlackboard.money.ToString();
        if (shipRef != null) enableRelevantButtons(shipRef);
    }
    public void enableRelevantButtons(GlobalBlackboard.ShipCard ship)
    {
        shipRef = ship;
        int maxUpgradeCount = 3;
        //NOTE - Might have to rework if upgrade counts get changed
        shopButtons[0].thisButton.interactable = ship.healthUpgradeCount < maxUpgradeCount; //health
        shopButtons[1].thisButton.interactable = ship.hasBullets && ship.damageUpgradeCount < maxUpgradeCount;
        shopButtons[2].thisButton.interactable = ship.hasRange && ship.rangeUpgradeCount < maxUpgradeCount;
        shopButtons[3].thisButton.interactable = ship.hasROF && ship.rofUpgradeCount < maxUpgradeCount;
        shopButtons[4].thisButton.interactable = ship.hasAOE && ship.aoeUpgradeCount < maxUpgradeCount;
        shopButtons[5].thisButton.interactable = ship.hasTargetUpgrade && ship.targetCountUpgradeCount < maxUpgradeCount;
    }

    [System.Serializable]
    public class upgrade
    {
        public int id;
        public string name;
        public int cost;
        public Sprite image;
    }
}
