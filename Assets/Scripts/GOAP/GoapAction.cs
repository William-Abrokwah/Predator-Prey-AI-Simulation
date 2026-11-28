using UnityEngine;

// Result of running an action for one frame
public enum ActionStatus { Running, Succeeded, Failed }

public abstract class GoapAction : MonoBehaviour
{
    [Tooltip("Planner cost of this action")]
    [SerializeField] private float cost = 1f;

    // The caribou performing this action
    protected Caribou caribou;

    // Facts that must be true to use this action, and facts the action makes true or false
    public WorldState Preconditions { get; } = new WorldState();
    public WorldState Postconditions { get; } = new WorldState();

    public float Cost => cost;
    
    protected virtual void Awake()
    {
        caribou = GetComponent<Caribou>();
        DefineConditions();
    }

    // Defines each action's preconditions and postconditions
    protected abstract void DefineConditions();

    // Called once when the action starts
    public virtual void Begin() { }

    // Called every frame while the action is active
    // Says whether it's still going, done, or failed
    public abstract ActionStatus Run();

    // Called once when the action stops, finished or interrupted 
    public virtual void End() { }

    // Short name for the on-screen plan
    public string DisplayName => GetType().Name.Replace("Action", "");
}
