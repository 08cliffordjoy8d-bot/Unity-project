using UnityEngine;

public class ContinuousColorChange : MonoBehaviour
{
    [Tooltip("Speed of the color transition cycle.")]
    public float changeSpeed = 0.5f;

    private Renderer objectRenderer;

    void Start()
    {
        // Get the Renderer component attached to this GameObject
        objectRenderer = GetComponent<Renderer>();
    }

    void Update()
    {
        // Cycle the Hue smoothly over time using ping-ponging value from 0 to 1
        float hue = Mathf.PingPong(Time.time * changeSpeed, 1.0f);

        // Convert the Hue value to an RGB color (Full Saturation and Brightness)
        Color newColor = Color.HSVToRGB(hue, 1f, 1f);

        // Apply the new color to the material
        objectRenderer.material.color = newColor;
    }
}