using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float mouseSensitivity = 2f;
    public float gravity = -9.81f;
    public float jumpForce = 5f;

    [Header("Acoustic Settings")]
    public float stepThreshold = 2f;      // Дистанция шага для создания шума
    public float walkNoiseRadius = 5f;     // Радиус шума при ходьбе
    public float jumpNoiseRadius = 8f;     // Радиус шума при прыжке

    [Header("Components")]
    private CharacterController characterController;
    private Camera playerCamera;

    private float verticalRotation = 0f;
    private float verticalVelocity = 0f;
    private float distanceTraveled = 0f;

    void Start()
    {
        characterController = GetComponent<CharacterController>();
        playerCamera = GetComponentInChildren<Camera>();

        if (characterController == null)
        {
            Debug.LogError("PlayerMovement: CharacterController не найден на игроке.");
            enabled = false;
            return;
        }

        // Выключаем дефолтную камеру сцены, если она есть
        GameObject mainSceneCamera = GameObject.FindWithTag("MainCamera");
        if (mainSceneCamera != null && mainSceneCamera != playerCamera.gameObject)
        {
            mainSceneCamera.SetActive(false);
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // Поворот мыши
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseYInput = Input.GetAxis("Mouse Y") * mouseSensitivity;

        transform.Rotate(Vector3.up * mouseX);
        verticalRotation -= mouseYInput;
        verticalRotation = Mathf.Clamp(verticalRotation, -90f, 90f);

        if (playerCamera != null)
        {
            playerCamera.transform.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f);
        }

        if (characterController == null || !characterController.enabled) return;

        // Движение WASD
        float moveForward = Input.GetAxis("Vertical");
        float moveSideways = Input.GetAxis("Horizontal");

        Vector3 moveDirection = transform.forward * moveForward + transform.right * moveSideways;
        if (moveDirection.sqrMagnitude > 1f) moveDirection.Normalize();
        Vector3 horizontalMove = moveDirection * moveSpeed;

        bool isGrounded = characterController.isGrounded;
        if (isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        // Логика прыжка
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            verticalVelocity = jumpForce;
            if (GameManager.Instance != null)
            {
                GameManager.Instance.RegisterNoisePulse(transform.position, jumpNoiseRadius);
            }
        }

        verticalVelocity += gravity * Time.deltaTime;
        Vector3 finalMove = horizontalMove + Vector3.up * verticalVelocity;
        characterController.Move(finalMove * Time.deltaTime);

        // Расчет шагов по дистанции
        if (isGrounded && horizontalMove.sqrMagnitude > 0.01f)
        {
            Vector3 horizontalVelocity = new Vector3(characterController.velocity.x, 0f, characterController.velocity.z);
            distanceTraveled += horizontalVelocity.magnitude * Time.deltaTime;

            if (distanceTraveled >= stepThreshold)
            {
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.RegisterNoisePulse(transform.position, walkNoiseRadius);
                }
                distanceTraveled = 0f;
            }
        }
    }
}