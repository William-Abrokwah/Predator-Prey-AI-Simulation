using UnityEngine;

public class Wolf : Entity
{
    // References set by Init
    private PlayArea playArea;
    private TreeManager treeManager;
    private WolfManager wolfManager;

    [Header("Movement")]
    [SerializeField] private float maxSpeed = 5f;
    [SerializeField] private float maxSteeringForce = 5f;

    [Header("Wander")]
    [SerializeField] private float wanderRadius = 3f; // Radius of the circle in front of the wolf
    [SerializeField] private float wanderDistance = 2f; // Distance to circle's center
    [SerializeField] private float wanderAngleChangeRate = 60f; // Max angle change rate of the wander angle (radians/s)

    [Header("Avoidance")]
    [SerializeField] private float wallMargin = 3f; // Distance from a wall at which the wolf starts turning away
    [SerializeField] private float treeAvoidRange = 2f; // Distance from a tree at which the wolf starts turning away
    [SerializeField] private float wolfAvoidRange = 1.5f; // Distance from another wolf at which the wolf starts turning away

    [Header("Behaviour Weights")]
    [SerializeField] private float wanderWeight = 1f; // Effect of wander behaviour on movement
    [SerializeField] private float boundaryAvoidanceWeight = 3f; // Effect of boundary avoidance on movement
    [SerializeField] private float treeAvoidanceWeight = 2f; // Effect of tree avoidance on movement
    [SerializeField] private float wolfAvoidanceWeight = 2f; // Effect of wolf avoidance on movement

    [Header("Debug")]
    [SerializeField] private float debugForceScale = 1f;   // scales the drawn force lines

    // Current angle determining the wander target's position on the circle
    private float wanderAngle; // (radians)

    private Vector3 velocity;
    public Vector3 Velocity => velocity;

    // Called by WolfManager after spawning
    public void Init(PlayArea playArea, TreeManager treeManager, WolfManager wolfManager)
    {
        this.playArea = playArea;
        this.treeManager = treeManager;
        this.wolfManager = wolfManager;
    }

    private void Start()
    {
        // Giving the wolf a starting velocity in a random direction
        Vector2 randomDirection2D = Random.insideUnitCircle.normalized;
        velocity = maxSpeed * (new Vector3(randomDirection2D.x, 0f, randomDirection2D.y));
    }

    private void Update()
    {
        // Compute each weighted steering force
        Vector3 wanderForce = Wander() * wanderWeight;
        Vector3 boundaryForce = BoundaryAvoidance() * boundaryAvoidanceWeight;
        Vector3 treeForce = TreeAvoidance() * treeAvoidanceWeight;
        Vector3 wolfForce = WolfAvoidance() * wolfAvoidanceWeight;
        
        // Combine the weighted steering forces and limit its magnitude by maxSteeringForce
        Vector3 steeringForce = wanderForce + boundaryForce + treeForce + wolfForce;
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

        // Direction pointing away from any boundary edge we're too close to
        Vector3 awayFromEdge = Vector3.zero;

        // Left and right edges
        if (position.x < bounds.min.x + wallMargin)
        {
            awayFromEdge.x = 1f; // Too close to left, move right
        } 
        else if (position.x > bounds.max.x - wallMargin)
        {
            awayFromEdge.x = -1f; // Too close to right, move left
        }

        // Top and bottom edges
        if (position.z > bounds.max.z - wallMargin)
        {
            awayFromEdge.z = -1f; // Too close to top, move down
        } 
        else if (position.z < bounds.min.z + wallMargin)
        {
            awayFromEdge.z = 1f; // Too close to bottom, move up
        }

        // If not near any edge, no force
        if (awayFromEdge == Vector3.zero)
        {
            return Vector3.zero;
        }

        // Desired velocity away from edges
        Vector3 desiredVelocity = awayFromEdge.normalized * maxSpeed;

        // Steering force needed to reach desired velocity
        Vector3 steeringForce = desiredVelocity - velocity;

        // Debug visual
        Debug.DrawRay(transform.position, steeringForce * debugForceScale, Color.yellow);

        return steeringForce;
    }

    // Steer away from nearby trees with closer trees pushing harder
    // Returns zero if no tree is within treeAvoidRange
    private Vector3 TreeAvoidance()
    {
        Vector3 avoidanceDirection = Vector3.zero;

        foreach (TreeObstacle tree in treeManager.Trees)
        {
            // Direction pointing from the tree to the wolf
            Vector3 awayFromTree = transform.position - tree.transform.position;
            awayFromTree.y = 0f;
            
            // Distance between the two center positions
            float centerDistance = awayFromTree.magnitude;

            // Gap between the two circle edges (0 = touching, negative = overlapping)
            float edgeGap = centerDistance - this.Radius - tree.Radius;

            // Skip tree if far enough away
            if (edgeGap > treeAvoidRange)
            {
                continue;
            }

            // 1 when touching the tree and 0 at treeAvoidRange
            float pushStrength = 1f - Mathf.Clamp01(edgeGap / treeAvoidRange);

            // Add this tree's push to the total
            avoidanceDirection += awayFromTree.normalized * pushStrength;
        }

        // No tree in range, so no avoidance force
        if (avoidanceDirection == Vector3.zero)
        {
            return Vector3.zero;
        }

        // Desired velocity away from trees
        Vector3 desiredVelocity = avoidanceDirection.normalized * maxSpeed;

        // Steering force needed to reach desired velocity
        Vector3 steeringForce = desiredVelocity - velocity;

        // Debug visual
        Debug.DrawRay(transform.position, steeringForce * debugForceScale, Color.green);

        return steeringForce;
    }

    // Steer away from nearby wolves with closer wolves pushing harder
    // Returns zero if no wolf is within wolfAvoidRange
    private Vector3 WolfAvoidance()
    {
        Vector3 avoidanceDirection = Vector3.zero;

        foreach (Wolf wolf in wolfManager.Wolves)
        {
            // Skip itself
            if (wolf == this)
            {
                continue;
            }

            // Direction pointing from the other wolf to this wolf
            Vector3 awayFromWolf = transform.position - wolf.transform.position;
            awayFromWolf.y = 0f;
            
            // Distance between the two center positions
            float centerDistance = awayFromWolf.magnitude;

            // Gap between the two circle edges (0 = touching, negative = overlapping)
            float edgeGap = centerDistance - this.Radius - wolf.Radius;

            // Skip wolf if far enough away
            if (edgeGap > wolfAvoidRange)
            {
                continue;
            }

            // 1 when touching the wolf and 0 at wolfAvoidRange
            float pushStrength = 1f - Mathf.Clamp01(edgeGap / wolfAvoidRange);

            // Add this wolf's push to the total
            avoidanceDirection += awayFromWolf.normalized * pushStrength;
        }

        // No wolf in range, so no avoidance force
        if (avoidanceDirection == Vector3.zero)
        {
            return Vector3.zero;
        }

        // Desired velocity away from wolves
        Vector3 desiredVelocity = avoidanceDirection.normalized * maxSpeed;

        // Steering force needed to reach desired velocity
        Vector3 steeringForce = desiredVelocity - velocity;

        // Debug visual
        Debug.DrawRay(transform.position, steeringForce * debugForceScale, Color.blue);

        return steeringForce;
    }
}