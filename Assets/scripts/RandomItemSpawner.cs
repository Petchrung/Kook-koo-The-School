
using UnityEngine;
using System.Collections.Generic;

public class RandomItemSpawner : MonoBehaviour
{
    [Header("Item Prefabs")]
    public GameObject[] itemPrefabs;

    [Header("Spawn Points")]
    public Transform[] spawnPoints;

    [Header("Spawn Settings")]
    public int cardCount = 5;
    public int keyCount = 1;

    void Start()
    {
        List<Transform> availablePoints =
            new List<Transform>(spawnPoints);

        // สุ่มเกิด Card
        SpawnItem(0, cardCount, availablePoints);

        // สุ่มเกิด Key
        SpawnItem(1, keyCount, availablePoints);

        Debug.Log("สุ่มเกิดไอเทมเรียบร้อย!");
    }

    void SpawnItem(int itemIndex, int amount,
                   List<Transform> points)
    {
        if (itemPrefabs.Length <= itemIndex ||
            itemPrefabs[itemIndex] == null)
            return;

        for (int i = 0; i < amount; i++)
        {
            if (points.Count == 0)
                break;

            int randomIndex =
                Random.Range(0, points.Count);

            Transform point = points[randomIndex];

            Instantiate(
                itemPrefabs[itemIndex],
                point.position,
                point.rotation
            );

            points.RemoveAt(randomIndex);
        }
    }
}