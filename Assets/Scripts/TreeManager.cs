using UnityEngine;
using System.Collections.Generic;

public class TreeManager : MonoBehaviour
{   
    [Header("References")]
    [SerializeField] private TreeObstacle treePrefab;
    [SerializeField] private PlayArea playArea;

    [Header("Spawning")]
    [SerializeField] private int minInitialTrees = 10;
    [SerializeField] private int maxInitialTrees = 20;
    [SerializeField] private float spacing = 1f;
    [SerializeField] private int maxPlacementAttempts = 100;

    private readonly List<TreeObstacle> trees = new List<TreeObstacle>();
    public IReadOnlyList<TreeObstacle> Trees => trees;

    private void Start()
    {
        int n = Random.Range(minInitialTrees, maxInitialTrees + 1);
        SpawnTrees(n);
    }

    public int SpawnTrees(int n) 
    {
        int spawned = 0;
        for (int i = 0; i < n; i++)
        {  
            TreeObstacle tree = TrySpawnTree();
            if (tree != null)
            {
                trees.Add(tree);
                spawned++;
            }
        }

        // returns how many were placed
        return spawned;
    }

    private TreeObstacle TrySpawnTree() 
    {
        Vector3? position = FindFreePosition(treePrefab.Radius);

        // Returns null if no position was found
        if (!position.HasValue)
        {
            return null;
        }

        return Instantiate(treePrefab, position.Value, Quaternion.identity, transform);
    }

    private Vector3? FindFreePosition(float radius)
    {
        for (int attempt = 0; attempt < maxPlacementAttempts; attempt++)
        {
            // Gets a random position in the play area
            Vector3 position = playArea.GetRandomPoint(radius);

            // Check if the position is free
            if (IsPositionFree(position, radius))
            {
                return position;
            }
        }
        return null;
    }

    // Checks if a tree placed at the position would overlap with any existing tree
    private bool IsPositionFree(Vector3 position, float radius) 
    {
        foreach(TreeObstacle tree in trees) 
        {
            // Determining the distance between the position and an existing tree's position
            float distance = Vector3.Distance(position, tree.transform.position);

            // Calculating minimum distance we want the spawned tree to have from other trees
            float minDistance = radius + tree.Radius + spacing;

            // If distance between positions is less than the minimum distance. Not a valid position.
            if (distance < minDistance) 
            {
                return false;
            }
        }

        // Position is free
        return true;
    }
}
