using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;

public class Caribou : Entity
{
    // References set by Init
    private WolfManager wolfManager;
    private PlayArea playArea;
    private EntityManager entityManager;

    [Header("Energy")]
    [SerializeField] private float threatRadius = 8f;
    [SerializeField] private float energyLossPerWolfPerSecond = 0.02f; 

    [Header("Movement")]
    [SerializeField] private float arrivalDistance = 0.5f; // close enough to count as arrived
    [SerializeField] private float idleTime = 3f; // seconds to stand still after reaching a destination

    [Header("Planning")]
    [SerializeField] private float lowEnergyThreshold = 0.5f; // below this energy, the caribou wants to eat

    private int riflesCarried; // rifles picked up and not yet fired
    private NavMeshAgent agent;
    private float energy = 1f;
    private float idleTimer;   // time left before picking the next destination
    
    public float Energy => energy;
    public bool IsMoving => agent.velocity.magnitude > 0.05f;

    public void Init(WolfManager wolfManager, PlayArea playArea, EntityManager entityManager)
    {
        this.wolfManager = wolfManager;
        this.playArea = playArea;
        this.entityManager = entityManager;
    }

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        DrainEnergy(); // Drains energy when wolves are nearby
        TemporaryWander();
    }

    // Count the # of wolves within threatRadius
    private int CountNearbyWolves()
    {
        int nearbyWolves = 0;
        foreach (Wolf wolf in wolfManager.Wolves)
        {
            if (Vector3.Distance(transform.position, wolf.transform.position) < threatRadius)
            {
                nearbyWolves++;
            }
        }
        return nearbyWolves;
    }

    private void DrainEnergy()
    {   
        // Reduce energy based on # of nearby wolves
        energy -= CountNearbyWolves() * energyLossPerWolfPerSecond * Time.deltaTime;
        energy = Mathf.Clamp01(energy); // Keep energy between 0 and 1
    }

    public void RestoreEnergy(float amount)
    {   
        // Add amount and keep energy between 0 and 1
        energy = Mathf.Clamp01(energy + amount); 
    }

    // Reads the current situation into GOAP facts in a world state
    private WorldState BuildWorldState()
    {
        List<Moss> mosses = entityManager.GetAll<Moss>();
        List<Rifle> rifles = entityManager.GetAll<Rifle>();

        return new WorldState()
            .Set(Fact.WolvesNearby, CountNearbyWolves() > 0)
            .Set(Fact.LowEnergy, energy < lowEnergyThreshold)
            .Set(Fact.MossAvailable, mosses.Count > 0)
            .Set(Fact.AtMoss, IsTouchingAny(mosses))
            .Set(Fact.RifleAvailable, rifles.Count > 0)
            .Set(Fact.HasRifle, riflesCarried > 0)
            .Set(Fact.WolfVisible, wolfManager.Wolves.Count > 0)  // temporary
            .Set(Fact.Idling, false); // never already idling, so Idle gets planned
    }

    // Choose most urgent goal. Safety first, then energy, otherwise idle
    private WorldState ChooseGoal(WorldState state)
    {
        if (state.Get(Fact.WolvesNearby))
        {
            return new WorldState().Set(Fact.WolvesNearby, false);
        }
        if (state.Get(Fact.LowEnergy))
        {
            return new WorldState().Set(Fact.LowEnergy, false);
        }
        return new WorldState().Set(Fact.Idling, true);
    }

    private void TemporaryWander()
    {
        // If path has been calculated, check if agent has arrived and set a new destination
        bool arrived = !agent.pathPending && agent.remainingDistance < arrivalDistance;
        if (arrived)
        {
            idleTimer -= Time.deltaTime;
            if (idleTimer <= 0f)
            {
                agent.SetDestination(playArea.GetRandomPoint(Radius));
                idleTimer = idleTime;
            }
        }
    }
}