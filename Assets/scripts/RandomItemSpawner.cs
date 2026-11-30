
using UnityEngine;
using System.Collections.Generic;

public class RandomItemSpawner : MonoBehaviour
{
    [Header("Item Prefabs")]
    public GameObject[] itemPrefabs;

    [Header("Spawn Points")]
    public Transform[] spawnPoints;

    void Start()
    {
        SpawnItems();
    }

    void SpawnItems()
    {
        if (itemPrefabs.Length == 0 ||
            spawnPoints.Length == 0)
        {
            Debug.LogWarning("กรุณาใส่ Prefab และ Spawn Points");
            return;
        }

        if (spawnPoints.Length < itemPrefabs.Length)
        {
            Debug.LogWarning("จุดเกิดไม่เพียงพอ!");
            return;
        }

        List<Transform> availablePoints =
            new List<Transform>(spawnPoints);

        for (int i = 0; i < itemPrefabs.Length; i++)
        {
            int randomPoint = Random.Range(
                0,
                availablePoints.Count
            );

            Transform point = availablePoints[randomPoint];

            availablePoints.RemoveAt(randomPoint);

            Instantiate(
                itemPrefabs[i],
                point.position,
                point.rotation
            );
        }

        Debug.Log("สุ่มเกิดไอเทมครบทุกชนิดแล้ว!");
    }
}