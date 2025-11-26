using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectiveSpawner : MonoBehaviour
{
    public GameObject objectivePrefab;
    public Transform[] spawnPoints;
    public float delayBetweenSpawns = 0.69f;
    public float minSeparationDistance = 6f;

    private bool[] occupied;
    private Transform lastSpawnPoint;

    private void Start()
    {
        occupied = new bool[spawnPoints.Length];
        StartCoroutine(SpawnLoop());
    }

    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            List<int> available = GetSeparatedSpawnIndices();

            if (available.Count > 0)
            {
                int index = available[Random.Range(0, available.Count)];
                SpawnObjectiveAt(index);
            }

            yield return new WaitForSeconds(delayBetweenSpawns);
        }
    }

    private List<int> GetSeparatedSpawnIndices()
    {
        List<int> available = new List<int>();

        for (int i = 0; i < spawnPoints.Length; i++)
        {
            if (occupied[i]) continue;

            if (lastSpawnPoint == null || Vector3.Distance(spawnPoints[i].position, lastSpawnPoint.position) > minSeparationDistance)
            {
                available.Add(i);
            }
        }

        if (available.Count == 0)
        {
            for (int i = 0; i < spawnPoints.Length; i++)
            {
                if (!occupied[i])
                    available.Add(i);
            }
        }

        return available;
    }

    private void SpawnObjectiveAt(int index)
    {
        Transform point = spawnPoints[index];
        GameObject obj = Instantiate(objectivePrefab, point.position, point.rotation);

        if (obj.TryGetComponent<TargetObjective>(out TargetObjective objective))
            objective.Initialize(this, index);

        occupied[index] = true;
        lastSpawnPoint = point;
    }

    public void FreeSpawnPoint(int index)
    {
        if (index >= 0 && index < occupied.Length)
            occupied[index] = false;
    }
}
