using UnityEngine;

public class PhysicsNoiseSource : MonoBehaviour
{
    [Header("Noise Settings")]
    public float collisionThreshold = 0.2f;
    public float noiseMultiplier = 2f;
    public float maxNoiseRadius = 15f;

    private void OnCollisionEnter(Collision collision)
    {
        // Считываем относительную скорость столкновения
        float impactForce = collision.relativeVelocity.magnitude;

        // Защита от микро-трения
        if (impactForce < collisionThreshold) return;

        // Динамический радиус шума
        float calculatedRadius = impactForce * noiseMultiplier;
        calculatedRadius = Mathf.Clamp(calculatedRadius, 0f, maxNoiseRadius);

        // Отправляем локально в синглплеерный GameManager
        if (GameManager.Instance != null)
        {
            Vector3 contactPoint = collision.contacts[0].point;
            GameManager.Instance.RegisterNoisePulse(contactPoint, calculatedRadius);
        }
    }
}