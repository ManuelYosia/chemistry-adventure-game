using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class WorkspaceManager : MonoBehaviour, IDropHandler
{
    public static WorkspaceManager Instance;

    [SerializeField] private GameObject bondPrefab;
    [SerializeField] private Transform bondContainer;
    [SerializeField] private GameObject workspaceUI;

    [Header("Hint Settings")]
    [SerializeField] private GameObject hintPanel;
    [SerializeField] private GameObject hintButton;
    [SerializeField] private TMPro.TextMeshProUGUI hintText;

    private List<CombinerNode> nodes = new List<CombinerNode>();
    private List<BondConnector> bonds = new List<BondConnector>();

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
    }

    public void OpenWorkspace()
    {
        if (workspaceUI != null)
        {
            workspaceUI.SetActive(true);
            if (bondContainer != null) bondContainer.SetAsFirstSibling();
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
        if (player != null) player.SetFrozen(false);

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
        CheckValidation();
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
            CheckValidation();
            return;
        }

        activeBond.FinishDrawing(node);
        bonds.Add(activeBond);
        activeBond = null;
        startNode = null;
        CheckValidation();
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
        CheckValidation();
    }

    public void CheckValidation()
    {
        if (TaskManager.Instance == null || TaskManager.Instance.CurrentTask == null) return;
        
        CompoundData target = TaskManager.Instance.CurrentTask.targetCompound;
        if (target == null) return;

        ValidationResult result = CompoundValidator.Instance.Validate(nodes, bonds, target);
        
        // Real-time feedback: Update node highlights
        foreach (var node in nodes)
        {
            node.SetStabilityHighlight(!result.UnstableNodes.Contains(node));
        }

        Debug.Log("Validation: " + result.Message);

        if (result.IsCorrect)
        {
            HandleSuccess(target);
        }
        else if (nodes.Count > 1 && bonds.Count > 0)
        {
            // Only count as a "real mistake" if the player has actually started bonding elements
            wrongValidationCount++;
            Debug.Log($"Workspace: Mistake {wrongValidationCount}/3 recorded.");

            if (wrongValidationCount >= 3 && hintButton != null)
            {
                hintButton.SetActive(true);
            }

            // Apply time penalty immediately without cooldown
            if (TimerManager.Instance != null && TaskManager.Instance.CurrentLevelData != null)
            {
                TimerManager.Instance.DeductTime(TaskManager.Instance.CurrentLevelData.penaltyAmount);
            }
        }
    }

    private void HandleSuccess(CompoundData target)
    {
        Debug.Log("Handling Success for " + target.compoundName);
        
        // 1. Add to inventory
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.AddItem(target);
        }

        // 2. Notify HUD to bring item to professor
        if (HUDManager.Instance != null)
        {
            if (TaskManager.Instance != null && TaskManager.Instance.CurrentTask != null && !string.IsNullOrEmpty(TaskManager.Instance.CurrentTask.hudDescription))
            {
                HUDManager.Instance.SetActionHint(TaskManager.Instance.CurrentTask.hudDescription);
            }
            else
            {
                HUDManager.Instance.SetActionHint("You created " + target.compoundName + "! Bring it to the Professor.");
            }
        }

        // 3. Trigger Dialogue if there is any
        CheckCompoundTrigger(target);

        // 4. Clear Workspace
        ClearWorkspace();
        CloseWorkspace();
    }

    private void CheckCompoundTrigger(CompoundData target)
    {
        if (TaskManager.Instance != null && TaskManager.Instance.CurrentLevelData != null)
        {
            var triggers = TaskManager.Instance.CurrentLevelData.compoundTriggers;
            if (triggers != null)
            {
                foreach (var trigger in triggers)
                {
                    if (trigger.compound == target && trigger.dialogue != null)
                    {
                        if (DialogueManager.Instance != null)
                        {
                            DialogueManager.Instance.StartDialogue(trigger.dialogue);
                            return;
                        }
                    }
                }
            }
        }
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

        // 1. Show Current Objective Hint
        if (TaskManager.Instance.CurrentTask != null && TaskManager.Instance.CurrentTask.targetCompound != null)
        {
            CompoundData target = TaskManager.Instance.CurrentTask.targetCompound;
            content += $"<b>Tujuan Target:</b>\n";
            content += $"Buat Senyawa <b>{target.compoundName}</b>\n";
            content += $"Rumus Kimia: <color=yellow>{target.formula}</color>\n\n";

            if (!string.IsNullOrEmpty(TaskManager.Instance.CurrentTask.workspaceHint))
            {
                content += $"<b>Petunjuk:</b> {TaskManager.Instance.CurrentTask.workspaceHint}\n\n";
            }
        }

        content += "<b>Referensi Elektron Valensi:</b>\n\n";
        HashSet<ElementData> elements = new HashSet<ElementData>();
        
        // Find all elements required by triggers in this level
        if (TaskManager.Instance.CurrentLevelData != null)
        {
            if (TaskManager.Instance.CurrentLevelData.elementTriggers != null)
            {
                foreach (var trigger in TaskManager.Instance.CurrentLevelData.elementTriggers)
                {
                    if (trigger.element != null) elements.Add(trigger.element);
                }
            }

            if (TaskManager.Instance.CurrentLevelData.compoundTriggers != null)
            {
                foreach (var trigger in TaskManager.Instance.CurrentLevelData.compoundTriggers)
                {
                    if (trigger.compound != null && trigger.compound.elements != null)
                    {
                        foreach (var el in trigger.compound.elements)
                        {
                            if (el != null) elements.Add(el);
                        }
                    }
                }
            }
        }

        if (elements.Count == 0)
        {
            content += "Tidak ada data valensi untuk level saat ini.";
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
