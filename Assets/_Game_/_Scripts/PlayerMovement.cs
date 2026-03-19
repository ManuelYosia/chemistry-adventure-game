using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public Rigidbody2D rb;
    public int speed;
    public InputAction playerControls;

    Vector2 movementDirection = Vector2.zero;

    void OnEnable()
    {
        playerControls.Enable();
    }

    void onDisable()
    {
        playerControls.Disable();
    }

    // Update is called once per frame
    void Update()
    {
        movementDirection = playerControls.ReadValue<Vector2>();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(movementDirection.x * speed, movementDirection.y * speed);
    }
}
