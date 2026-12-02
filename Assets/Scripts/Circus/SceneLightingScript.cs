using UnityEngine;
using UnityEngine.Rendering;

// Bright, even light for the game board. The ambient light is set from colors when the scene starts,
// so the board looks the same with every sky that can be chosen in Settings.
public class SceneLightingScript : MonoBehaviour
{
    public Color skyColor = new Color(0.82f, 0.88f, 1f);
    public Color equatorColor = new Color(0.72f, 0.72f, 0.68f);
    public Color groundColor = new Color(0.45f, 0.42f, 0.38f);
    public float ambientIntensity = 1f;

    void Awake()
    {
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = skyColor;
        RenderSettings.ambientEquatorColor = equatorColor;
        RenderSettings.ambientGroundColor = groundColor;
        RenderSettings.ambientIntensity = ambientIntensity;
    }
}
