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

    void Start()
    {
        updateMoney();
        setUpShop();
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
    }
    public void enableRelevantButtons(GlobalBlackboard.ShipCard ship)
    {
        shopButtons[0].thisButton.interactable = true; //health
        shopButtons[1].thisButton.interactable = ship.hasBullets;
        shopButtons[2].thisButton.interactable = ship.hasRange;
        shopButtons[3].thisButton.interactable = ship.hasROF;
        shopButtons[4].thisButton.interactable = ship.hasAOE;
        shopButtons[5].thisButton.interactable = ship.hasTargetUpgrade;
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
