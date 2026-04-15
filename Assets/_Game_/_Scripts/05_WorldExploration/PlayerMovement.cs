using UnityEngine;
using UnityEngine.InputSystem;

enum PlayerState { Idle, Walking }
enum PlayerDirection { Up, Down, Left, Right }

[RequireComponent(typeof(Animator))]
public class PlayerMovement : MonoBehaviour
{
    public Rigidbody2D rb;
    public int speed;
    public InputAction playerControls;

    public Animator animator;
    Vector2 movementDirection = Vector2.zero;
    private bool isFrozen = false;
    private PlayerDirection lastDirection = PlayerDirection.Down;

    // Public read-only access for other components to check state
    public bool CanMove => !isFrozen;

    void Start()
    {
        if (animator == null) animator = GetComponent<Animator>();
    }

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
            UpdateAnimations();
            return;
        }
        movementDirection = playerControls.ReadValue<Vector2>();
        UpdateAnimations();
    }

    private void UpdateAnimations()
    {
        if (animator == null) return;

        bool isMoving = movementDirection.sqrMagnitude > 0.01f;

        // Reset all run and idle bools
        animator.SetBool("isRunUp", false);
        animator.SetBool("isRunDown", false);
        animator.SetBool("isRunLeft", false);
        animator.SetBool("isRunRight", false);
        animator.SetBool("isIdleUp", false);
        animator.SetBool("isIdleDown", false);
        animator.SetBool("isIdleLeft", false);
        animator.SetBool("isIdleRight", false);

        if (isMoving)
        {
            // Determine direction (prioritize vertical if diagonal)
            if (Mathf.Abs(movementDirection.y) >= Mathf.Abs(movementDirection.x))
            {
                if (movementDirection.y > 0)
                {
                    animator.SetBool("isRunUp", true);
                    lastDirection = PlayerDirection.Up;
                }
                else
                {
                    animator.SetBool("isRunDown", true);
                    lastDirection = PlayerDirection.Down;
                }
            }
            else
            {
                if (movementDirection.x > 0)
                {
                    animator.SetBool("isRunRight", true);
                    lastDirection = PlayerDirection.Right;
                }
                else
                {
                    animator.SetBool("isRunLeft", true);
                    lastDirection = PlayerDirection.Left;
                }
            }
        }
        else
        {
            // Idle based on last direction
            switch (lastDirection)
            {
                case PlayerDirection.Up: animator.SetBool("isIdleUp", true); break;
                case PlayerDirection.Down: animator.SetBool("isIdleDown", true); break;
                case PlayerDirection.Left: animator.SetBool("isIdleLeft", true); break;
                case PlayerDirection.Right: animator.SetBool("isIdleRight", true); break;
            }
        }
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
