using UnityEngine;
using System.Collections.Generic;

public class WolfManager : MonoBehaviour
{   
    [Header("References")]
    [SerializeField] private Wolf wolfPrefab;
    [SerializeField] private EntityManager entityManager;
    [SerializeField] private PlayArea playArea;
    [SerializeField] private TreeManager treeManager;

    [Header("Spawning")]
    [SerializeField] private int wolfCount = 8;

    private readonly List<Wolf> wolves = new List<Wolf>();
    public IReadOnlyList<Wolf> Wolves => wolves;
    
    private void Start()
    {
        SpawnWolves(wolfCount);
    }

    // Spawns the wolf pack
    private void SpawnWolves(int n) 
    {
        for (int i = 0; i < n; i++)
        {  
            Wolf wolf = entityManager.TrySpawn(wolfPrefab, transform);
            if (wolf != null)
            {
                wolf.Init(playArea, treeManager, this);
                wolves.Add(wolf);
            }
        }
    }
}