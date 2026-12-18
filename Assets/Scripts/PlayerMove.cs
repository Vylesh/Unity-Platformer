using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    // Which layers count as "ground" (set this in Inspector)
    public LayerMask whatIsGround;

    // Position used to check if the player is standing on ground
    public Transform groundCheck;

    // Is the player currently on the ground?
    public bool isGrounded;

    // How high the player jumps
    public float jumpForce;

    // How fast the player moves left/right
    public float speed;

    // Reference to the Rigidbody2D component
    Rigidbody2D rb;

    void Start()
    {
        // Get the Rigidbody2D component attached to this object
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // If Jump button is pressed and the player is on the ground
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
        {
            // Add force upward to jump
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            // Prevent double jumping — will be reset in FixedUpdate
            isGrounded = false;
        }
    }

    void FixedUpdate()
    {
        // Check if GroundCheck touches ground layer
        isGrounded = Physics2D.OverlapPoint(groundCheck.position, whatIsGround);
         
        float x = 0f;

        // Get horizontal input (left/right or A/D)
        if (Keyboard.current != null)
      {
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            x = -1f;
        else if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            x = 1f;
      }

        // Build movement vector (keep vertical speed)
        Vector3 move = new Vector3(x * speed, rb.linearVelocity.y, 0f);

        // Apply it to the Rigidbody
        rb.linearVelocity = move;
    }
}