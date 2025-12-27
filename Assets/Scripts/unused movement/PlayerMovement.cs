using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    Rigidbody2D rb;
    SpriteRenderer sr;
    
    PlayerInput playerInput;
    InputAction move;
    [SerializeField] float xSpeed = 4, jumpForce = 4;
    Vector2 moveDir;

    public bool isGrounded;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        playerInput = GetComponent<PlayerInput>();
        move = playerInput.actions["Move"];
    }

    void Update()
    {
        moveDir = move.ReadValue<Vector2>();
        rb.linearVelocityX = moveDir.x * xSpeed;

        if (rb.linearVelocityX > 0) sr.flipX = false;
        else if (rb.linearVelocityX < 0) sr.flipX = true;

        if (isGrounded && Keyboard.current.spaceKey.wasPressedThisFrame) rb.AddForceY(jumpForce, ForceMode2D.Impulse);
    }
}
