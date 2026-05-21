using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class WorkspaceManager : MonoBehaviour, IDropHandler
{
    public static WorkspaceManager Instance;

    [SerializeField] private GameObject bondPrefab;
    [SerializeField] private Transform bondContainer;
    [SerializeField] private GameObject workspaceUI;

    [Header("Global Database")]
    public List<CompoundData> allCompoundsDatabase;

    [Header("Hint Settings")]
    [SerializeField] private GameObject hintPanel;
    [SerializeField] private GameObject hintButton;
    [SerializeField] private UnityEngine.UI.Button combineButton;
    [SerializeField] private TMPro.TextMeshProUGUI hintText;
    [SerializeField] private TMPro.TextMeshProUGUI feedbackText;

    private List<CombinerNode> nodes = new List<CombinerNode>();
    private List<BondConnector> bonds = new List<BondConnector>();
    public bool IsWorkspaceActive => workspaceUI != null && workspaceUI.activeSelf;

    private BondConnector activeBond;
    private CombinerNode startNode;
    private int wrongValidationCount;
    private float lastPenaltyTime;
    [SerializeField] private float penaltyCooldown = 3f;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        if (workspaceUI != null) workspaceUI.SetActive(false);
        if (hintPanel != null) hintPanel.SetActive(false);
        if (feedbackText != null) feedbackText.text = "";

        if (combineButton != null)
        {
            combineButton.onClick.RemoveListener(OnCombineButtonClicked);
            combineButton.onClick.AddListener(OnCombineButtonClicked);
        }

        if (hintButton != null)
        {
            UnityEngine.UI.Button btn = hintButton.GetComponent<UnityEngine.UI.Button>();
            if (btn != null)
            {
                // Ensure no duplicates then add listener
                btn.onClick.RemoveListener(ToggleValenceHint);
                btn.onClick.AddListener(ToggleValenceHint);
            }
        }

        // Subscribe to dialogue events
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.OnDialogueStart += HandleDialogueStart;
            DialogueManager.Instance.OnDialogueEnd += HandleDialogueEnd;
        }
    }

    private void OnDestroy()
    {
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.OnDialogueStart -= HandleDialogueStart;
            DialogueManager.Instance.OnDialogueEnd -= HandleDialogueEnd;
        }
    }

    private void HandleDialogueStart()
    {
        if (combineButton != null) combineButton.gameObject.SetActive(false);
    }

    private void HandleDialogueEnd()
    {
        if (combineButton != null) combineButton.gameObject.SetActive(true);
    }

    public void OpenWorkspace()
    {
        if (workspaceUI != null)
        {
            workspaceUI.SetActive(true);
            if (bondContainer != null) bondContainer.SetAsFirstSibling();
            if (feedbackText != null) feedbackText.text = "";
        }

        wrongValidationCount = 0;
        lastPenaltyTime = -penaltyCooldown; // Allow immediate first penalty if needed
        if (hintButton != null) hintButton.SetActive(false);
        if (hintPanel != null) hintPanel.SetActive(false);

        PlayerMovement player = FindFirstObjectByType<PlayerMovement>();
        if (player != null) player.SetFrozen(true);
    }

    public void CloseWorkspace()
    {
        if (workspaceUI != null) workspaceUI.SetActive(false);

        PlayerMovement player = FindFirstObjectByType<PlayerMovement>();
        if (player != null)
        {
            // Do not unfreeze if a dialogue is currently active (e.g., success dialogue just started)
            bool isDialogueActive = DialogueManager.Instance != null && DialogueManager.Instance.dialoguePanel != null && DialogueManager.Instance.dialoguePanel.activeSelf;
            if (!isDialogueActive)
            {
                player.SetFrozen(false);
            }
        }

        ReturnElementsToInventory();
    }

    private void ReturnElementsToInventory()
    {
        if (InventoryManager.Instance != null)
        {
            foreach (var node in nodes)
            {
                if (node != null && node.elementData != null)
                {
                    InventoryManager.Instance.AddItem(node.elementData);
                }
            }
        }
        ClearWorkspace();
    }

    public void OnDrop(PointerEventData eventData)
    {
        GameObject droppedObject = eventData.pointerDrag;
        if (droppedObject == null) return;

        DraggableItem draggableItem = droppedObject.GetComponent<DraggableItem>();
        if (draggableItem == null) return;

        // Restriction: Only raw elements can be dropped into the workspace!
        if (draggableItem.elementData == null) return;

        // Add CombinerNode logic
        CombinerNode node = droppedObject.GetComponent<CombinerNode>();
        if (node == null)
        {
            node = droppedObject.AddComponent<CombinerNode>();
            node.Setup(draggableItem.elementData);
            nodes.Add(node);
        }

        // Parent the UI element to the UI Canvas, not the Manager GameObject
        draggableItem.parentAfterDrag = workspaceUI != null ? workspaceUI.transform : transform;
        UpdateStabilityVisuals();
    }

    public void OnNodeRightClick(CombinerNode node)
    {
        if (activeBond != null)
        {
            // If already drawing, and we right click a node, check if we're trying to add to the same connection?
            // Requirement says right click on element in combiner starts drawing a line.
            if (activeBond.IsDrawing) return;
        }

        startNode = node;
        GameObject bondObj = Instantiate(bondPrefab, bondContainer);
        activeBond = bondObj.GetComponent<BondConnector>();
        activeBond.StartDrawing(node);
    }

    public void OnNodeLeftClick(CombinerNode node)
    {
        if (activeBond == null || !activeBond.IsDrawing) return;

        if (node == startNode) return;

        // Check if a bond already exists between these two
        BondConnector existingBond = GetBondBetween(startNode, node);
        if (existingBond != null)
        {
            existingBond.IncrementBondLevel();
            CancelActiveBond(); // No need for the newly instantiated one
            UpdateStabilityVisuals();
            return;
        }

        activeBond.FinishDrawing(node);
        bonds.Add(activeBond);
        activeBond = null;
        startNode = null;
        UpdateStabilityVisuals();
    }

    private BondConnector GetBondBetween(CombinerNode a, CombinerNode b)
    {
        foreach (BondConnector bond in bonds)
        {
            if ((bond.StartNode == a && bond.EndNode == b) ||
                (bond.StartNode == b && bond.EndNode == a))
            {
                return bond;
            }
        }
        return null;
    }

    private void Update()
    {
        if (activeBond != null && activeBond.IsDrawing)
        {
            // Left click on empty space cancels the line
            if (Input.GetMouseButtonDown(0))
            {
                // Check if we clicked on a node. PointerEventData doesn't work easily in Update.
                // We'll rely on CombinerNode.OnPointerDown (LeftClick) to finish the bond first.
                // So if we reach here AND it's not handled by the node, we might want to cancel.
                // However, Execution order might be tricky.
                // A better way: Wait a frame or use a capture flag.
                // For now, let's keep it simple: if it's the same frame as a node click, we ignore.
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                CancelActiveBond();
            }
        }
        else
        {
            // If No active bond, Esc closes the workspace
            if (activeBond == null && Input.GetKeyDown(KeyCode.Escape))
            {
                if (workspaceUI != null && workspaceUI.activeSelf)
                {
                    CloseWorkspace();
                }
            }
        }
    }

    public void CancelActiveBond()
    {
        if (activeBond != null)
        {
            Destroy(activeBond.gameObject);
            activeBond = null;
            startNode = null;
        }
    }

    public void RemoveBond(BondConnector bond)
    {
        if (bonds.Contains(bond)) bonds.Remove(bond);
        Destroy(bond.gameObject);
        UpdateStabilityVisuals();
    }

    public void RemoveNode(CombinerNode node)
    {
        if (!nodes.Contains(node)) return;

        // If we are currently drawing a bond starting from this node, cancel it
        if (startNode == node)
        {
            CancelActiveBond();
        }

        // Find and remove all bonds connected to this node
        List<BondConnector> bondsToRemove = new List<BondConnector>();
        foreach (var bond in bonds)
        {
            if (bond.StartNode == node || bond.EndNode == node)
            {
                bondsToRemove.Add(bond);
            }
        }

        foreach (var bond in bondsToRemove)
        {
            RemoveBond(bond);
        }

        // Return element to inventory
        if (InventoryManager.Instance != null && node.elementData != null)
        {
            InventoryManager.Instance.AddItem(node.elementData);
        }

        nodes.Remove(node);
        Destroy(node.gameObject);

        UpdateStabilityVisuals();
    }

    public void OnCombineButtonClicked()
    {
        CheckValidation();
    }

    private void UpdateStabilityVisuals()
    {
        List<CombinerNode> unstableNodes = CompoundValidator.Instance.GetUnstableNodes(nodes, bonds);
        foreach (var node in nodes)
        {
            node.SetStabilityHighlight(!unstableNodes.Contains(node));
        }
    }

    public void CheckValidation()
    {
        CompoundData crafted = CraftCompound();

        if (crafted != null)
        {
            ValidateWithTask(crafted);
        }
        else
        {
            ShowFeedback("Salah!", Color.red);
            // Shake animation on error
            StartCoroutine(ShakeWorkspace());

            // Update visuals (just in case, though they should already be correct from real-time updates)
            UpdateStabilityVisuals();

            // Penalties
            if (nodes.Count > 1 && bonds.Count > 0)
            {
                wrongValidationCount++;
                if (wrongValidationCount >= 3 && hintButton != null) hintButton.SetActive(true);

                if (TimerManager.Instance != null && TaskManager.Instance.CurrentLevelData != null)
                {
                    TimerManager.Instance.DeductTime(TaskManager.Instance.CurrentLevelData.penaltyAmount);
                    if (AudioManager.Instance != null)
                        AudioManager.Instance.PlaySFX("Error");
                }
            }
        }
    }

    private void ShowFeedback(string message, Color color)
    {
        if (feedbackText == null) return;
        feedbackText.text = message;
        feedbackText.color = color;

        // Stop any previous clear coroutine and start a new one

        StopCoroutine("ClearFeedbackAfterDelay");
        StartCoroutine(ClearFeedbackAfterDelay(2f));
    }

    private System.Collections.IEnumerator ClearFeedbackAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (feedbackText != null) feedbackText.text = "";
    }

    private System.Collections.IEnumerator ShakeWorkspace()
    {
        Vector3 originalPos = workspaceUI.transform.localPosition;
        float elapsed = 0f;
        float duration = 0.5f;
        float magnitude = 10f;

        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;

            workspaceUI.transform.localPosition = new Vector3(originalPos.x + x, originalPos.y + y, originalPos.z);
            elapsed += Time.deltaTime;
            yield return null;
        }

        workspaceUI.transform.localPosition = originalPos;
    }

    private CompoundData CraftCompound()
    {
        if (allCompoundsDatabase == null || allCompoundsDatabase.Count == 0) return null;

        CompoundData crafted = null;

        foreach (var candidate in allCompoundsDatabase)
        {
            ValidationResult candidateRes = CompoundValidator.Instance.Validate(nodes, bonds, candidate);
            if (candidateRes.IsCorrect)
            {
                crafted = candidate;
                break;
            }
        }

        if (crafted != null)
        {
            foreach (var node in nodes) node.SetStabilityHighlight(true);

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlaySFX("Success");
        }

        return crafted;
    }

    private void ValidateWithTask(CompoundData crafted)
    {
        // 1. Unconditionally add successful crafted items to inventory
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.AddItem(crafted);
        }

        // 2. Check if this satisfies an active Crafting Task
        bool isTarget = false;
        if (TaskManager.Instance != null && TaskManager.Instance.CurrentTask is CraftingTaskData craftingTask)
        {
            if (crafted == craftingTask.targetCompound)
            {
                isTarget = true;
            }
        }

        if (isTarget)
        {
            ShowFeedback("Target Tercapai!", Color.green);
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX("Success");

            // Wait before completing task (which might close UI and trigger dialogue)

            StartCoroutine(DelayedCompleteTask());
        }
        else
        {
            ShowFeedback("Senyawa Berhasil!", Color.green);
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX("Success");
        }
    }

    private System.Collections.IEnumerator DelayedCompleteTask()
    {
        yield return new WaitForSeconds(1.5f);


        if (TaskManager.Instance != null)
        {
            TaskManager.Instance.CompleteTask();
        }

        // Optional: Close workspace on target completion
        ClearWorkspace();
        CloseWorkspace();
    }

    public void ToggleValenceHint()
    {
        if (hintPanel == null) return;
        hintPanel.SetActive(!hintPanel.activeSelf);
        if (hintPanel.activeSelf) UpdateHintContent();
    }

    private void UpdateHintContent()
    {
        if (hintText == null || TaskManager.Instance == null) return;

        string content = "";
        HashSet<ElementData> elements = new HashSet<ElementData>();

        // 1. Show Current Objective Hint
        if (TaskManager.Instance.CurrentTask is CraftingTaskData crafting)
        {
            CompoundData target = crafting.targetCompound;
            if (target != null)
            {
                content += $"<b>Tujuan Target:</b>\n";
                content += $"Buat Senyawa <b>{target.compoundName}</b>\n";
                content += $"Rumus Kimia: <color=yellow>{target.formula}</color>\n\n";

                if (!string.IsNullOrEmpty(crafting.workspaceHint))
                {
                    content += $"<b>Petunjuk:</b> {crafting.workspaceHint}\n\n";
                }

                // Add elements to hint
                foreach (var el in target.elements)
                {
                    if (el != null) elements.Add(el);
                }
            }
        }

        content += "<b>Referensi Elektron Valensi:</b>\n\n";

        if (elements.Count == 0)
        {
            content += "Tidak ada data valensi aktif saat ini.";
        }
        else
        {
            foreach (var el in elements)
            {
                content += string.Format("• {0} ({1}): <b>{2}</b>\n", el.elementName, el.symbol, el.valenceElectrons);
            }
        }

        hintText.text = content;
    }

    public void ClearWorkspace()
    {
        foreach (var node in nodes) Destroy(node.gameObject);
        foreach (var bond in bonds) Destroy(bond.gameObject);

        nodes.Clear();
        bonds.Clear();

        CancelActiveBond();
    }
}
