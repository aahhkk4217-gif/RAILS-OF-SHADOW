using UnityEngine;
using UnityEngine.UI;

public class OpeningSequence : MonoBehaviour
{
    [Header("Burning Train Setup")]
    [SerializeField] private GameObject burningTrainPrefab;
    [SerializeField] private Vector3 trainSpawnPos = new Vector3(0, 0, -20);
    [SerializeField] private ParticleSystem fireParticles;
    [SerializeField] private Light fireLight;
    [SerializeField] private AudioClip fireSound;

    [Header("Character Setup")]
    [SerializeField] private GameObject characterInsideTrain;
    [SerializeField] private float characterRealism = 1f; // 0-1 scale

    [Header("Background")]
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Canvas introCanvas;
    [SerializeField] private float introDisplayTime = 5f;
    [SerializeField] private Text storyText;
    [SerializeField] private string storyLine = "🚂 أطياف السكة - Rails of Shadow\n\n" +
                                                "سقط القطار من السكة...\n" +
                                                "والآن يجب عليك البقاء على قيد الحياة.";

    private float sequenceTimer = 0f;
    private bool sequenceComplete = false;

    private void Start()
    {
        Debug.Log("🎬 Opening Sequence Started");
        
        if (storyText != null)
        {
            storyText.text = storyLine;
        }

        // Instantiate burning train
        GameObject burningTrain = Instantiate(burningTrainPrefab, trainSpawnPos, Quaternion.identity);
        burningTrain.name = "BurningTrain_Opening";

        // Setup fire effects
        if (fireParticles != null)
        {
            fireParticles.Play();
        }

        if (fireLight != null)
        {
            fireLight.intensity = 2f;
        }

        // Play fire sound
        if (fireSound != null)
        {
            AudioSource.PlayClipAtPoint(fireSound, trainSpawnPos);
        }
    }

    private void Update()
    {
        if (sequenceComplete) return;

        sequenceTimer += Time.deltaTime;

        // Animate fire intensity
        if (fireLight != null)
        {
            fireLight.intensity = 2f + Mathf.Sin(sequenceTimer * 2f) * 0.5f;
        }

        // Skip intro with any key
        if (Input.anyKeyDown || sequenceTimer > introDisplayTime)
        {
            CompleteSequence();
        }
    }

    private void CompleteSequence()
    {
        sequenceComplete = true;
        Debug.Log("✅ Opening Sequence Complete - Game Starting");
        
        // Fade out intro
        if (introCanvas != null)
        {
            StartCoroutine(FadeOutCanvas(introCanvas));
        }
    }

    private System.Collections.IEnumerator FadeOutCanvas(Canvas canvas)
    {
        CanvasGroup canvasGroup = canvas.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = canvas.gameObject.AddComponent<CanvasGroup>();

        for (float t = 1f; t >= 0f; t -= Time.deltaTime / 1f)
        {
            canvasGroup.alpha = t;
            yield return null;
        }

        canvas.gameObject.SetActive(false);
    }
}
