using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;

public class Caribou : Entity
{   
    // The goals a caribou can pursue, in priority order
    public enum Goal { StaySafe, RestoreEnergy, ArmSelf, Idle }

    // References set by Init / Awake
    private WolfManager wolfManager;
    private PlayArea playArea;
    private EntityManager entityManager;
    private NavMeshAgent agent;

    // Inspector settings
    [Header("Energy")]
    [SerializeField] private float threatRadius = 8f;
    [SerializeField] private float energyLossPerWolfPerSecond = 0.02f; 

    [Header("Movement")]
    [SerializeField] private float arrivalDistance = 0.5f; // close enough to count as arrived

    [Header("Planning")]
    [SerializeField] private float lowEnergyThreshold = 0.5f; // below this energy, the caribou wants to eat

    [Header("Shooting")]
    [SerializeField] private float eyeHeight = 0.5f;   // height of the line-of-sight check above the ground

    // State stuff
    private float energy = 1f;
    private int riflesCarried;  // rifles picked up and not yet fired

    private List<GoapAction> availableActions;  // every action component on this caribou
    private List<GoapAction> currentPlan;  // actions to do, in order (null = no plan)
    private int currentActionIndex;  // which action in the plan is running
    private Goal currentGoal;
    
    // Public read-only access
    public float Energy => energy;
    public bool IsMoving => agent.velocity.magnitude > 0.05f;
    public bool HasArrived => !agent.pathPending && agent.remainingDistance < arrivalDistance;

    public Goal CurrentGoal => currentGoal;
    public IReadOnlyList<GoapAction> CurrentPlan => currentPlan;
    public GoapAction CurrentAction => currentPlan != null ? currentPlan[currentActionIndex] : null;

    public WolfManager WolfManager => wolfManager;
    public PlayArea PlayArea => playArea;
    public EntityManager EntityManager => entityManager;

    public void Init(WolfManager wolfManager, PlayArea playArea, EntityManager entityManager)
    {
        this.wolfManager = wolfManager;
        this.playArea = playArea;
        this.entityManager = entityManager;
    }

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        availableActions = new List<GoapAction>(GetComponents<GoapAction>());
    }

    private void Update()
    {
        DrainEnergy(); // Drains energy when wolves are nearby
        RunPlan();
    }

    // Walk to a point on the NavMesh
    public void MoveTo(Vector3 destination)
    {
        agent.SetDestination(destination);
    }

    // Stop walking and clear the destination
    public void StopMoving()
    {
        agent.ResetPath();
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
            .Set(Fact.WolfVisible, FindVisibleWolf() != null)
            .Set(Fact.Idling, false); // never already idling, so Idle gets planned
    }

    // Choose the most urgent goal. Safety first, then energy, otherwise idle
    private Goal ChooseGoal(WorldState state)
    {
        if (state.Get(Fact.WolvesNearby))
        {
            return Goal.StaySafe;
        }
        if (state.Get(Fact.LowEnergy))
        {
            return Goal.RestoreEnergy;
        }
        if (state.Get(Fact.RifleAvailable) && !state.Get(Fact.HasRifle))
        {
            return Goal.ArmSelf;
        }
        return Goal.Idle;
    }

    // The facts the planner must make true for each goal
    private WorldState GoalConditions(Goal goal)
    {
        switch (goal)
        {
            case Goal.StaySafe:      
                return new WorldState().Set(Fact.WolvesNearby, false);
            case Goal.RestoreEnergy: 
                return new WorldState().Set(Fact.LowEnergy, false);
            case Goal.ArmSelf:
                return new WorldState().Set(Fact.HasRifle, true);
            default:                 
                return new WorldState().Set(Fact.Idling, true);
        }
    }

    // Re-read the world each frame, replan if needed, and then run the current action
    private void RunPlan()
    {
        WorldState state = BuildWorldState();
        Goal goal = ChooseGoal(state);

        // Replan if there's no plan or the most urgent goal changed
        if (currentPlan == null || goal != currentGoal)
        {
            StartNewPlan(state, goal);
        }

        // Stop if no plan was made (no way to reach the goal right now)
        if (currentPlan == null)
        {
            return;
        }
        
        // Get current action to be performed
        GoapAction action = currentPlan[currentActionIndex];

        // If the world changed, drop the plan and replan next frame
        if (!state.Satisfies(action.Preconditions))
        {
            StopPlan();
            return;
        }

        ActionStatus status = action.Run(); // Get action status
        
        if (status == ActionStatus.Succeeded)
        {
            action.End(); // End action if it succeeded

            // If there are still actions left start the next one, 
            // otherwise plan is complete
            currentActionIndex++;
            if (currentActionIndex < currentPlan.Count)
            {
                currentPlan[currentActionIndex].Begin();
            }
            else
            {
                currentPlan = null;
            }
        }
        else if (status == ActionStatus.Failed)
        {
            StopPlan(); // Stop plan if action failed
        }
    }

    // Plans for the goal and starts its first action
    private void StartNewPlan(WorldState state, Goal goal)
    {
        StopPlan(); 
        currentGoal = goal;
        currentPlan = GoapPlanner.FindPlan(availableActions, state, GoalConditions(goal));
        currentActionIndex = 0;

        // If plan exists and has actions, call the first action's Begin() method
        if (currentPlan != null && currentPlan.Count > 0)
        {
            currentPlan[0].Begin();
        }
    }

    // Ends the current action in plan, if any, and drops the plan
    private void StopPlan()
    {   
        // If plan exists and there is still an action at current index
        // call the action's End() method
        if (currentPlan != null && currentActionIndex < currentPlan.Count)
        {
            // Calls the currentAction's End() method
            currentPlan[currentActionIndex].End();
        }
        currentPlan = null;
    }

    // Goal and plan as text, with the active action in [brackets], e.g. "StaySafe: GoToRifle > [ShootWolf]"
    public string DescribePlan()
    {
        if (currentPlan == null)
        {
            return "Goal: " + currentGoal + " | no plan";
        }

        List<string> steps = new List<string>();
        foreach (GoapAction action in currentPlan)
        {
            steps.Add(action.DisplayName);
        }
        return "Goal: " + currentGoal + " | Plan: " + string.Join(", ", steps) + " | Now: " + CurrentAction.DisplayName;
    }

    // Called when walking over a rifle / firing one
    public void PickUpRifle() { riflesCarried++; }
    public void UseRifle() { riflesCarried--; }

    // Returns the nearest wolf with no tree blocking the line of sight (any distance), or null
    public Wolf FindVisibleWolf()
    {
        Wolf nearestVisible = null;
        float nearestDistance = float.MaxValue;
        foreach (Wolf wolf in wolfManager.Wolves)
        {
            float distance = Vector3.Distance(transform.position, wolf.transform.position);
            if (distance < nearestDistance && HasLineOfSight(wolf.transform.position))
            {
                nearestVisible = wolf;
                nearestDistance = distance;
            }
        }
        return nearestVisible;
    }

    // True if no tree lies on the straight line between this caribou and the target
    private bool HasLineOfSight(Vector3 target)
    {
        // Start the visibility check at the caribou's eye height
        Vector3 from = transform.position + Vector3.up * eyeHeight;

        // End the visibility check at the target's eye height
        Vector3 to = target + Vector3.up * eyeHeight;

        // Calculate the direction and distance from the caribou to the target
        Vector3 direction = to - from;

         // Cast a ray toward the target and check every object it hits
        foreach (RaycastHit hit in Physics.RaycastAll(from, direction.normalized, direction.magnitude))
        {
            // If the ray hits a tree, the caribou's view of the target is blocked
            if (hit.collider.GetComponentInParent<TreeObstacle>() != null)
            {
                return false;
            }
        }
        return true;
    }
}