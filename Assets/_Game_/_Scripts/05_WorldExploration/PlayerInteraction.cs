using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Settings")]
    public float interactionRange = 2f;
    public LayerMask interactableLayer;
    public KeyCode interactionKey = KeyCode.E;

    private Interactable nearestInteractable;

    private void Update()
    {
        FindNearestInteractable();

        if (Input.GetKeyDown(interactionKey))
        {
            if (nearestInteractable != null)
            {
                Debug.Log("PlayerInteraction: Nearest interactable: " + nearestInteractable.name);
                // Check if interaction requires a task and if the task is active
                if (!nearestInteractable.RequiresActiveTask || (TaskManager.Instance != null && TaskManager.Instance.CurrentState != TaskState.None))
                {
                    nearestInteractable.Interact();
                }
                else
                {
                    Debug.Log("PlayerInteraction: Talk to the professor to start your task first!");
                }
            }
        }
    }

    private void FindNearestInteractable()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, interactionRange, interactableLayer);


        float closestDistance = Mathf.Infinity;
        Interactable closest = null;

        foreach (Collider2D col in colliders)
        {
            Interactable interactable = col.GetComponent<Interactable>();
            if (interactable != null)
            {
                float distance = Vector2.Distance(transform.position, col.transform.position);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closest = interactable;
                }
            }
        }

        nearestInteractable = closest;

    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionRange);
    }
}
