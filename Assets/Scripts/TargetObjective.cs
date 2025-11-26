using UnityEngine;

public class TargetObjective : MonoBehaviour
{
    public float lifeTime = 1.69f;

    private ObjectiveSpawner spawner;
    private int spawnIndex;
    private float timer;

    private void Start()
    {
        lifeTime = Random.Range(1.8f, 2.5f);
        timer = lifeTime;
    }


    private void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0f)
            Despawn();
    }

    public void Initialize(ObjectiveSpawner assignedSpawner, int index)
    {
        spawner = assignedSpawner;
        spawnIndex = index;
    }

    public void TakeDamage(int amount)
    {
        GameManager.Instance.OnObjectiveDestroyed(); // suma tiempo y kills
        Despawn();
    }

    private void Despawn()
    {
        if (spawner != null)
            spawner.FreeSpawnPoint(spawnIndex);

        Destroy(gameObject);
    }
}
