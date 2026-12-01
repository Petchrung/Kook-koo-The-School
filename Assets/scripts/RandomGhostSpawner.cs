
using UnityEngine;
using UnityEngine.AI;

public class RandomGhostSpawner : MonoBehaviour
{
    [Header("Ghost Prefab")]
    public GameObject ghostPrefab;

    [Header("Spawn Points")]
    public Transform[] spawnPoints;

    [Header("Spawn Settings")]
    public int spawnCount = 1;
    public float sampleRadius = 3f;

    void Start()
    {
        SpawnGhost();
    }

    void SpawnGhost()
    {
        if (ghostPrefab == null)
        {
            Debug.LogWarning("ยังไม่ได้ใส่ Ghost Prefab!");
            return;
        }

        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogWarning("ยังไม่ได้ใส่ Spawn Points!");
            return;
        }

        if (spawnCount > spawnPoints.Length)
        {
            Debug.LogWarning("จำนวนจุดเกิดไม่เพียงพอ!");
            return;
        }

        // สุ่มตำแหน่งเกิดโดยไม่ซ้ำ
        for (int i = 0; i < spawnCount; i++)
        {
            int randomIndex = Random.Range(
                0,
                spawnPoints.Length
            );

            Transform point = spawnPoints[randomIndex];

            // เอาจุดที่ใช้แล้วออก
            spawnPoints[randomIndex] = spawnPoints[spawnPoints.Length - 1];

            System.Array.Resize(
                ref spawnPoints,
                spawnPoints.Length - 1
            );

            // ตรวจสอบตำแหน่งบน NavMesh
            NavMeshHit hit;

            if (NavMesh.SamplePosition(
                point.position,
                out hit,
                sampleRadius,
                NavMesh.AllAreas))
            {
                Instantiate(
                    ghostPrefab,
                    hit.position,
                    point.rotation
                );
            }
            else
            {
                Debug.LogWarning(
                    "จุดเกิดผีไม่ได้อยู่ใกล้ NavMesh: " + point.name
                );
            }
        }
    }
}