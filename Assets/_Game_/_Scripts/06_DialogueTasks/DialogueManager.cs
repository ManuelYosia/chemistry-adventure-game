using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    [Header("UI References")]
    public GameObject dialoguePanel;
    public Text nameText;
    public Text dialogueText;
    public Image characterIcon;

    [Header("Settings")]
    public float typingSpeed = 0.05f;

    public event Action OnDialogueStart;
    public event Action OnDialogueEnd;

    private Queue<DialogueEntry> sentences;
    private bool isTyping;
    private string currentSentence;
    private PlayerMovement player;
    private DialogueData currentDialogueData;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        sentences = new Queue<DialogueEntry>();
    }

    void Start()
    {
        player = FindFirstObjectByType<PlayerMovement>();
        dialoguePanel.SetActive(false);
    }

    public void StartDialogue(DialogueData dialogue)
    {
        currentDialogueData = dialogue;
        OnDialogueStart?.Invoke();
        if (player != null) player.SetFrozen(true);

        dialoguePanel.SetActive(true);
        sentences.Clear();

        foreach (DialogueEntry entry in dialogue.dialogueEntries)
        {
            sentences.Enqueue(entry);
        }

        DisplayNextSentence();
    }

    public void DisplayNextSentence()
    {
        if (isTyping)
        {
            CompleteSentence();
            return;
        }

        if (sentences.Count == 0)
        {
            EndDialogue();
            return;
        }

        DialogueEntry entry = sentences.Dequeue();
        nameText.text = entry.characterName;
        characterIcon.sprite = entry.characterSprite;
        currentSentence = entry.dialogueText;

        StopAllCoroutines();
        StartCoroutine(TypeSentence(currentSentence));
    }

    IEnumerator TypeSentence(string sentence)
    {
        dialogueText.text = "";
        isTyping = true;

        foreach (char letter in sentence.ToCharArray())
        {
            dialogueText.text += letter;
            
            if (AudioManager.Instance != null && !char.IsWhiteSpace(letter))
                AudioManager.Instance.PlaySFX("DialogueBlip");

            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
    }

    private void CompleteSentence()
    {
        StopAllCoroutines();
        dialogueText.text = currentSentence;
        isTyping = false;
    }

    void EndDialogue()
    {
        dialoguePanel.SetActive(false);
        if (player != null) player.SetFrozen(false);
        
        if (currentDialogueData != null)
        {
            // Handle Instruction Dialogue (Assigns a Task)
            if (currentDialogueData is InstructionDialogueData instruction)
            {
                if (instruction.taskToAssign != null)
                {
                    TaskManager.Instance.AssignTask(instruction.taskToAssign);
                }
            }

            // Handle Normal Dialogue (Chains to another dialogue)
            if (currentDialogueData is NormalDialogueData normal)
            {
                if (normal.nextDialogue != null)
                {
                    StartDialogue(normal.nextDialogue);
                }
            }
        }
        
        OnDialogueEnd?.Invoke();
    }
}
