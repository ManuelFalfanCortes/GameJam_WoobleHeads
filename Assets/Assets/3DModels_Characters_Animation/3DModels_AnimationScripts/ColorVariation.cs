using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class ColorVariator : MonoBehaviour
{
    [Header("Hue Variation Settings")]
    [Tooltip("How much the texture's hue shifts. 0.05 is subtle, 0.5 is extreme.")]
    [Range(0f, 1f)]
    public float hueVariation = 0.05f;

    // Hashed property ID matching the Reference in Shader Graph
    private readonly int hashHueOffset = Shader.PropertyToID("_HueOffset");

    private void Start()
    {
        ApplyRandomHueVariation();
    }

    /// <summary>
    /// Generates a procedural hue shift using a MaterialPropertyBlock,
    /// preventing material cloning and memory leaks.
    /// </summary>
    private void ApplyRandomHueVariation()
    {
        Renderer meshRenderer = GetComponent<Renderer>();
        
        // 1. Create a new block to hold our override data
        MaterialPropertyBlock propertyBlock = new MaterialPropertyBlock();

        // 2. Read existing properties
        meshRenderer.GetPropertyBlock(propertyBlock);

        // 3. Generate a random float for the hue offset
        float randomOffset = Random.Range(-hueVariation, hueVariation);
        
        // 4. Inject the float directly into the shader's Hue node
        propertyBlock.SetFloat(hashHueOffset, randomOffset);

        // 5. Apply the block back to the renderer
        meshRenderer.SetPropertyBlock(propertyBlock);
    }
}