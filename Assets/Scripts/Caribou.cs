using UnityEngine;
using UnityEngine.AI;

public class Caribou : Entity
{
    // References set by Init
    private WolfManager wolfManager;
    private PlayArea playArea;

    [Header("Energy")]
    [SerializeField] private float threatRadius = 8f;
    [SerializeField] private float energyLossPerWolfPerSecond = 0.02f; 

    [Header("Movement")]
    [SerializeField] private float arrivalDistance = 0.5f; // close enough to count as arrived
    [SerializeField] private float idleTime = 3f; // seconds to stand still after reaching a destination

    private NavMeshAgent agent;
    private float energy = 1f;
    private float idleTimer;   // time left before picking the next destination
    
    public float Energy => energy;
    public bool IsMoving => agent.velocity.magnitude > 0.05f;

    public void Init(WolfManager wolfManager, PlayArea playArea)
    {
        this.wolfManager = wolfManager;
        this.playArea = playArea;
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

    private void DrainEnergy()
    {   
        // Count the # of wolves within threatRadius
        int nearbyWolves = 0;
        foreach (Wolf wolf in wolfManager.Wolves)
        {
            float distance = Vector3.Distance(transform.position, wolf.transform.position);
            if (distance < threatRadius)
            {
                nearbyWolves++;
            }
        }

        // Reduce energy based on # of wolves
        energy -= nearbyWolves * energyLossPerWolfPerSecond * Time.deltaTime;
        energy = Mathf.Clamp01(energy); // Keep energy between 0 and 1
    }

    public void RestoreEnergy(float amount)
    {   
        // Add amount and keep energy between 0 and 1
        energy = Mathf.Clamp01(energy + amount); 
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