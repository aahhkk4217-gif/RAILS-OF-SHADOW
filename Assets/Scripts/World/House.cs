using UnityEngine;

public class House : MonoBehaviour
{
    [Header("House Settings")]
    [SerializeField] private string houseName = "Rustic House";
    [SerializeField] private int maxCapacity = 4;
    [SerializeField] private bool isAbandoned = false;

    [Header("Interior")]
    [SerializeField] private GameObject[] interiorObjects;
    [SerializeField] private Light interiorLight;

    [Header("Resources")]
    [SerializeField] private ResourceLoot[] availableLoot;

    private int currentOccupants = 0;

    [System.Serializable]
    public class ResourceLoot
    {
        public string resourceType;
        public int minAmount = 5;
        public int maxAmount = 15;
    }

    private void Start()
    {
        if (!isAbandoned)
        {
            currentOccupants = Random.Range(1, maxCapacity);
        }
        
        if (interiorLight != null)
        {
            interiorLight.intensity = isAbandoned ? 0 : 1;
        }

        Debug.Log($"🏠 {houseName} initialized - Occupants: {currentOccupants}");
    }

    public void SearchHouse(PlayerController player)
    {
        if (isAbandoned)
        {
            Debug.Log($"🏚️ Searching abandoned house...");
            
            foreach (var loot in availableLoot)
            {
                int amount = Random.Range(loot.minAmount, loot.maxAmount);
                ResourceManager.Instance.AddResource(loot.resourceType, amount);
            }
        }
        else
        {
            Debug.Log($"⛔ Cannot search occupied house!");
        }
    }

    public bool IsAbandoned() => isAbandoned;
    public int GetOccupants() => currentOccupants;
}
