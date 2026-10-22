using System.Diagnostics.Tracing;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ShopButton : MonoBehaviour
{
    public TextMeshProUGUI buttonName, buttonCost;
    public Image buttonIconObj;
    public Button thisButton;
    public ShopHandler handler;

    private void Start()
    {
        thisButton = GetComponent<Button>();
    }

    public void buttonSetup(ShopHandler.upgrade upgrade)
    {
        buttonName.text = upgrade.name;
        buttonCost.text = "$" + upgrade.cost;
        buttonIconObj.sprite = upgrade.image;

        thisButton.onClick.RemoveAllListeners();
        thisButton.onClick.AddListener(delegate { handler.menu.upgradeShip(upgrade.id); });
        thisButton.onClick.AddListener(delegate { handler.updateMoney(); });
    }
}
