using UnityEngine;
using UnityEngine.InputSystem;

public class DialogueUI : MonoBehaviour
{
    private DialogueManager manager;

    void Start()
    {
        manager = DialogueManager.Instance;
    }

    void Update()
    {
        if (manager == null) return;

        // Skip to next sentence with Space or Enter while dialogue is active
        if (manager.dialoguePanel.activeSelf && (Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.enterKey.wasPressedThisFrame))
        {
            AdvanceDialogue();
        }
    }

    // This method is also used as a button listener in the Inspector
    public void AdvanceDialogue()
    {
        if (manager != null)
        {
            manager.DisplayNextSentence();
        }
    }
}
