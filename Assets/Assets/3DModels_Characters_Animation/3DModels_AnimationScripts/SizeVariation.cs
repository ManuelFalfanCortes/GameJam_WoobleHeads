using UnityEngine;

public class SizeVariator : MonoBehaviour
{
    [Header("Configuración de Variación de Escala")]
    [SerializeField, Tooltip("Multiplicador mínimo de escala. Ej: 0.85 significa un 15% más pequeño.")]
    private float minScaleMultiplier = 0.85f;

    [SerializeField, Tooltip("Multiplicador máximo de escala. Ej: 1.15 significa un 15% más grande.")]
    private float maxScaleMultiplier = 1.15f;

    void Start()
    {
        ApplyUniformScaleVariation();
    }

    /// <summary>
    /// Calcula un factor aleatorio y lo aplica de forma uniforme a los tres ejes
    /// para preservar las proporciones originales del modelo y su rig.
    /// </summary>
    private void ApplyUniformScaleVariation()
    {
        // 1. Generar un único factor flotante aleatorio
        float randomFactor = Random.Range(minScaleMultiplier, maxScaleMultiplier);

        // 2. Multiplicar la escala local actual por el factor
        // Esto respeta si el prefab ya tenía una escala base inicial diferente a (1,1,1)
        transform.localScale *= randomFactor;
    }
}