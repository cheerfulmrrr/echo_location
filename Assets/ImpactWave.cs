using System.Collections;
using UnityEngine;

public class ImpactWave : MonoBehaviour
{
    public static void CreateWave(Vector3 position, Material material, float duration, float maxRadius)
    {
        // Создаем временный объект-пустышку, который запустит корутину анимации волны
        GameObject waveObj = new GameObject("TemporaryImpactWave");
        ImpactWave runner = waveObj.AddComponent<ImpactWave>();
        runner.StartCoroutine(runner.AnimateWave(position, material, duration, maxRadius));
    }

    private IEnumerator AnimateWave(Vector3 position, Material material, float duration, float maxRadius)
    {
        if (material != null)
        {
            // Передаем точку удара в шейдер
            material.SetVector("_WorldPos", position);

            float timer = 0f;
            while (timer < duration)
            {
                timer += Time.deltaTime;
                float progress = timer / duration;

                float currentRadius = Mathf.Lerp(0f, maxRadius, progress);
                float currentOpacity = Mathf.Lerp(1.0f, 0f, progress);

                material.SetFloat("_ScanDistance", currentRadius);
                material.SetFloat("_Opacity", currentOpacity);

                yield return null;
            }

            // Сбрасываем значения после окончания
            material.SetFloat("_ScanDistance", 0f);
            material.SetFloat("_Opacity", 0f);
        }

        // Уничтожаем временный объект
        Destroy(gameObject);
    }
}