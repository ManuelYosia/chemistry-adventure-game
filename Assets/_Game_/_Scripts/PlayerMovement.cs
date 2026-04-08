using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public Rigidbody2D rb;
    public int speed;
    public InputAction playerControls;

    Vector2 movementDirection = Vector2.zero;
    private bool isFrozen = false;

    // Public read-only access for other components to check state
    public bool CanMove => !isFrozen;

    void OnEnable()
    {
        playerControls.Enable();
    }

    void OnDisable()
    {
        playerControls.Disable();
    }

    /// <summary>
    /// Freeze or unfreeze player movement. Called by DialogueManager.
    /// </summary>
    public void SetFrozen(bool frozen)
    {
        isFrozen = frozen;

        if (frozen)
        {
            movementDirection = Vector2.zero;
            rb.linearVelocity = Vector2.zero;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (isFrozen)
        {
            movementDirection = Vector2.zero;
            return;
        }
        movementDirection = playerControls.ReadValue<Vector2>();
    }

    void FixedUpdate()
    {
        if (isFrozen)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }
        rb.linearVelocity = new Vector2(movementDirection.x * speed, movementDirection.y * speed);
    }
}
