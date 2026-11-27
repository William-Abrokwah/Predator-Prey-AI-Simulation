using UnityEngine;
using System.Collections.Generic;

public abstract class Entity : MonoBehaviour
{
    [SerializeField] private float radius = 1f;
    public float Radius => radius;

    // True if this entity's circle touches the other's circle, allowing an extra gap
    public bool IsTouching(Entity other, float extraReach = 0f)
    {
        float distance = Vector3.Distance(transform.position, other.transform.position);
        return distance < Radius + other.Radius + extraReach;
    }

    // True if this entity touches any of the given entities
    public bool IsTouchingAny<T>(IReadOnlyList<T> others, float extraReach = 0f) where T : Entity
    {
        foreach (T other in others)
        {
            if (IsTouching(other, extraReach))
            {
                return true;
            }
        }
        return false;
    }
}
