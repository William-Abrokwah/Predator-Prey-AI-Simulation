using UnityEngine;

public class Wolf : Entity
{
    [SerializeField] private float maxSpeed = 5f;
    [SerializeField] private float maxSteeringForce = 5f;

    private Vector3 velocity;
    public Vector3 Velocity => velocity;

    private void Start()
    {
        // Giving the wolf a starting velocity in a random direction
        Vector2 randomDirection2D = Random.insideUnitCircle.normalized;
        velocity = maxSpeed * (new Vector3(randomDirection2D.x, 0f, randomDirection2D.y));
    }

    private void Update()
    {
        // Get steering force needed to move toward the origin
        Vector3 steeringForce = Steering.Seek(transform.position, Vector3.zero, velocity, maxSpeed);

        // Limit steering force's magnitude by maxSteeringForce
        steeringForce = Vector3.ClampMagnitude(steeringForce, maxSteeringForce);

        // Apply steering force over time to velocity
        velocity += steeringForce * Time.deltaTime;

        // Limit velocity's magnitude by maxSpeed
        velocity = Vector3.ClampMagnitude(velocity, maxSpeed);

        // Move wolf based on its current velocity
        transform.position += velocity * Time.deltaTime;

        // Rotate to face the direction we're moving
        if (velocity.sqrMagnitude > 0.01f)
        {
            transform.forward = velocity.normalized;
        }
    }
}