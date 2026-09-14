using UnityEngine;

public class PlayerWeaponSniper : PlayerWeaponBaseClass
{
    public override void SetVariables()
    {
        damage = 15;
        bulletSpeed = 20;
    }

    public new void FireWeapon()
    {
        base.FireWeapon();
    }
    public new void ReloadWeapon()
    {
        base.ReloadWeapon();
    }
}
