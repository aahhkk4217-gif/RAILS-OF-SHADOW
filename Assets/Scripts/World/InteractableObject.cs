using UnityEngine;
using UnityEngine.UI;

public class InteractableObject : MonoBehaviour
{
    [Header("Interaction Settings")]
    [SerializeField] private string objectName = "Object";
    [SerializeField] private string interactionPrompt = "Press E to interact";
    [SerializeField] private float interactionRange = 3f;
    [SerializeField] private InteractionType interactionType;

    [Header("Visual Feedback")]
    [SerializeField] private Color highlightColor = Color.yellow;
    [SerializeField] private Material originalMaterial;
    [SerializeField] private Material highlightMaterial;

    private Renderer objectRenderer;
    private bool isInRange = false;
    private Text interactionText;

    public enum InteractionType
    {
        Search,
        Mine,
        Trade,
        Enter,
        Examine
    }

    private void Start()
    {
        objectRenderer = GetComponent<Renderer>();
        if (objectRenderer != null)
            originalMaterial = objectRenderer.material;
    }

    private void Update()
    {
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            float distance = Vector3.Distance(transform.position, player.transform.position);
            
            if (distance < interactionRange && !isInRange)
            {
                isInRange = true;
                OnEnterRange();
            }
            else if (distance >= interactionRange && isInRange)
            {
                isInRange = false;
                OnExitRange();
            }

            if (isInRange && Input.GetKeyDown(KeyCode.E))
            {
                Interact(player);
            }
        }
    }

    private void OnEnterRange()
    {
        // Highlight object
        if (objectRenderer != null && highlightMaterial != null)
            objectRenderer.material = highlightMaterial;
        
        Debug.Log($"🎯 {objectName} - {interactionPrompt}");
    }

    private void OnExitRange()
    {
        // Remove highlight
        if (objectRenderer != null && originalMaterial != null)
            objectRenderer.material = originalMaterial;
    }

    private void Interact(PlayerController player)
    {
        Debug.Log($"🔄 Interacting with {objectName} ({interactionType})");

        switch (interactionType)
        {
            case InteractionType.Search:
                SearchObject(player);
                break;
            case InteractionType.Mine:
                MineObject(player);
                break;
            case InteractionType.Trade:
                TradeWithObject(player);
                break;
            case InteractionType.Enter:
                EnterObject(player);
                break;
            case InteractionType.Examine:
                ExamineObject(player);
                break;
        }
    }

    private void SearchObject(PlayerController player)
    {
        Debug.Log($"🔍 Searching {objectName}...");
        // Implement search logic
    }

    private void MineObject(PlayerController player)
    {
        Debug.Log($"⛏️ Mining {objectName}...");
        MineController mine = GetComponent<MineController>();
        if (mine != null)
        {
            mine.MineResource(player);
        }
    }

    private void TradeWithObject(PlayerController player)
    {
        Debug.Log($"💰 Trading with {objectName}...");
    }

    private void EnterObject(PlayerController player)
    {
        Debug.Log($"🚪 Entering {objectName}...");
    }

    private void ExamineObject(PlayerController player)
    {
        Debug.Log($"👁️ Examining {objectName}...");
    }
}
