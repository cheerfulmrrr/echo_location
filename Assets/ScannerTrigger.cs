using System.Collections;
using UnityEngine;

public class ScannerTrigger : MonoBehaviour
{
    [Header("Ссылки")]
    public Material scannerMaterial;
    public Transform scanOrigin; // Игрок

    [Header("Настройки")]
    public float scanDuration = 1.5f;
    public float maxRadius = 50f;

    private bool isScanning = false;

    void Start()
    {
        if (scannerMaterial != null)
        {
            scannerMaterial.SetFloat("_ScanDistance", 0f);
            scannerMaterial.SetFloat("_Opacity", 0f);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && !isScanning)
        {
            Vector3 myPos = transform.position;

            StartCoroutine(PerformScan());
        }
    }

    IEnumerator PerformScan()
    {
        isScanning = true;

        Vector3 originPos = scanOrigin != null ? scanOrigin.position : transform.position;

        if (scannerMaterial != null)
        {
            scannerMaterial.SetVector("_WorldPos", originPos);
        }

        // потом получше изучить и наверное переписать эту часть кода:
        // Ищем все коллайдеры в радиусе волны
        Collider[] hitColliders = Physics.OverlapSphere(originPos, maxRadius);
        foreach (var hitCollider in hitColliders)
        {
            // Пытаемся найти скрипт ИИ на объекте
            EnemyAI enemy = hitCollider.GetComponent<EnemyAI>();
            if (enemy != null)
            {
                // Напрямую передаем врагу куда бежать
                enemy.HearScanDirectly(originPos);
            }
        }

        float timer = 0f;
        while (timer < scanDuration)
        {
            timer += Time.deltaTime;
            float progress = timer / scanDuration;

            float currentRadius = Mathf.Lerp(0f, maxRadius, progress);
            float currentOpacity = Mathf.Lerp(1.0f, 0f, progress);

            if (scannerMaterial != null)
            {
                scannerMaterial.SetFloat("_ScanDistance", currentRadius);
                scannerMaterial.SetFloat("_Opacity", currentOpacity);
            }

            yield return null;
        }

        if (scannerMaterial != null)
        {
            scannerMaterial.SetFloat("_ScanDistance", 0f);
            scannerMaterial.SetFloat("_Opacity", 0f);
        }
        isScanning = false;
    }

    private void OnDestroy()
    {
        if (scannerMaterial != null)
        {
            scannerMaterial.SetFloat("_ScanDistance", 0f);
            scannerMaterial.SetFloat("_Opacity", 0f);
        }
    }
}
