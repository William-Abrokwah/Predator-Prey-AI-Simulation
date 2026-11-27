using UnityEngine;

public abstract class GoapAction : MonoBehaviour
{
    [Tooltip("Planner cost of this action")]
    [SerializeField] private float cost = 1f;

    // Facts that must be true to use this action, and facts the action makes true or false
    public WorldState Preconditions { get; } = new WorldState();
    public WorldState Postconditions { get; } = new WorldState();

    public float Cost => cost;
    
    protected virtual void Awake()
    {
        DefineConditions();
    }

    // Defines each action's preconditions and postconditions
    protected abstract void DefineConditions();
}
