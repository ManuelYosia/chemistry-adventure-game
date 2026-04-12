using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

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
                nearestInteractable.Interact();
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
