using UnityEngine;
using System.Collections.Generic;

public class EntityManager : MonoBehaviour
{   
    [SerializeField] private PlayArea playArea;
    [SerializeField] private float spacing = 2f;
    [SerializeField] private int maxPlacementAttempts = 100;

    private readonly List<Entity> entities = new List<Entity>();
    public IReadOnlyList<Entity> Entities => entities;

    // Generic function that accepts any entity prefab
    public T TrySpawn<T>(T prefab, Transform parent) where T : Entity
    {
        Vector3? position = FindFreePosition(prefab.Radius);

        // Returns null if no position was found
        if (!position.HasValue)
        {
            return null;
        }

        // Spawn entity and add to list
        T entity = Instantiate(prefab, position.Value, Quaternion.identity, parent);
        entities.Add(entity);
        return entity;
    }

    // Removes an entity from the tracking list
    public void Unregister(Entity entity)
    {
        entities.Remove(entity);
    }

    private Vector3? FindFreePosition(float radius)
    {
        for (int attempt = 0; attempt < maxPlacementAttempts; attempt++)
        {
            // Gets a random position in the play area
            Vector3 position = playArea.GetRandomPoint(radius);

            // Check if the position is free
            if (IsPositionFree(position, radius))
            {
                return position;
            }
        }
        return null;
    }

    // Checks if entity's position would overlap with any other existing entity
    private bool IsPositionFree(Vector3 position, float radius) 
    {
        foreach (Entity entity in entities) 
        {
            // Determining the distance between the position and an existing entity's position
            float distance = Vector3.Distance(position, entity.transform.position);

            // Calculating minimum distance we want the spawned entity to have from other entities
            float minDistance = radius + entity.Radius + spacing;

            // If distance between positions is less than the minimum distance. Not a valid position.
            if (distance < minDistance) 
            {
                return false;
            }
        }

        // Position is free
        return true;
    }

    // Returns every tracked entity of type T
    public List<T> GetAll<T>() where T : Entity
    {
        List<T> result = new List<T>();
        foreach (Entity entity in entities)
        {
            if (entity is T match)
            {
                result.Add(match);
            }
        }
        return result;
    }

    // Returns the entity of type T closest to the position, or null if there are none
    public T FindNearest<T>(Vector3 position) where T : Entity
    {
        T nearest = null;
        float nearestDistance = float.MaxValue;
        foreach (T candidate in GetAll<T>())
        {
            float distance = Vector3.Distance(position, candidate.transform.position);
            if (distance < nearestDistance)
            {
                nearest = candidate;
                nearestDistance = distance;
            }
        }
        return nearest;
    }

    // Removes an entity from the world entirely
    public void Consume(Entity entity)
    {
        Unregister(entity);
        Destroy(entity.gameObject);
    }
}
