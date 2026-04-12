using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    public virtual bool RequiresActiveTask => true;
    public abstract void Interact();
}
