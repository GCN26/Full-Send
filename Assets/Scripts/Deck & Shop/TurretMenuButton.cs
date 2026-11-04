using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TurretMenuButton : MonoBehaviour
{
    public Button thisButton;
    [SerializeField] private TextMeshProUGUI text;
    [System.NonSerialized] public int slotId;
    [SerializeField] private int baseSlotId;
    private GlobalBlackboard.ShipCard card;

    [SerializeField] private Sprite sprSelect, sprDesel;
    public bool selected = false;

    public TurretMenu menu;
    private void Start()
    {
        slotId = baseSlotId;
        updateButton();
    }
    public void setPage(int page)
    {
        slotId = baseSlotId + (page*menu.itemsPerPage);
        selected = (slotId == menu.selectedId);
        updateButton();
    }

    public void updateButton()
    {
        if (slotId < GlobalBlackboard.shipDeck.Count)
        {
            card = GlobalBlackboard.shipDeck[slotId];
            thisButton.interactable = true;
            text.text = card.shipTypeName;
        }
        else
        {
            card = null;
            thisButton.interactable = false;
            text.text = "";
        }

        if (selected)
        {
            thisButton.image.sprite = sprSelect;
        }
        else
        {
            thisButton.image.sprite = sprDesel;
        }


        //Dismissed turrets should be re-enabled after wave completion
        if (card == null || card.deployed) thisButton.interactable = false;
        else thisButton.interactable = true;
    }

    public void clickMe()
    {
        foreach (TurretMenuButton otherButton in menu.buttons)
        {
            otherButton.selected = false;
            otherButton.updateButton();
        }
        menu.selectedId = slotId;
        menu.turretStats.text = menu.returnData(GlobalBlackboard.shipDeck[slotId]);
        if (menu.shop != null) menu.shop.enableRelevantButtons(GlobalBlackboard.shipDeck[slotId]);
        selected = true;
        updateButton();
    }

    public void shiftUp()
    {
        if (slotId > 0)
        {
            GlobalBlackboard.ShipCard temp = GlobalBlackboard.shipDeck[slotId];
            GlobalBlackboard.shipDeck[slotId] = GlobalBlackboard.shipDeck[slotId - 1];
            GlobalBlackboard.shipDeck[slotId - 1] = temp;
            updateButton();
            if(baseSlotId > 0)
            {
                menu.buttons[baseSlotId-1].updateButton();
            }
        }
    }
    public void shiftDown()
    {
        if (slotId < GlobalBlackboard.shipDeck.Count-2)
        {
            GlobalBlackboard.ShipCard temp = GlobalBlackboard.shipDeck[slotId];
            GlobalBlackboard.shipDeck[slotId] = GlobalBlackboard.shipDeck[slotId + 1];
            GlobalBlackboard.shipDeck[slotId + 1] = temp;
            updateButton();
            if (baseSlotId < menu.itemsPerPage-1)
            {
                menu.buttons[baseSlotId + 1].updateButton();
            }
        }
    }
}
