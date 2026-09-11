using UnityEngine;

public class PlayerWeaponAR : PlayerWeaponBaseClass
{
    public override void SetVariables()
    {
        damage = 3;
        ammoCount = 30;
        bulletSpeed = 10;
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
