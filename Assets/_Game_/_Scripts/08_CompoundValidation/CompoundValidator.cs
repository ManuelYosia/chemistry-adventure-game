using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public struct ValidationResult
{
    public bool IsCorrect;
    public bool IsStable;
    public string Message;
    public List<CombinerNode> UnstableNodes;
}

public class CompoundValidator : MonoBehaviour
{
    public static CompoundValidator Instance;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    /// <summary>
    /// Validates the current workspace configuration against a target compound.
    /// </summary>
    public ValidationResult Validate(List<CombinerNode> nodes, List<BondConnector> bonds, CompoundData target)
    {
        if (target == null) return new ValidationResult { IsCorrect = false, Message = "No target compound assigned.", UnstableNodes = GetUnstableNodes(nodes, bonds) };

        var unstableNodes = GetUnstableNodes(nodes, bonds);

        // 1. Basic Count Check
        if (nodes.Count != target.elements.Count)
        {
            return new ValidationResult { IsCorrect = false, Message = $"Incorrect number of atoms. Needed: {target.elements.Count}, Current: {nodes.Count}", UnstableNodes = unstableNodes };
        }

        // Check if element types match
        var currentElements = nodes.Select(n => n.elementData).ToList();
        var targetElements = new List<ElementData>(target.elements);
        
        foreach (var element in currentElements)
        {
            if (!targetElements.Contains(element))
            {
                return new ValidationResult { IsCorrect = false, Message = $"Unexpected element: {element.elementName}", UnstableNodes = unstableNodes };
            }
            targetElements.Remove(element);
        }

        if (targetElements.Count > 0)
        {
            return new ValidationResult { IsCorrect = false, Message = "Missing required elements.", UnstableNodes = unstableNodes };
        }

        // 2. Stability Check
        bool allStable = unstableNodes.Count == 0;

        // 3. Centrality Check (Topology)
        bool centralityCorrect = CheckCentrality(nodes, bonds, target);

        if (allStable && centralityCorrect)
        {
            return new ValidationResult { IsCorrect = true, IsStable = true, Message = "Correct! " + target.compoundName + " created.", UnstableNodes = unstableNodes };
        }
        else if (!allStable)
        {
            return new ValidationResult { IsCorrect = false, IsStable = false, Message = "Unstable structure. Check your bonds.", UnstableNodes = unstableNodes };
        }
        else
        {
            return new ValidationResult { IsCorrect = false, IsStable = true, Message = "Stable but incorrect structure (Topology mismatch).", UnstableNodes = unstableNodes };
        }
    }

    /// <summary>
    /// Returns a list of nodes that do not satisfy the octet/duet rule.
    /// </summary>
    public List<CombinerNode> GetUnstableNodes(List<CombinerNode> nodes, List<BondConnector> bonds)
    {
        var unstableNodes = new List<CombinerNode>();
        foreach (var node in nodes)
        {
            int sharedElectrons = GetSharedElectrons(node, bonds);
            int totalElectrons = node.elementData.valenceElectrons + sharedElectrons;

            // Octet rule: 8, Duet rule (Hydrogen): 2
            int targetValence = (node.elementData.symbol == "H") ? 2 : 8;

            if (totalElectrons != targetValence)
            {
                unstableNodes.Add(node);
            }
        }
        return unstableNodes;
    }

    private int GetSharedElectrons(CombinerNode node, List<BondConnector> bonds)
    {
        int total = 0;
        foreach (var bond in bonds)
        {
            if (bond.StartNode == node || bond.EndNode == node)
            {
                total += bond.BondLevel; // Each bond level adds 1 electron to each atom (Wait, bond order 1 = 2 electrons shared, so 1 each)
                // In chemistry: Shared = BondOrder * 1 for each atom's "total" count? 
                // Actually: Total = Valence + BondOrder. 
                // e.g. O (6) + 2 bonds = 8.
            }
        }
        return total;
    }

    private bool CheckCentrality(List<CombinerNode> nodes, List<BondConnector> bonds, CompoundData target)
    {
        // Centrality approach: 
        // 1. All atoms in target.centralElements must be connected to more than one atom (usually)
        // 2. All atoms in target.peripheralElements must be connected to a central atom.
        
        var centralNodes = nodes.Where(n => target.centralElements.Contains(n.elementData)).ToList();
        var peripheralNodes = nodes.Where(n => target.peripheralElements.Contains(n.elementData)).ToList();

        // Basic check: all peripheral nodes connected to at least one central node
        foreach (var pNode in peripheralNodes)
        {
            bool connectedToCentral = false;
            foreach (var bond in bonds)
            {
                if ((bond.StartNode == pNode && centralNodes.Contains(bond.EndNode)) ||
                    (bond.EndNode == pNode && centralNodes.Contains(bond.StartNode)))
                {
                    connectedToCentral = true;
                    break;
                }
            }
            if (!connectedToCentral) return false;
        }

        return true;
    }
}
