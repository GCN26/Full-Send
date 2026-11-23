using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeUIPanel : MonoBehaviour
{
    public Image[] upgradeBars;
    [SerializeField] private Sprite barEmpty,barFilled;
    public int upgradeCount;
    [SerializeField] private int maxUpgradeCount = 3;
    public Button downB, upB;

    public int minUpgradeAmt = 0;

    public TextMeshProUGUI buttonName, buttonCost;
    public Image buttonIconObj;
    public GameObject thisObject;

    public ShopHandler handler;

    public ShopHandler.upgrade Upgrade;
    public int cost;

    private void Start()
    {
        changeSprites();
    }
    public void increaseUpgrade()
    {
        upgradeCount++;
        upgradeCount = Mathf.Min(maxUpgradeCount, upgradeCount);
        changeSprites();
        cost = ((upgradeCount - minUpgradeAmt) * Upgrade.cost);
        handler.updateTotalCostTMP();
        buttonCost.text = "Cost: $" + cost;
    }
    public void decreaseUpgrade() 
    { 
        upgradeCount--;
        upgradeCount = Mathf.Max(minUpgradeAmt, upgradeCount);
        changeSprites();
        cost = ((upgradeCount - minUpgradeAmt) * Upgrade.cost);
        handler.updateTotalCostTMP();
        buttonCost.text = "Cost: $" + cost;
    }
    public void changeSprites()
    {
        foreach (var item in upgradeBars)
        {
            item.sprite = barEmpty;
        }
        for (int i = 0; i < upgradeCount; i++)
        {
            upgradeBars[i].sprite = barFilled;
        }


        if (upgradeCount == minUpgradeAmt) downB.gameObject.SetActive(false);
        else if (!downB.gameObject.activeSelf) downB.gameObject.SetActive(true);

        if (upgradeCount == maxUpgradeCount) upB.gameObject.SetActive(false);
        else if (!upB.gameObject.activeSelf) upB.gameObject.SetActive(true);
    }
    public void buttonSetup(ShopHandler.upgrade upgrade)
    {
        Upgrade = upgrade;
        buttonName.text = upgrade.name;
        buttonCost.text = "";
        buttonIconObj.sprite = upgrade.image;
    }
    public void setVariables(int minUpgrades)
    {
        minUpgradeAmt = minUpgrades;
        upgradeCount = minUpgradeAmt;
    }
}
