using UnityEngine;

public class PlayerInputHandler : MonoBehaviour
{
    private DeafaultInput input;
    private WeaponManager weaponManager;

    private void Awake()
    {
        input = new DeafaultInput();
        input.Enable();
        weaponManager = GetComponent<WeaponManager>();
    }

    private void Update()
    {
        if (input.Weapons.Fire.WasPressedThisFrame())
            weaponManager.TryShoot();

        if (input.Weapons.Reload.WasPressedThisFrame())
            weaponManager.TryReload();
    }
}
