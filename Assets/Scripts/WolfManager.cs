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

    [Header("Wolf Pack")]
    [SerializeField] private float packRadius = 5f;  // Wolves try to stay within this radius of the pack center

    private readonly List<Wolf> wolves = new List<Wolf>();
    
    public IReadOnlyList<Wolf> Wolves => wolves;
    public float PackRadius => packRadius;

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

    public Vector3 GetPackCenter()
    {
        // No wolves left, so there is no pack center
        if (wolves.Count == 0)
        {
            return Vector3.zero;
        }

        // Compute the sum of each wolf's position
        Vector3 sum = Vector3.zero;
        foreach (Wolf wolf in wolves)
        {
            sum += wolf.transform.position;
        }

        // The average position of all the wolves (The pack's center)
        Vector3 center = sum / wolves.Count;
        return center;
    }
}