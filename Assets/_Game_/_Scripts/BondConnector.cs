using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Image), typeof(RectTransform))]
public class BondConnector : MonoBehaviour, IPointerDownHandler
{
    public bool IsDrawing { get; private set; }
    public int BondLevel { get; private set; } = 1;

    public CombinerNode StartNode => startNode;
    public CombinerNode EndNode => endNode;

    private CombinerNode startNode;
    private CombinerNode endNode;
    private RectTransform rectTransform;
    private Image image;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        image = GetComponent<Image>();
        
        // Pivot at the left side so it stretches from start towards end
        rectTransform.pivot = new Vector2(0, 0.5f);
        
        // Ensure image can receive clicks
        image.raycastTarget = true;
    }

    public void StartDrawing(CombinerNode node)
    {
        startNode = node;
        IsDrawing = true;
        rectTransform.position = node.transform.position;
    }

    public void FinishDrawing(CombinerNode node)
    {
        endNode = node;
        IsDrawing = false;
        UpdateLine(node.transform.position);
        
        // Check if bond already exists between these two
        // If so, increment level (Requirement: "repeat action to upgrade bond")
        // Logic will be handled by WorkspaceManager potentially, but here for now.
    }

    private void Update()
    {
        if (IsDrawing)
        {
            UpdateLine(Input.mousePosition);
            
            // Requirement: "if i left click on empty space while drawing a line. it will cancel the line"
            if (Input.GetMouseButtonDown(0))
            {
                // We'll let WorkspaceManager handle the cancellation 
                // but we can check if it's NOT over a node here.
                if (!EventSystem.current.IsPointerOverGameObject())
                {
                    WorkspaceManager.Instance.CancelActiveBond();
                }
            }
        }
    }

    private void UpdateLine(Vector3 targetPosition)
    {
        Vector3 startPos = startNode.transform.position;
        Vector3 direction = targetPosition - startPos;
        float distance = direction.magnitude;

        // Visual adjustment for thickness based on BondLevel
        float thickness = 4f * BondLevel;
        rectTransform.sizeDelta = new Vector2(distance, thickness);
        
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        rectTransform.rotation = Quaternion.Euler(0, 0, angle);
    }

    public void IncrementBondLevel()
    {
        BondLevel++;
        if (BondLevel > 3) BondLevel = 1; // Double/Triple/Back to single
        UpdateLine(endNode.transform.position);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (IsDrawing) return;

        // Requirement: "Player can click the line to cancel the combination bond."
        WorkspaceManager.Instance.RemoveBond(this);
    }
}
