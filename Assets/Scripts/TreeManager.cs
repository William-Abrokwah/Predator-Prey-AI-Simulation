using UnityEngine;
using System.Collections.Generic;

public class TreeManager : MonoBehaviour
{   
    [Header("References")]
    [SerializeField] private TreeObstacle treePrefab;
    [SerializeField] private EntityManager entityManager;  

    [Header("Spawning")]
    [SerializeField] private int minInitialTrees = 10;
    [SerializeField] private int maxInitialTrees = 20;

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
            TreeObstacle tree = entityManager.TrySpawn(treePrefab, transform);
            if (tree != null)
            {
                trees.Add(tree);
                spawned++;
            }
        }

        // returns how many were placed
        return spawned;
    }
}
