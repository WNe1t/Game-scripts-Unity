using Mirror;
using UnityEngine;

// Handles player movement and jumping with CharacterController
// Only processes input for local player respects pause state

public class PlayerMovement : NetworkBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 7f;
    
    private CharacterController characterController;
    private Vector3 velocity;
    private bool isGrounded;
    private OpenMenuPause menuPause;
    
    private void Start()
    {
        characterController = GetComponent<CharacterController>();
        menuPause = FindFirstObjectByType<OpenMenuPause>();
    }
    
    private void Update()
    {
        if (!isLocalPlayer) return;
        
        isGrounded = characterController.isGrounded;
        
        // Process movement only when game is not paused
        if (menuPause == null || !menuPause.isPaused)
        {
            HandleMovement();
            HandleJump();
        }
        
        // Always apply gravity and physics to complete jump naturally
        ApplyGravity();
        characterController.Move(velocity * Time.deltaTime);
    }
    
    private void HandleMovement()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        
        Vector3 direction = transform.right * horizontal + transform.forward * vertical;
        Vector3 move = direction * moveSpeed;
        
        characterController.Move(move * Time.deltaTime);
    }
    
    private void HandleJump()
    {
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = jumpForce;
        }
    }
    
    private void ApplyGravity()
    {
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
        else
        {
            velocity.y += Physics.gravity.y * Time.deltaTime;
        }
    }
}