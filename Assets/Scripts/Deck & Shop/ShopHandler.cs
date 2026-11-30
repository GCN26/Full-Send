using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopHandler : MonoBehaviour
{
    public TurretMenu menu;
    [SerializeField] private ShopButton buttonPrefab;
    [SerializeField] private UpgradeUIPanel panelPrefab;
    [SerializeField] private Transform shopButtonContainer;

    [SerializeField] private TextMeshProUGUI moneyDisplay;

    public upgrade[] upgrades;
    private List<ShopButton> shopButtons = new();
    private List<UpgradeUIPanel> upgradeUIPanels = new();

    public GlobalBlackboard.ShipCard shipRef;

    public TextMeshProUGUI costText;
    public Button buyButton;
    public TextMeshProUGUI buyButtonText;

    [SerializeField] private List<turretShopDisplay> shopTurrets;
    [SerializeField] private Image turretSprite, cannonSprite;
    private bool upgradeMode = false;

    private Vector3 mainCoords;
    public bool placing = false;
    private float tweenTimer;
    private float tweenSpeed = 4;

    void Start()
    {
        mainCoords = this.transform.position;
        updateMoney();
        setUpShop();
    }
    private void Update()
    {
        if (placing)
        {
            if (tweenTimer < 1)
            {
                tweenTimer += Time.deltaTime * tweenSpeed * 1.5f;
                //tweenTimer = Mathf.Min(tweenTimer, 3);
                if (tweenTimer >= 1)
                {
                    tweenTimer = 2.25f;
                }
            }
            this.transform.position = Vector3.Lerp(mainCoords, mainCoords + new Vector3(mainCoords.x * 3, 0, 0), tweenTimer);
        }
        else if (!placing)
        {
            if (tweenTimer > 0)
            {
                tweenTimer -= Time.deltaTime * tweenSpeed;
                tweenTimer = Mathf.Max(tweenTimer, 0);
            }
            this.transform.position = Vector3.Lerp(mainCoords, mainCoords + new Vector3(mainCoords.x * 3, 0, 0), tweenTimer);
        }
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
        upgrades[6].cost = GlobalBlackboard.BaseTurretValues.stunUpgradeCost;

        for (int i = 0; i < upgrades.Length; i++)
        {
            upgrades[i].id = i;
            //ShopButton button = Instantiate(buttonPrefab, shopButtonContainer);
            UpgradeUIPanel panel = Instantiate(panelPrefab, shopButtonContainer);
            panel.handler = this;

            panel.buttonSetup(upgrades[i]);
            upgradeUIPanels.Add(panel);
            panel.gameObject.SetActive(false);
        }
    }
    public void updateMoney()
    {
        moneyDisplay.text = "Money: " + GlobalBlackboard.money.ToString();
    }
    public void enableRelevantButtons(GlobalBlackboard.ShipCard ship)
    {
       // enableUpgrade();
        shipRef = ship;
        int maxUpgradeCount = 3;
        //NOTE - Might have to rework if upgrade counts get changed
        upgradeUIPanels[0].gameObject.SetActive(true); //health
        upgradeUIPanels[1].gameObject.SetActive(ship.hasBullets);
        upgradeUIPanels[2].gameObject.SetActive(ship.hasRange);
        upgradeUIPanels[3].gameObject.SetActive(ship.hasROF);
        upgradeUIPanels[4].gameObject.SetActive(ship.hasAOE);
        upgradeUIPanels[5].gameObject.SetActive(ship.hasTargetUpgrade);
        upgradeUIPanels[6].gameObject.SetActive(ship.hasStun);

        upgradeUIPanels[0].setVariables(ship.healthUpgradeCount);
        upgradeUIPanels[1].setVariables(ship.damageUpgradeCount);
        upgradeUIPanels[2].setVariables(ship.rangeUpgradeCount);
        upgradeUIPanels[3].setVariables(ship.rofUpgradeCount);
        upgradeUIPanels[4].setVariables(ship.aoeUpgradeCount);
        upgradeUIPanels[5].setVariables(ship.targetCountUpgradeCount);
        upgradeUIPanels[6].setVariables(ship.stunUpgradeCount);

        cannonSprite.sprite = shopTurrets[ship.typeInt].cannonSprite;
        cannonSprite.rectTransform.localPosition = shopTurrets[ship.typeInt].pivotOffset;
        cannonSprite.rectTransform.pivot = shopTurrets[ship.typeInt].cannonSprite.pivot / shopTurrets[ship.typeInt].dimensions;
        cannonSprite.rectTransform.sizeDelta = shopTurrets[ship.typeInt].dimensions*10;
        cannonSprite.transform.localEulerAngles = new Vector3(0,0,shopTurrets[ship.typeInt].zAngle);

        foreach(var upgrade in upgradeUIPanels)
        {
            upgrade.changeSprites();
        }
    }
    public void enableRelevantButtonsBuyMode(GlobalBlackboard.ShipCard ship)
    {
        // enableUpgrade();
        shipRef = ship;
        int maxUpgradeCount = 3;
        //NOTE - Might have to rework if upgrade counts get changed
        upgradeUIPanels[0].gameObject.SetActive(true); //health
        upgradeUIPanels[1].gameObject.SetActive(ship.hasBullets);
        upgradeUIPanels[2].gameObject.SetActive(ship.hasRange);
        upgradeUIPanels[3].gameObject.SetActive(ship.hasROF);
        upgradeUIPanels[4].gameObject.SetActive(ship.hasAOE);
        upgradeUIPanels[5].gameObject.SetActive(ship.hasTargetUpgrade);
        upgradeUIPanels[6].gameObject.SetActive(ship.hasStun);

        cannonSprite.sprite = shopTurrets[ship.typeInt].cannonSprite;
        cannonSprite.rectTransform.localPosition = shopTurrets[ship.typeInt].pivotOffset;
        cannonSprite.rectTransform.pivot = shopTurrets[ship.typeInt].cannonSprite.pivot / shopTurrets[ship.typeInt].dimensions;
        cannonSprite.rectTransform.sizeDelta = shopTurrets[ship.typeInt].dimensions * 10;
        cannonSprite.transform.localEulerAngles = new Vector3(0, 0, shopTurrets[ship.typeInt].zAngle);

        costText.text = "Total Cost: $" + GlobalBlackboard.baseTurrets[ship.typeInt].cost;

    }

    public void purchaseAllUpgrades()
    {
        int totalCost = 0;
        for(int i = 0; i < upgradeUIPanels.Count;i++)
        {
            totalCost += (upgradeUIPanels[i].upgradeCount - upgradeUIPanels[i].minUpgradeAmt) * upgrades[i].cost;
        }
        if(GlobalBlackboard.money >= totalCost)
        {
            GlobalBlackboard.money -= totalCost;

            foreach(UpgradeUIPanel panel in upgradeUIPanels)
            {
                for(int i = 0; i < panel.upgradeCount-panel.minUpgradeAmt; i++)
                {
                    Debug.Log("UC"+i+ ":" + panel.upgradeCount);
                    menu.upgradeShip(panel.Upgrade.id);
                }
            }

            updateTotalCostTMP();
        }
        for (int i = 0; i < upgradeUIPanels.Count; i++)
        {
            upgradeUIPanels[i].setVariables(upgradeUIPanels[i].upgradeCount);
        }
        updateMoney();
        foreach (UpgradeUIPanel panel in upgradeUIPanels)
        {
            panel.changeSprites();
        }
    }
    public void updateTotalCostTMP()
    {
        int totalCost = 0;
        for (int i = 0; i < upgradeUIPanels.Count; i++)
        {
            totalCost += (upgradeUIPanels[i].upgradeCount - upgradeUIPanels[i].minUpgradeAmt) * upgrades[i].cost;
        }
        costText.text = "Total Cost: $" + totalCost;

        if(upgradeMode) buyButton.interactable = totalCost > 0;
        //updateMoney();
    }
    public void selectTurretToUpgrade(int listIndex)
    {
        buyButtonText.text = "Buy Upgrades";
        changeButtonToUpgrade();
        enableUpgrade();
        buyButton.interactable = false;
        enableRelevantButtons(GlobalBlackboard.shipDeck[listIndex]);
    }

    public void selectTurretToBuy(int index)
    {
        buyButtonText.text = "Buy Turret";
        changeButtonToBuy(index);
        disableUpgrade();
        buyButton.interactable = true;

        GlobalBlackboard.ShipCard tempShip = new(index);
        enableRelevantButtonsBuyMode(tempShip);

        costText.text = "Total Cost: $" + GlobalBlackboard.baseTurrets[index].cost;
        menu.turretStats.text = "";
    }
    public void disableUpgrade()
    {
        foreach(UpgradeUIPanel panel in upgradeUIPanels)
        {
            panel.downB.interactable = false;
            panel.upB.interactable = false;
        }
        buyButton.interactable = true;
        upgradeMode = false;
    }
    public void enableUpgrade()
    {
        foreach (UpgradeUIPanel panel in upgradeUIPanels)
        {
            panel.downB.interactable = true;
            panel.upB.interactable = true;
        }
        upgradeMode = true;
    }
    private void changeButtonToBuy(int index)
    {
        buyButton.onClick.RemoveAllListeners();
        buyButton.onClick.AddListener(() => menu.buyTurret(index));
        buyButton.onClick.AddListener(() => updateMoney());
        buyButton.interactable = true;
        costText.text = "Total Cost: $" + GlobalBlackboard.baseTurrets[index].cost;
    }
    private void changeButtonToUpgrade()
    {
        buyButton.onClick.RemoveAllListeners();
        buyButton.onClick.AddListener(() => purchaseAllUpgrades());
        buyButton.interactable = false;
    }

    [System.Serializable]
    public class upgrade
    {
        public int id;
        public string name;
        public int cost;
        public Sprite image;
    }
    [System.Serializable]
    public class turretShopDisplay
    {
        public Sprite cannonSprite;
        public Vector2 pivotOffset;
        public Vector2 dimensions;
        public float zAngle;
    }
}
