using UnityEngine;

public class WobbleAnimator : MonoBehaviour
{
    // --- Configuración expuesta en el Inspector ---
    [Header("Configuración de Rotación (Izquierda/Derecha)")]
    // Rango de amplitudes aleatorias posibles. Por ejemplo: wobble de entre 5 y 15 grados máx.
    [SerializeField, Tooltip("Rango aleatorio para el ángulo máximo de balanceo (en grados).")]
    private Vector2 angleRange_Limit = new Vector2(5f, 15f); 
    [SerializeField, Tooltip("Velocidad de balanceo.")]
    private float rotationSpeed = 2f;
    // Por defecto, Z es 'pendulo' para un plano rotado X=90.
    [SerializeField] private RotationAxis wobbleAxis = RotationAxis.LocalZ; 

    [Header("Configuración de Escala (Fluctuación)")]
    // Cuánto por ciento de cambio de escala quieres permitr aleatoriamente.
    // Ej: fluctua entre 1% y 5% aleatorio.
    [SerializeField, Tooltip("Porcentaje aleatorio de cambio de escala fluctuante (ej: 0.01 = 1%).")]
    private Vector2 scaleChangePercentage_Range = new Vector2(0.01f, 0.05f); 
    [SerializeField, Tooltip("Velocidad de la fluctuación de escala.")]
    private float scaleSpeed = 3f;

    // --- Estado Interno (Valores Base captured at Start) ---
    private Quaternion initialLocalRotation;
    private Vector3 initialLocalScale;

    // --- Amplitudes Aleatorias Calculadas en Start() ---
    private float selectedMaxAngleLimit;
    private float selectedScaleFluctuationPercentage;

    // Enumeración para elegir eje
    public enum RotationAxis { LocalX, LocalY, LocalZ }

    void Start()
    {
        // 1. Capturar los valores base actuales (los que se ven en image_2.png)
        initialLocalRotation = transform.localRotation;
        initialLocalScale = transform.localScale;

        // 2. Calcular aleatoriamente las amplitudes para ESTE objeto específico.
        selectedMaxAngleLimit = Random.Range(angleRange_Limit.x, angleRange_Limit.y);
        
        float randomPercentage = Random.Range(scaleChangePercentage_Range.x, scaleChangePercentage_Range.y);
        // La fluctuación de escala ocurre ALREDEDOR de 1.0 (sin cambio).
        // Si queremos fluctuar un 5%, el factor oscilará entre 0.95 y 1.05.
        selectedScaleFluctuationPercentage = randomPercentage;
    }

    void Update()
    {
        ApplyWobbleAnimation();
    }

    void ApplyWobbleAnimation()
    {
        // --- 1. Animación de Rotación Senoidal (con límite aleatorio) ---
        // Time.time * rotationSpeed crea una fase de onda constante.
        // Mathf.Sin() devuelve [-1, 1]
        // [ -MaxAngleLimit, +MaxAngleLimit ]
        float currentAngleWobble = selectedMaxAngleLimit * Mathf.Sin(Time.time * rotationSpeed);
        
        // Crear un Quaternión de wobble relativo basado en el eje elegido.
        Quaternion relativeWobbleQuat = Quaternion.identity;
        switch (wobbleAxis)
        {
            case RotationAxis.LocalX: relativeWobbleQuat = Quaternion.Euler(currentAngleWobble, 0, 0); break;
            case RotationAxis.LocalY: relativeWobbleQuat = Quaternion.Euler(0, currentAngleWobble, 0); break;
            // Eje Z (blue) es pendulum para plano X=90.
            case RotationAxis.LocalZ: relativeWobbleQuat = Quaternion.Euler(0, 0, currentAngleWobble); break; 
        }

        // Aplicar el wobble relativo AL CIMA de la rotación inicial capturada (X=90).
        // (La multiplicación de Quaterniones aplica rotaciones locales relativas de derecha a izquierda).
        transform.localRotation = initialLocalRotation * relativeWobbleQuat;


        // --- 2. Animación de Escala (Fluctuación senoidal uniforme) ---
        // Mathf.Sin() devuelve [-1, 1]
        // [ -ScaleFluctuation, +ScaleFluctuation ]
        float scaleSinBase = Mathf.Sin(Time.time * scaleSpeed);
        
        // Factor de escala fluctuando suavemente alrededor de 1.0f.
        // Ej: oscila entre 0.95 y 1.05.
        float currentScaleFactor = 1.0f + (scaleSinBase * selectedScaleFluctuationPercentage);

        // Aplicar la fluctuación uniformemente a todos los ejes de la escala inicial.
        // Esto respeta la escala original desigual (ej. X=0.05 Y=0.04 en image_2.png).
        transform.localScale = initialLocalScale * currentScaleFactor;
    }
}