using UnityEngine;

public class DoorInteraction : Interactable
{
    [Header("Teleport Settings")]
    public Transform targetLocation;

    public override bool RequiresActiveTask => false;

    public override void Interact()
    {
        if (targetLocation == null)
        {
            Debug.LogError("DoorInteraction: targetLocation is not assigned on " + gameObject.name);
            return;
        }

        // Find Player
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            // Teleport player instantly to the target location
            player.transform.position = targetLocation.position;
        }
        else
        {
            Debug.LogWarning("DoorInteraction: Player GameObject with tag 'Player' not found in the scene.");
        }
    }
}
