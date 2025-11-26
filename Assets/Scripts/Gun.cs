using UnityEngine;

public class Gun : MonoBehaviour
{
    public GunData data;
    public GameObject hitEffectPrefab; 

    private int currentAmmo;
    private float nextShootTime;
    private Camera cam;
    private bool isReloading = false;
    private ReloadMessage reloadMessage;

    private void Start()
    {
        cam = Camera.main;
        currentAmmo = data.magazineSize;

        reloadMessage = FindObjectOfType<ReloadMessage>();  
    }

    private void Update()
    {
        if (isReloading)
            return;

        if (UnityEngine.Input.GetMouseButtonDown(0))
            TryShoot();

        if (UnityEngine.Input.GetKeyDown(KeyCode.R))
            Reload();
    }

    public void TryShoot()
    {
        if (Time.time < nextShootTime || isReloading)
            return;

        if (currentAmmo <= 0)
        {
            Reload();
            return;
        }

        currentAmmo--;
        nextShootTime = Time.time + 1f / data.fireRate;

        Vector3 origin = cam.transform.position;
        Vector3 direction = cam.transform.forward;

        if (Physics.Raycast(origin, direction, out RaycastHit hit, data.range, data.hitMask))
        {

            if (hit.collider.TryGetComponent<TargetObjective>(out TargetObjective target))
            {
                target.TakeDamage(data.damage);
                Debug.Log(" Objetivo impactado");
            }

            if (hitEffectPrefab != null)
                Instantiate(hitEffectPrefab, hit.point, Quaternion.LookRotation(hit.normal));
        }

    }

    public void Reload()
    {
        if (!isReloading)
            StartCoroutine(ReloadRoutine());
    }

    private System.Collections.IEnumerator ReloadRoutine()
    {
        isReloading = true;
        reloadMessage?.Show();

        yield return new WaitForSeconds(data.reloadTime);

        currentAmmo = data.magazineSize;
        isReloading = false;
        reloadMessage?.Hide();
    }

    private void OnDrawGizmos()
    {
        if (Camera.main != null && data != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawRay(Camera.main.transform.position, Camera.main.transform.forward * data.range);
        }
    }
}
