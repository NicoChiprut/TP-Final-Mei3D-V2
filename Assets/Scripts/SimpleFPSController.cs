using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class SimpleFPSController : MonoBehaviour
{
    [Header("Configuración")]
    public float walkSpeed = 5f;
    public float mouseSensitivity = 200f;
    public Transform playerCamera;

    // Variables internas
    float xRotation = 0f;
    CharacterController controller;
    
    // Gravedad simple
    Vector3 velocity;
    float gravity = -9.81f;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        
        // Bloquear el cursor en el centro de la pantalla
        Cursor.lockState = CursorLockMode.Locked;
        
        // Si no asignaste cámara manual, intenta buscarla
        if(playerCamera == null) playerCamera = Camera.main.transform;
    }

    void Update()
    {
        // 1. ROTACIÓN DE CÁMARA (Mouse)
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f); // Limitar para no romperse el cuello

        playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);

        // 2. MOVIMIENTO (Teclado)
        float x = Input.GetAxis("Horizontal"); // A y D
        float z = Input.GetAxis("Vertical");   // W y S

        Vector3 move = transform.right * x + transform.forward * z;
        controller.Move(move * walkSpeed * Time.deltaTime);

        // 3. GRAVEDAD
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}