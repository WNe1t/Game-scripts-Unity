using UnityEngine;
using Mirror;

// Handles first-person camera rotation with mouse input for networked players
// Only processes input for local player respects pause state and cursor lock

public class RotationCamera : NetworkBehaviour
{
    [Header("Camera Settings")]
    [SerializeField] private float mouseSensitivity = 100f;
    [SerializeField] private Transform playerBody;
    [SerializeField] private Camera playerCamera;
    
    private float xRotation = 0f;
    private OpenMenuPause menuPause;
    
    public override void OnStartLocalPlayer()
    {
        base.OnStartLocalPlayer();
        
        Camera mainCamera = Camera.main;
        if (mainCamera != null && mainCamera != playerCamera)
        {
            mainCamera.gameObject.SetActive(false);
        }
        
        Cursor.lockState = CursorLockMode.Locked;
        
        if (playerCamera != null)
        {
            playerCamera.gameObject.SetActive(true);
        }
        else
        {
            playerCamera = GetComponentInChildren<Camera>();
            if (playerCamera != null)
                playerCamera.gameObject.SetActive(true);
        }
        
        if (playerBody == null)
            playerBody = transform;
    }
    
    public override void OnStartClient()
    {
        base.OnStartClient();
        
        if (!isLocalPlayer && playerCamera != null)
        {
            playerCamera.gameObject.SetActive(false);
        }
    }
    
    private void Start()
    {
        if (playerCamera == null)
            playerCamera = GetComponentInChildren<Camera>();
            
        if (playerBody == null)
            playerBody = transform;
            
        menuPause = FindFirstObjectByType<OpenMenuPause>();
        
        if (playerCamera != null && !isLocalPlayer)
            playerCamera.gameObject.SetActive(false);
    }
    
    private void Update()
    {
        if (!isLocalPlayer) return;

        if (menuPause != null && menuPause.isPaused) return;
        
        HandleMouseLook();
    }
    
    private void HandleMouseLook()
    {
        if (playerCamera == null) return;
        
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;
        
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        
        playerCamera.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        
        if (playerBody != null)
            playerBody.Rotate(Vector3.up * mouseX);
    }
    
    private void OnDestroy()
    {
        if (isLocalPlayer)
            Cursor.lockState = CursorLockMode.None;
    }
}