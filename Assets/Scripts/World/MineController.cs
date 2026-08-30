using UnityEngine;

public class MineController : MonoBehaviour
{
    [Header("Mine Settings")]
    [SerializeField] private string mineType = "Iron"; // Iron, Coal, Gold, Silver
    [SerializeField] private string resourceType = "iron";
    [SerializeField] private int resourcePerNode = 10;
    [SerializeField] private float respawnTime = 30f;
    [SerializeField] private int totalNodes = 5;

    [Header("Visual Effects")]
    [SerializeField] private Color activeMineColor = Color.white;
    [SerializeField] private Color depletedMineColor = Color.gray;
    [SerializeField] private ParticleSystem miningParticles;

    [Header("References")]
    [SerializeField] private GameObject[] mineNodePrefabs;

    private int activeNodes;
    private float lastMiningTime = 0f;

    private void Start()
    {
        activeNodes = totalNodes;
        GenerateMineNodes();
        Debug.Log($"⛏️ {mineType} Mine initialized with {totalNodes} nodes");
    }

    private void Update()
    {
        if (activeNodes < totalNodes && Time.time - lastMiningTime > respawnTime)
        {
            activeNodes++;
            Debug.Log($"♻️ {mineType} Mine node respawned! Active nodes: {activeNodes}");
        }
    }

    private void GenerateMineNodes()
    {
        for (int i = 0; i < totalNodes; i++)
        {
            Vector3 nodePos = transform.position + Random.insideUnitSphere * 5f;
            nodePos.y = transform.position.y;

            GameObject node = Instantiate(
                mineNodePrefabs[Random.Range(0, mineNodePrefabs.Length)],
                nodePos,
                Quaternion.identity,
                transform
            );
            node.name = $"{mineType}_Node_{i + 1}";
        }
    }

    public bool MineResource(PlayerController player, int amount = 1)
    {
        if (activeNodes <= 0)
        {
            Debug.Log($"⛔ {mineType} Mine is depleted!");
            return false;
        }

        if (miningParticles != null)
        {
            miningParticles.Play();
        }

        int minedAmount = resourcePerNode * amount;
        bool added = ResourceManager.Instance.AddResource(resourceType, minedAmount);

        if (added)
        {
            activeNodes--;
            lastMiningTime = Time.time;
            Debug.log($"⛏️ Mined {minedAmount} {mineType}! Remaining nodes: {activeNodes}");
        }

        return added;
    }

    public int GetActiveNodes() => activeNodes;
    public int GetTotalNodes() => totalNodes;
    public string GetMineType() => mineType;
}
