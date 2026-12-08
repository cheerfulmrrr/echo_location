using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class DistractionObject : MonoBehaviour
{
    [Header("Настройки шума")]
    public float noiseRadius = 15f;
    public Material scannerMaterial;

    private Rigidbody rb;
    private bool hasCollided = false;
    private bool isHeld = false;
    private bool wasThrown = false; // Ключевой флаг: был ли объект брошен игроком

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void SetGrabbed(bool grabbed)
    {
        isHeld = grabbed;
        if (rb != null)
        {
            rb.useGravity = !grabbed;
            rb.isKinematic = grabbed;
        }

        if (grabbed)
        {
            hasCollided = false;
        }
    }

    // Этот метод вызывается из скрипта игрока в момент броска
    public void Launch()
    {
        wasThrown = true;
        hasCollided = false;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!wasThrown || isHeld || hasCollided) return;

        hasCollided = true;

        Vector3 impactPoint = collision.contacts[0].point;

        // Оповещаем врагов в радиусе удара (физика)
        Collider[] hitColliders = Physics.OverlapSphere(impactPoint, noiseRadius);
        foreach (var hitCollider in hitColliders)
        {
            EnemyAI enemy = hitCollider.GetComponent<EnemyAI>();
            if (enemy != null)
            {
                enemy.HearScanDirectly(impactPoint);
                Debug.Log($"[ОТВЛЕЧЕНИЕ] Враг услышал удар предмета в точке {impactPoint}!");
            }
        }

        // запускаем визуальную волну эхолокации в точке удара
        if (scannerMaterial != null)
        {
            // Передаем: точку удара, материал, длительность (1.5 сек) и радиус (тот же, что и у шума)
            ImpactWave.CreateWave(impactPoint, scannerMaterial, 1.5f, noiseRadius);
        }

        // Удаляем объект через 5 секунд после броска
        // (но мне лучше бы убрать эту строку потом, чтобы объект оставался в сцене)
        Destroy(gameObject, 5f);
    }
}