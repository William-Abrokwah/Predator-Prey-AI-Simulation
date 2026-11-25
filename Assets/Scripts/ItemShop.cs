using UnityEngine;
using UnityEngine.InputSystem;

public class ItemShop : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ResourceManager resourceManager;
    [SerializeField] private TreeManager treeManager;

    [Header("Trees")]
    [SerializeField] private int treeCost = 1;
    [SerializeField] private int treesPerPurchase = 3;

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) 
        {
            return;
        }
        
        if (keyboard.digit1Key.wasPressedThisFrame)
        {
            BuyTrees();
        }
    }

    // Spends points to buy trees if the player can afford it
    private void BuyTrees()
    {
        // If player can't afford to buy, do nothing
        if (!resourceManager.CanAfford(treeCost))
        {
            return;
        }

        // Only spend points if at least one tree was spawned
        int spawned = treeManager.SpawnTrees(treesPerPurchase);
        if (spawned > 0)
        {
            resourceManager.Spend(treeCost);
        }
    }
}
