using UnityEngine;

public class RuralVillageBuilder : MonoBehaviour
{
    [Header("House Prefab")]
    [SerializeField] private GameObject housePrefab;
    [SerializeField] private int numberOfHouses = 8;
    [SerializeField] private float villageRadius = 50f;
    [SerializeField] private float minDistanceBetweenHouses = 10f;

    [Header("Mine Prefabs")]
    [SerializeField] private GameObject ironMinePrefab;
    [SerializeField] private GameObject coalMinePrefab;
    [SerializeField] private GameObject goldMinePrefab;
    [SerializeField] private GameObject silverMinePrefab;
    [SerializeField] private float mineSpacing = 30f;

    [Header("Village Layout")]
    [SerializeField] private Vector3 villageCenter = Vector3.zero;

    private void Start()
    {
        GenerateRuralVillage();
        GenerateMines();
    }

    private void GenerateRuralVillage()
    {
        if (housePrefab == null)
        {
            Debug.LogError("❌ House Prefab not assigned!");
            return;
        }

        for (int i = 0; i < numberOfHouses; i++)
        {
            Vector3 randomPos = villageCenter + Random.insideUnitSphere * villageRadius;
            randomPos.y = 0;

            // Check minimum distance
            bool validPosition = true;
            Collider[] colliders = Physics.OverlapSphere(randomPos, minDistanceBetweenHouses);
            if (colliders.Length > 0)
                validPosition = false;

            if (validPosition)
            {
                GameObject house = Instantiate(housePrefab, randomPos, Quaternion.Euler(0, Random.Range(0, 360), 0));
                house.name = $"House_{i + 1}";
                Debug.Log($"🏠 House {i + 1} built at {randomPos}");
            }
        }
    }

    private void GenerateMines()
    {
        Vector3[] minePositions = new Vector3[4]
        {
            villageCenter + new Vector3(mineSpacing, 0, 0),
            villageCenter + new Vector3(-mineSpacing, 0, 0),
            villageCenter + new Vector3(0, 0, mineSpacing),
            villageCenter + new Vector3(0, 0, -mineSpacing)
        };

        // Iron Mine
        if (ironMinePrefab != null)
        {
            Instantiate(ironMinePrefab, minePositions[0], Quaternion.identity);
            Debug.Log($"⛏️ Iron Mine built at {minePositions[0]}");
        }

        // Coal Mine
        if (coalMinePrefab != null)
        {
            Instantiate(coalMinePrefab, minePositions[1], Quaternion.identity);
            Debug.Log($"⛏️ Coal Mine built at {minePositions[1]}");
        }

        // Gold Mine
        if (goldMinePrefab != null)
        {
            Instantiate(goldMinePrefab, minePositions[2], Quaternion.identity);
            Debug.Log($"⛏️ Gold Mine built at {minePositions[2]}");
        }

        // Silver Mine
        if (silverMinePrefab != null)
        {
            Instantiate(silverMinePrefab, minePositions[3], Quaternion.identity);
            Debug.Log($"⛏️ Silver Mine built at {minePositions[3]}");
        }
    }
}
