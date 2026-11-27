using System.Collections.Generic;
using System;

public class WorldState
{
    private readonly Dictionary<Fact, bool> facts = new Dictionary<Fact, bool>();

    public WorldState() { } // Creates an empty state

    // Creates a copy of another state, so it can be changed without affecting the original
    public WorldState(WorldState other)
    {
        foreach (Fact fact in other.facts.Keys)
        {
            facts[fact] = other.Get(fact);
        }
    }

    // Adds or overwrites a fact, setting it to true or false
    public WorldState Set(Fact fact, bool value)
    {
        facts[fact] = value;
        return this;
    }

    // Returns the value of the fact if in list, and false if not
    public bool Get(Fact fact)
    {
        return facts.GetValueOrDefault(fact);
    }

    // True if every fact in "conditions" has the same value as in this state
    public bool Satisfies(WorldState conditions)
    {
        foreach (Fact fact in conditions.facts.Keys)
        {
            if (Get(fact) != conditions.Get(fact))
            {
                return false;
            }
        }
        return true;
    }

    // Number of facts in "conditions" who have a different value in this state
    public int CountUnsatisfied(WorldState conditions)
    {
        int count = 0;
        foreach (Fact fact in conditions.facts.Keys)
        {
            if (Get(fact) != conditions.Get(fact))
            {
                count++;
            }
        }
        return count;
    }

    // Returns a new state that is a copy of this one with
    // postconditions applied on top
    public WorldState Apply(WorldState postconditions)
    {
        WorldState newState = new WorldState(this);
        foreach (Fact fact in postconditions.facts.Keys)
        {
            newState.Set(fact, postconditions.Get(fact));
        }
        return newState;
    }

    // Two states are equal if every fact has the same value in both
    public override bool Equals(object obj)
    {
        // Same object reference is always equal to itself
        if (ReferenceEquals(this, obj)) 
        {
            return true;
        }

        // obj should be of type WorldState and not null
        if (obj is not WorldState other)
        {
            return false;
        }

        // Compare every possible fact, one by one for both
        foreach (Fact fact in Enum.GetValues(typeof(Fact)))
        {   
            // If any fact value is different, they are not equal
            if (Get(fact) != other.Get(fact))
            {
                return false;
            }
        }

        return true;
    }

    // Equal states list the same true facts 
    // so hashing the text gives the same number
    public override int GetHashCode()
    {
        return ToString().GetHashCode();
    }

    // Lists the true facts in enum order as a string
    public override string ToString()
    {
        List<string> trueFacts = new List<string>();

        foreach (Fact fact in Enum.GetValues(typeof(Fact)))
        {
            if (Get(fact))
            {
                trueFacts.Add(fact.ToString());
            }
        }
        return string.Join(" ", trueFacts);
    }
}