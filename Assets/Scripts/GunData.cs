using UnityEngine;

[CreateAssetMenu(fileName = "GunData", menuName = "Guns/New Gun Data")]
public class GunData : ScriptableObject
{
    public string gunName;
    public GameObject prefab;
    public float fireRate;
    public float range;
    public int magazineSize;
    public float reloadTime = 1.5f;
    public int damage;
    public LayerMask hitMask;
}
