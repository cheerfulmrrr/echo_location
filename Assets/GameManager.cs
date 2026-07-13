using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Синглтон для быстрого доступа из других скриптов
    public static GameManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Центральный метод сбора любого шума в игре (от игрока или предметов)
    /// </summary>
    public void RegisterNoisePulse(Vector3 position, float radius)
    {
        // Лог для проверки в консоли
        Debug.Log($"<color=cyan>[Acoustic System]</color> Шум зафиксирован в точке: {position} с радиусом: {radius}м");

        // ТОЧКА СВЯЗКИ ДЛЯ ДНЯ 2: Передача координат локально в менеджер волн шейдера
        // ТОЧКА СВЯЗКИ ДЛЯ ДНЯ 4: Передача координат ИИ монстра
    }
}