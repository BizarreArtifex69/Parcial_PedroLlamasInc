using UnityEngine;


public class CameraController : MonoBehaviour
{
    [Tooltip("Transform de la cámara que se va a mover.")]
    public Transform cameraTransform;

    [Tooltip("Sensibilidad del mouse.")]
    public float sensitivity = 2f;

    [Tooltip("Límite inferior de rotación vertical.")]
    public float minVerticalAngle = -40f;

    [Tooltip("Límite superior de rotación vertical.")]
    public float maxVerticalAngle = 40f;

    [Tooltip("Límite izquierdo del giro horizontal.")]
    public float minHorizontalAngle = -60f;

    [Tooltip("Límite derecho del giro horizontal.")]
    public float maxHorizontalAngle = 60f;

    private float currentVerticalRotation;
    private float currentHorizontalRotation;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        currentVerticalRotation = 0f;
        currentHorizontalRotation = 0f;

        transform.localRotation = Quaternion.Euler(0f, currentHorizontalRotation, 0f);
        cameraTransform.localRotation = Quaternion.Euler(currentVerticalRotation, 0f, 0f);
    }



    private void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * sensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity;

        currentHorizontalRotation += mouseX;
        currentVerticalRotation -= mouseY;

        currentHorizontalRotation = Mathf.Clamp(currentHorizontalRotation, minHorizontalAngle, maxHorizontalAngle);
        currentVerticalRotation = Mathf.Clamp(currentVerticalRotation, minVerticalAngle, maxVerticalAngle);

        transform.localRotation = Quaternion.Euler(0f, currentHorizontalRotation, 0f);
        cameraTransform.localRotation = Quaternion.Euler(currentVerticalRotation, 0f, 0f);
    }
}
