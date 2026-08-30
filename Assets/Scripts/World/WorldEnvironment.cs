using UnityEngine;

public class WorldEnvironment : MonoBehaviour
{
    [Header("Lighting")]
    [SerializeField] private Light mainLight;
    [SerializeField] private float dayDuration = 120f; // 2 minutes for full day cycle
    [SerializeField] private float sunIntensity = 1f;
    [SerializeField] private float nightIntensity = 0.2f;

    [Header("Fog Effects")]
    [SerializeField] private bool enableFog = true;
    [SerializeField] private float fogDensity = 0.05f;
    [SerializeField] private Color fogColor = Color.gray;

    [Header("Environment Sound")]
    [SerializeField] private AudioClip ambientSound;
    [SerializeField] private AudioSource ambientAudioSource;

    private float timeOfDay = 0f;

    private void Start()
    {
        // Setup fog
        if (enableFog)
        {
            RenderSettings.fog = true;
            RenderSettings.fogDensity = fogDensity;
            RenderSettings.fogColor = fogColor;
        }

        // Setup ambient sound
        if (ambientAudioSource != null && ambientSound != null)
        {
            ambientAudioSource.clip = ambientSound;
            ambientAudioSource.loop = true;
            ambientAudioSource.Play();
        }

        Debug.Log("🌍 World Environment Initialized");
    }

    private void Update()
    {
        // Simulate day/night cycle
        timeOfDay += Time.deltaTime / dayDuration;
        if (timeOfDay > 1f)
            timeOfDay = 0f;

        UpdateSunPosition();
    }

    private void UpdateSunPosition()
    {
        // Rotate sun based on time of day
        float sunRotation = timeOfDay * 360f;
        mainLight.transform.rotation = Quaternion.Euler(new Vector3(sunRotation - 90f, 170f, 0));

        // Adjust intensity based on sun height
        float sunHeight = Mathf.Clamp01(Mathf.Sin(sunRotation * Mathf.Deg2Rad));
        mainLight.intensity = Mathf.Lerp(nightIntensity, sunIntensity, sunHeight);
    }
}
