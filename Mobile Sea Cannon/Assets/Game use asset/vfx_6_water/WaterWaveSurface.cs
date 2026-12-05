
using UnityEngine;

public class WaterWaveSurface : MonoBehaviour
{
    [SerializeField] Renderer waterRenderer;

    static readonly int AmplitudeID =
        Shader.PropertyToID("_Amplitude");

    static readonly int FrequencyXID =
        Shader.PropertyToID("_FrequencyX");

    static readonly int FrequencyZID =
        Shader.PropertyToID("_FrequencyZ");

    static readonly int WaveSpeedID =
        Shader.PropertyToID("_WaveSpeed");

    Material waterMaterial;

    void Awake()
    {
        if (waterRenderer == null)
            waterRenderer = GetComponent<Renderer>();

        waterMaterial = waterRenderer.sharedMaterial;
    }

    public Vector3 GetWaterPoint(Vector3 worldPosition)
    {
        // Convert world position into water local space
        Vector3 localPosition =
            transform.InverseTransformPoint(worldPosition);

        // Read the same parameters used by Shader Graph
        float amplitude = waterMaterial.GetFloat(AmplitudeID);
        float frequencyX = waterMaterial.GetFloat(FrequencyXID);
        float frequencyZ = waterMaterial.GetFloat(FrequencyZID);
        float waveSpeed = waterMaterial.GetFloat(WaveSpeedID);

        // Calculate wave height
        float waveHeight = amplitude * Mathf.Sin(
            localPosition.x * frequencyX +
            localPosition.z * frequencyZ -
            Time.time * waveSpeed
        );

        // Return the displaced water point in world space
        localPosition.y = waveHeight;

        return transform.TransformPoint(localPosition);
    }
}
