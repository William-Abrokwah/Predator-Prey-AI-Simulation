using UnityEngine;
using UnityEngine.InputSystem;

public class ItemShop : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ResourceManager resourceManager;
    [SerializeField] private TreeManager treeManager;
    [SerializeField] private EntityManager entityManager;  

    [Header("Trees")]
    [SerializeField] private int treeCost = 1;
    [SerializeField] private int treesPerPurchase = 3;

    [Header("Moss")]
    [SerializeField] private Moss mossPrefab;
    [SerializeField] private int mossCost = 2;

    [Header("Rifle")]
    [SerializeField] private Rifle riflePrefab;
    [SerializeField] private int rifleCost = 4;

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

        if (keyboard.digit2Key.wasPressedThisFrame)
        {
            BuyMoss();
        }

        if (keyboard.digit3Key.wasPressedThisFrame)
        {
            BuyRifle();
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

    // Spends points to buy moss if the player can afford it
    private void BuyMoss()
    {
        // If player can't afford to buy, do nothing
        if (!resourceManager.CanAfford(mossCost))
        {
            return;
        }

        // Only spend points if moss was spawned
        Moss moss = entityManager.TrySpawn(mossPrefab, transform);
        if (moss != null)
        {
            resourceManager.Spend(mossCost);
        }
    }

    // Spends points to buy a rifle if the player can afford it
    private void BuyRifle()
    {
        // If player can't afford to buy, do nothing
        if (!resourceManager.CanAfford(rifleCost))
        {
            return;
        }

        // Only spend points if rifle was spawned
        Rifle rifle = entityManager.TrySpawn(riflePrefab, transform);
        if (rifle != null)
        {
            resourceManager.Spend(rifleCost);
        }
    }
}
