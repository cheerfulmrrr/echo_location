using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class FallingPhysicsObject : MonoBehaviour
{
    [Header("Настройки шума")]
    public float noiseRadius = 12f;       // Радиус, в котором враг услышит падение
    public Material scannerMaterial;     // Материал для отрисовки волны

    [Header("Настройки физики")]
    public float speedThreshold = 1.5f;   // Минимальная скорость падения, чтобы произошел удар при падении прдмета (защита от ложных срабатываний)

    private Rigidbody rb;
    private float cooldownTimer = 0f;     // Таймер, чтобы объект не шумел слишком часто при качении

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Если объект на кулдауне — игнорируем
        if (cooldownTimer > 0f) return;

        // Вычисляем относительную скорость удара
        float impactSpeed = collision.relativeVelocity.magnitude;

        // Если удар был достаточно сильным (объект упал или его пнули)
        if (impactSpeed >= speedThreshold)
        {
            // Ставим перезарядку в 1 секунду, чтобы избежать спама волн при покачивании куба
            cooldownTimer = 1.0f;

            Vector3 impactPoint = collision.contacts[0].point;

            // Оповещаем врагов в радиусе падения
            Collider[] hitColliders = Physics.OverlapSphere(impactPoint, noiseRadius);
            foreach (var hitCollider in hitColliders)
            {
                EnemyAI enemy = hitCollider.GetComponent<EnemyAI>();
                if (enemy != null)
                {
                    enemy.HearScanDirectly(impactPoint);
                    Debug.Log($"[ШУМ ПАДЕНИЯ] Объект {gameObject.name} упал со скоростью {impactSpeed} в точке {impactPoint}. Враг услышал!");
                }
            }

            // Пускаем визуальную волну эхолокации из точки удара
            if (scannerMaterial != null)
            {
                ImpactWave.CreateWave(impactPoint, scannerMaterial, 1.2f, noiseRadius);
            }
        }
    }
}