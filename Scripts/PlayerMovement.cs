using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class PlayerMovement : MonoBehaviour
{
    public CharacterController controller;
 
    public float speed = 12f;
    public float gravity = -9.81f * 2;
    public float jumpHeight = 3f;
 
    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;
 
    Vector3 velocity;
 
    bool isGrounded;

    void Start()
    {
        // Auto-assign controller if not assigned (try to get it from the same GameObject)
        if (controller == null)
        {
            controller = GetComponent<CharacterController>();
            if (controller == null)
            {
                Debug.LogError("PlayerMovement: CharacterController component not found! Please add a CharacterController component to this GameObject.");
            }
        }
        
        // Auto-create groundCheck if not assigned
        if (groundCheck == null)
        {
            GameObject groundCheckObj = new GameObject("GroundCheck");
            groundCheckObj.transform.SetParent(transform);
            
            // Position groundCheck at the bottom of the CharacterController
            if (controller != null)
            {
                // Position at the bottom of the controller (center - half height)
                float yOffset = -(controller.height / 2f + controller.skinWidth);
                groundCheckObj.transform.localPosition = new Vector3(0, yOffset, 0);
            }
            else
            {
                groundCheckObj.transform.localPosition = new Vector3(0, -1f, 0); // Default position at feet
            }
            
            groundCheck = groundCheckObj.transform;
        }
    }
 
    // Update is called once per frame
    void Update()
    {
        // Use CharacterController's built-in ground detection (more reliable)
        if (controller != null)
        {
            isGrounded = controller.isGrounded;
        }
        else
        {
            // Fallback to Physics.CheckSphere if controller is not available
            if (groundCheck != null)
            {
                // If groundMask is not set (value is 0), check all layers
                if (groundMask.value == 0)
                {
                    isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance);
                }
                else
                {
                    isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
                }
            }
            else
            {
                isGrounded = false;
            }
        }

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
 
#if ENABLE_INPUT_SYSTEM
        // New Input System
        Keyboard keyboard = Keyboard.current;
        float x = 0f;
        float z = 0f;
        
        if (keyboard != null)
        {
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) x -= 1f;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) x += 1f;
            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) z += 1f;
            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) z -= 1f;
            
            // Jump input
            if (keyboard.spaceKey.wasPressedThisFrame && isGrounded)
            {
                velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }
        }
#else
        // Old Input System
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        
        //check if the player is on the ground so he can jump
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
#endif
 
        //right is the red Axis, foward is the blue axis
        Vector3 move = transform.right * x + transform.forward * z;
 
        // Only move if controller is assigned
        if (controller != null)
        {
            controller.Move(move * speed * Time.deltaTime);
 
            velocity.y += gravity * Time.deltaTime;
 
            controller.Move(velocity * Time.deltaTime);
        }
    }
}