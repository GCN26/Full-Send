using UnityEngine;

public abstract class PlayerWeaponBaseClass
{
    public int damage;
    public int ammoCount;
    public float bulletSpeed;
    public PlayerMovement player;

    /// <summary>
    /// Sets base variables for weapons.
    /// </summary>
    public abstract void SetVariables();

    /// <summary>
    /// Actions to be performed on firing of weapon.
    /// </summary>
    public void FireWeapon()
    {

    }

    /// <summary>
    /// Actions to be performed on reloading of weapon.
    /// </summary>
    public void ReloadWeapon()
    {

    }

    /// <summary>
    /// Actions to be performed when switching to this weapon.
    /// </summary>
    /// <param name="player"></param>
    public void OnSwitch(PlayerMovement player)
    {
        SetVariables();
        this.player = player;
        player.OnWeaponSwitch(this);
    }
}
