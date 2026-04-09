using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class WorkspaceManager : MonoBehaviour, IDropHandler
{
    public static WorkspaceManager Instance;

    [SerializeField] private GameObject bondPrefab;
    [SerializeField] private Transform bondContainer;

    private List<CombinerNode> nodes = new List<CombinerNode>();
    private List<BondConnector> bonds = new List<BondConnector>();

    private BondConnector activeBond;
    private CombinerNode startNode;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void OnDrop(PointerEventData eventData)
    {
        GameObject droppedObject = eventData.pointerDrag;
        if (droppedObject == null) return;

        DraggableItem draggableItem = droppedObject.GetComponent<DraggableItem>();
        if (draggableItem == null) return;

        // Add CombinerNode logic
        CombinerNode node = droppedObject.GetComponent<CombinerNode>();
        if (node == null)
        {
            node = droppedObject.AddComponent<CombinerNode>();
            node.Setup(draggableItem.elementData);
            nodes.Add(node);
        }

        draggableItem.parentAfterDrag = transform;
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
        if (TaskManager.Instance == null || TaskManager.Instance.CurrentQuestion == null) return;
        
        CompoundData target = TaskManager.Instance.CurrentQuestion.targetCompound;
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
    }

    private void HandleSuccess(CompoundData target)
    {
        Debug.Log("Handling Success for " + target.compoundName);
        
        // 1. Add to inventory
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.AddItem(target);
        }

        // 2. Clear Workspace
        ClearWorkspace();

        // 3. Notify TaskManager / Level Progression
        // For now, just Log. We might want a "Next Question" logic.
        // TaskManager.Instance.CompleteQuestion();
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
