using UnityEngine;

[ExecuteInEditMode]
public class LightingManager : MonoBehaviour
{
    [Header("Lighting")]
    [SerializeField] private Light DirectionalLight;
    [SerializeField] private LightingPreset Preset;

    [Header("Time")]
    [SerializeField, Range(0, 24)]
    private float TimeofDay = 7f;

    private GameData gameData;

    private void Start()
    {
        // Get the persistent GameData singleton
        gameData = GameData.Instance;

        if (gameData != null)
        {
            Debug.Log(
                "GameData TimeOfDay: " +
                gameData.TimeOfDay
            );

            // Load the current world time
            TimeofDay = gameData.TimeOfDay;

            Debug.Log(
                "LightingManager loaded TimeOfDay: " +
                TimeofDay
            );
        }
        else
        {
            // Default time
            TimeofDay = 7f;

            Debug.LogWarning(
                "GameData.Instance was not found. " +
                "Using default TimeOfDay: 7"
            );
        }

        // Immediately apply the loaded time
        UpdateLighting(TimeofDay / 24f);
    }


    private void Update()
    {
        if (Preset == null)
            return;

        if (!Application.isPlaying)
            return;


        // Advance time
        TimeofDay += Time.deltaTime * 0.0666667f;

        // Keep time between 0 and 24
        TimeofDay %= 24f;


        // Update persistent GameData
        if (gameData != null)
        {
            gameData.TimeOfDay = TimeofDay;
        }


        // Update lighting
        UpdateLighting(TimeofDay / 24f);
    }


    private void UpdateLighting(float timePercent)
    {
        if (Preset == null)
            return;


        // Ambient light
        RenderSettings.ambientLight =
            Preset.AmbientColor.Evaluate(timePercent);


        // Fog
        RenderSettings.fogColor =
            Preset.FogColor.Evaluate(timePercent);


        // Directional light
        if (DirectionalLight != null)
        {
            DirectionalLight.color =
                Preset.DirectionalColor.Evaluate(timePercent);


            DirectionalLight.transform.localRotation =
                Quaternion.Euler(
                    new Vector3(
                        (timePercent * 360f) - 90f,
                        170f,
                        0
                    )
                );
        }
    }


    private void OnValidate()
    {
        if (DirectionalLight != null)
            return;


        if (RenderSettings.sun != null)
        {
            DirectionalLight = RenderSettings.sun;
        }
        else
        {
            Light[] lights =
                GameObject.FindObjectsOfType<Light>();


            foreach (Light light in lights)
            {
                if (light.type == LightType.Directional)
                {
                    DirectionalLight = light;
                    return;
                }
            }
        }
    }
}