using UnityEngine;
using System.Collections.Generic;

public class CaribouManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Caribou caribouPrefab;
    [SerializeField] private EntityManager entityManager;
    [SerializeField] private WolfManager wolfManager;
    [SerializeField] private PlayArea playArea;

    [Header("Spawning")]
    [SerializeField] private int caribouCount = 2;

    private readonly List<Caribou> caribous = new List<Caribou>();
    
    public IReadOnlyList<Caribou> Caribous => caribous;

    private void Start()
    {
        SpawnCaribous(caribouCount);
    }

    // Spawns the caribous
    private void SpawnCaribous(int n) 
    {
        for (int i = 0; i < n; i++)
        {  
            Caribou caribou = entityManager.TrySpawn(caribouPrefab, transform);
            if (caribou != null)
            {
                caribou.Init(wolfManager, playArea, entityManager);
                caribous.Add(caribou);
            }
        }
    }

    // Removes a caribou once wolves consume it
    public void Kill(Caribou caribou)
    {
        caribous.Remove(caribou);
        entityManager.Unregister(caribou);
        Destroy(caribou.gameObject);
    }
}