using UnityEngine;

public class ShopMenuOpen : MonoBehaviour
{
    public GameObject ShopMenu;
    public void openMenu()
    {
        ShopMenu.SetActive(!ShopMenu.activeSelf);
    }
}
