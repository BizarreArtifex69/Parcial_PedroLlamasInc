using UnityEngine;

public class WeaponManager : MonoBehaviour
{
    public Transform weaponHolder;
    public Transform weaponSpawnPoint;
    public GunData weaponData;

    private Gun currentWeapon;

    private void Start()
    {
        if (weaponData != null)
            EquipWeapon(weaponData);
        else
            Debug.LogError("No se asignó el GunData en WeaponManager.");
    }

    private void EquipWeapon(GunData data)
    {
        GameObject newGunObj = Instantiate(data.prefab, weaponHolder);

        newGunObj.transform.localPosition = Vector3.zero; // posición relativa exacta
        newGunObj.transform.localRotation = Quaternion.identity; // sin rotación

        currentWeapon = newGunObj.GetComponent<Gun>();
        currentWeapon.data = data;
    }

    public void TryShoot()
    {
        currentWeapon?.TryShoot();
    }

    public void TryReload()
    {
        currentWeapon?.Reload();
    }

    private void OnDrawGizmos()
    {
        if (currentWeapon != null && Camera.main != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawRay(Camera.main.transform.position, Camera.main.transform.forward * currentWeapon.data.range);
        }
    }
}
