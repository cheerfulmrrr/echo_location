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
        // вот то, что снизу, дописать потом
        // ТОЧКА СВЯЗКИ ДЛЯ: Передача координат локально в менеджер волн шейдера
        // ТОЧКА СВЯЗКИ ДЛЯ: Передача координат ИИ монстра
    }
}
