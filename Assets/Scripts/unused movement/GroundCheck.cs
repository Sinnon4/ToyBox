using UnityEngine;

public class GroundCheck : MonoBehaviour
{
    PlayerMovement PlayerMov;

    void Awake()
    {
        PlayerMov = GetComponentInParent<PlayerMovement>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.name == "Square") PlayerMov.isGrounded = true;
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.name == "Square") PlayerMov.isGrounded = false;
    }
}
