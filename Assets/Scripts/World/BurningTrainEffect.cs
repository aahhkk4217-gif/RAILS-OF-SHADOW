using UnityEngine;

public class BurningTrainEffect : MonoBehaviour
{
    [Header("Fire Effects")]
    [SerializeField] private ParticleSystem fireParticles;
    [SerializeField] private ParticleSystem smokeParticles;
    [SerializeField] private Light fireLight;
    [SerializeField] private float fireIntensity = 3f;
    [SerializeField] private Color fireColor = new Color(1f, 0.5f, 0f);

    [Header("Damage Over Time")]
    [SerializeField] private float damagePerSecond = 5f;
    [SerializeField] private float burnDuration = 30f;

    [Header("Character Inside")]
    [SerializeField] private GameObject characterPrefab;
    [SerializeField] private Vector3 characterPosition = Vector3.zero;
    [SerializeField] private bool characterVisible = true;

    private float burnTimer = 0f;
    private GameObject character;

    private void Start()
    {
        if (fireLight != null)
        {
            fireLight.color = fireColor;
            fireLight.intensity = fireIntensity;
        }

        if (fireParticles != null)
        {
            fireParticles.Play();
        }

        if (smokeParticles != null)
        {
            smokeParticles.Play();
        }

        // Spawn character inside
        if (characterPrefab != null && characterVisible)
        {
            character = Instantiate(characterPrefab, 
                transform.position + characterPosition, 
                Quaternion.identity, 
                transform);
            character.name = "Survivor_Inside_Train";
            
            // Make character realistic
            AddRealisticCharacterFeatures(character);
        }

        Debug.Log("🔥 Burning Train Effect Started");
    }

    private void Update()
    {
        burnTimer += Time.deltaTime;

        // Pulsing fire light
        if (fireLight != null)
        {
            fireLight.intensity = fireIntensity + Mathf.Sin(burnTimer * 2f) * 0.5f;
        }

        // Stop burning after duration
        if (burnTimer > burnDuration)
        {
            StopBurning();
        }
    }

    private void AddRealisticCharacterFeatures(GameObject charObj)
    {
        // Add realistic materials and appearance
        Renderer[] renderers = charObj.GetComponentsInChildren<Renderer>();
        
        foreach (Renderer renderer in renderers)
        {
            // Realistic skin material
            Material skinMat = new Material(Shader.Find("Standard"));
            skinMat.color = new Color(0.9f, 0.7f, 0.6f); // Skin tone
            skinMat.SetFloat("_Smoothness", 0.5f);
            renderer.material = skinMat;
        }

        Debug.Log("👤 Realistic character features added");
    }

    private void StopBurning()
    {
        if (fireParticles != null)
            fireParticles.Stop();
        if (smokeParticles != null)
            smokeParticles.Stop();
        if (fireLight != null)
            fireLight.intensity = 0;

        Debug.Log("✅ Fire extinguished");
    }
}
