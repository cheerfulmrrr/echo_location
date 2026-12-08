using UnityEngine;

public class PlayerPusher : MonoBehaviour
{
    public float pushPower = 2.0f; // Сила, с которой игрок толкает кубы

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody body = hit.collider.attachedRigidbody;

        // Если у объекта нет Rigidbody или он кинематический — игрок его не пнет
        if (body == null || body.isKinematic) return;

        // Пнем объект только если мы толкаем его вперед (а не прыгаем на него сверху)
        if (hit.moveDirection.y < -0.3f) return;

        // Рассчитываем вектор силы: толкаем в том направлении, куда идем
        Vector3 pushDir = new Vector3(hit.moveDirection.x, 0, hit.moveDirection.z);

        body.linearVelocity = pushDir * pushPower;
    }
}