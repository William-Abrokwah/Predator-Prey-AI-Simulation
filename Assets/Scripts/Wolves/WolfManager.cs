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
    [SerializeField] private float scatterHearingRadius = 15f; // wolves this close to a gunshot scatter

    [Header("Hunting")]
    [SerializeField] private CaribouManager caribouManager;
    [SerializeField] private float sightRange = 10f;  // How close a wolf needs to be to spot a caribou
    [SerializeField] private float minSafeDistance = 3f;  // Distance pack keeps from an exhausted caribou
    [SerializeField] private float extraSafeDistance = 9f; // Extra distance the pack keeps from a full-energy caribou
    [SerializeField] private float attackEnergyThreshold = 0.15f; // Pack attacks once the prey's energy is at or below this
    [SerializeField] private float killReach = 0.3f; // Gap between wolf and prey that still counts as contact

    // What the pack is currently doing
    public enum HuntState { Roaming, Following, Surrounding, Attacking }

    private Caribou target;   // The caribou the pack is hunting, null while roaming
    private readonly List<Wolf> wolves = new List<Wolf>();
    private HuntState state = HuntState.Roaming; // The pack begins in a roaming state

    public IReadOnlyList<Wolf> Wolves => wolves;
    public float PackRadius => packRadius;
    public Caribou Target => target;
    public HuntState State => state;

    private void Start()
    {
        SpawnWolves(wolfCount);
    }

    private void Update()
    {
        // Find target to hunt if target is null
        if (target == null)
        {
            target = FindPrey();
        }

        // Consume the prey if any wolf has reached it while attacking
        if (state == HuntState.Attacking && target != null && target.IsTouchingAny(wolves, killReach))
        {
            caribouManager.Kill(target);
            target = null;
        }

        // Decide what pack is doing this frame
        if (target == null)
        {
            state = HuntState.Roaming;
        }
        else if (target.Energy <= attackEnergyThreshold)
        {
            state = HuntState.Attacking;
        }
        else if (target.IsMoving)
        {
            state = HuntState.Following;
        }
        else
        {
            state = HuntState.Surrounding;
        }

        // Debug line from the pack to its target
        if (target != null) 
        {
            Debug.DrawLine(GetPackCenter(), target.transform.position, Color.white);
        }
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

    // Distance wolves keep from the target, proportionally larger based on the prey's energy
    public float GetSafeDistance()
    {
        return minSafeDistance + extraSafeDistance * target.Energy;
    }
    
    // Returns the first caribou within sightRange of any wolf, or null
    private Caribou FindPrey()
    {
        foreach (Caribou caribou in caribouManager.Caribous)
        {
            foreach (Wolf wolf in wolves)
            {
                float distance = Vector3.Distance(wolf.transform.position, caribou.transform.position);
                if (distance < sightRange)
                {
                    return caribou;
                }
            }
        }
        return null;
    }

    // Returns a position on a circle around the target, 
    // evenly spaced by the wolf's index in the pack.
    public Vector3 GetSurroundPosition(Wolf wolf)
    {
        int index = wolves.IndexOf(wolf);
        float angle = 2f * Mathf.PI * index / wolves.Count;

        // Circle radius is the current safe distance
        Vector3 surroundOffset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * GetSafeDistance();
        return target.transform.position + surroundOffset;
    }

    // Removes the wolf once the caribou shoots it
    public void Kill(Wolf wolf)
    {
        wolves.Remove(wolf);
        entityManager.Consume(wolf);
    }

    // Makes every wolf within hearing range of the gunshot flee from it for a while
    public void Scatter(Vector3 shotPosition)
    {
        foreach (Wolf wolf in wolves)
        {
            if (Vector3.Distance(wolf.transform.position, shotPosition) < scatterHearingRadius)
            {
                wolf.Scatter(shotPosition);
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

    public Vector3 GetPackAverageVelocity()
    {
        // No wolves left, so there is no pack velocity
        if (wolves.Count == 0)
        {
            return Vector3.zero;
        }

        // Compute the sum of each wolf's velocity
        Vector3 sum = Vector3.zero;
        foreach (Wolf wolf in wolves)
        {
            sum += wolf.Velocity;
        }

        // The average velocity of all the wolves
        Vector3 average = sum / wolves.Count;

        return average;
    }
}