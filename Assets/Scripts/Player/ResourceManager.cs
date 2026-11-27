using UnityEngine;

public class ResourceManager : MonoBehaviour
{
    [Tooltip("Points the player starts with.")]
    [SerializeField] private int startingPoints = 0;

    [Tooltip("Points gained per second.")]
    [Min(0.01f)]
    [SerializeField] private float pointsPerSecond = 1f;

    private int points;
    private float timer; // time accumulated towards the next point

    public int Points => points;

    private void Awake()
    {
        points = startingPoints;
    }

    private void Update()
    {
        timer += Time.deltaTime;

        // seconds per point
        float interval = 1f / pointsPerSecond;

        while (timer >= interval)
        {
            points++;
            timer -= interval;
        }
    }

    // Checks if player can afford the cost
    public bool CanAfford(int cost)
    {
        return points >= cost;
    }

    // Spend a given cost if the player can afford it
    public void Spend(int cost)
    {
        if (points < cost)
        {
            Debug.LogError("Tried to spend " + cost + " with only " + points + " points.");
            return;
        }
        points -= cost;
    }
}