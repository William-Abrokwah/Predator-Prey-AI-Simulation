using UnityEngine;

public class Wolf : Entity
{
    [Header("References")]
    [SerializeField] private PlayArea playArea;

    [Header("Movement")]
    [SerializeField] private float maxSpeed = 5f;
    [SerializeField] private float maxSteeringForce = 5f;

    [Header("Wander")]
    [SerializeField] private float wanderRadius = 3f; // Radius of the circle in front of the wolf
    [SerializeField] private float wanderDistance = 2f; // Distance to circle's center
    [SerializeField] private float wanderAngleChangeRate = 60f; // Max angle change rate of the wander angle (radians/s)

    [Header("Boundary Avoidance")]
    [SerializeField] private float wallMargin = 3f; // Distance from a wall at which the wolf starts turning away

    [Header("Behaviour Weights")]
    [SerializeField] private float wanderWeight = 1f; // Effect of wander behaviour on movement
    [SerializeField] private float boundaryAvoidanceWeight = 3f; // Effect of boundary avoidance on movement

    // Current angle determining the wander target's position on the circle
    private float wanderAngle; // (radians)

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
        // Combine weighted steering forces from wander and boundary avoidance
        Vector3 steeringForce = Wander() * wanderWeight + BoundaryAvoidance() * boundaryAvoidanceWeight;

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

    // Seek a target that drifts around a circle in front of the wolf
    private Vector3 Wander()
    {
        // Randomly adjust the wander angle over time
        wanderAngle += Random.Range(-wanderAngleChangeRate, wanderAngleChangeRate) * Time.deltaTime;

        // The wolf's current movement direction
        Vector3 currentDirection = velocity.normalized;

        // The center of the circle, wanderDistance ahead of the wolf
        Vector3 circleCenter = transform.position + currentDirection * wanderDistance;

        // The offset from the circle's center to the wander target.
        Vector3 wanderTargetOffset = new Vector3(Mathf.Cos(wanderAngle), 0f, Mathf.Sin(wanderAngle)) * wanderRadius;

        // The wander target's position
        Vector3 wanderTarget = circleCenter + wanderTargetOffset;

        // Debug visual
        Debug.DrawLine(transform.position, wanderTarget, Color.red);

        // Seeking force needed to move towards the position
        Vector3 steeringForce = Steering.Seek(transform.position, wanderTarget, velocity, maxSpeed);
        return steeringForce;
    }

    // Steer away from the play area boundaries to keep the wolf within bounds
    private Vector3 BoundaryAvoidance()
    {
        Bounds bounds = playArea.Bounds;
        Vector3 position = transform.position;

        // Direction pointing away from any edge we're too close to
        Vector3 direction = Vector3.zero;

        // Left and right edges
        if (position.x < bounds.min.x + wallMargin)
        {
            direction.x = 1f; // Too close to left, move right
        } 
        else if (position.x > bounds.max.x - wallMargin)
        {
            direction.x = -1f; // Too close to right, move left
        }

        // Top and bottom edges
        if (position.z > bounds.max.z - wallMargin)
        {
            direction.z = -1f; // Too close to top, move down
        } 
        else if (position.z < bounds.min.z + wallMargin)
        {
            direction.z = 1f; // Too close to bottom, move up
        }

        // If not near any edge, no force
        if (direction == Vector3.zero)
        {
            return Vector3.zero;
        }

        // Desired velocity away from edges
        Vector3 desiredVelocity = direction.normalized * maxSpeed;

        // Steering force needed to reach desired velocity
        Vector3 steeringForce = desiredVelocity - velocity;
        return steeringForce;
    }
}