using UnityEngine;
using UnityEngine.InputSystem;

// Smoothly rotates camera based on mouse position on screen with deadzone support
public class CameraMouseFollow : MonoBehaviour
{
    [Header("Rotation Settings")]
    public float sensitivity = 3f;
    public float smoothSpeed = 3f;
    [Range(0.1f, 0.8f)]
    public float deadZoneRadius = 0.3f;

    private Quaternion initialRotation;
    private Mouse mouse;

    private void Start()
    {
        initialRotation = transform.rotation;
        mouse = Mouse.current;
    }

    private void Update()
    {
        if (mouse == null) return;

        Vector2 mouseScreenPos = mouse.position.ReadValue();

        float normalizedX = (mouseScreenPos.x / Screen.width - 0.5f) * 2f;
        float normalizedY = (mouseScreenPos.y / Screen.height - 0.5f) * 2f;

        float distance = Mathf.Max(Mathf.Abs(normalizedX), Mathf.Abs(normalizedY)) +
                        0.3f * Mathf.Min(Mathf.Abs(normalizedX), Mathf.Abs(normalizedY));

        Quaternion targetRotation = initialRotation;

        if (distance > deadZoneRadius)
        {
            float strength = Mathf.Clamp01((distance - deadZoneRadius) / (1f - deadZoneRadius));

            float rotationX = -normalizedY * strength * sensitivity;
            float rotationY = normalizedX * strength * sensitivity;

            targetRotation = initialRotation * Quaternion.Euler(rotationX, rotationY, 0f);
        }

        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, smoothSpeed * Time.deltaTime);
    }
}