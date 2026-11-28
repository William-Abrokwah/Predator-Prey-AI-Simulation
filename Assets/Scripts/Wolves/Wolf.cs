using UnityEngine;
using System.Collections.Generic;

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
    [SerializeField] private float wanderAngleChangeRate = 20f; // Max angle change rate of the wander angle (radians/s)
    [SerializeField] private float wanderWeight = 1f; // Effect of wander behaviour on movement

    [Header("Avoidance")]
    [SerializeField] private float wallMargin = 3f; // Distance from a wall at which the wolf starts turning away
    [SerializeField] private float treeAvoidRange = 2f; // Distance from a tree at which the wolf starts turning away
    [SerializeField] private float wolfAvoidRange = 1.5f; // Distance from another wolf at which the wolf starts turning away
    [SerializeField] private float boundaryAvoidanceWeight = 4f; // Effect of boundary avoidance on movement
    [SerializeField] private float treeAvoidanceWeight = 4f; // Effect of tree avoidance on movement
    [SerializeField] private float wolfAvoidanceWeight = 2f; // Effect of wolf avoidance on movement

    [Header("Wolf Pack")]
    [SerializeField] private float wolfCohesionWeight = 2f; // Effect of wolf cohesion on movement
    [SerializeField] private float wolfAlignmentWeight = 2f; // Effect of wolf velocity alignment on movement

    [Header("Hunting")]
    [SerializeField] private float safeDistanceBuffer = 1f; // Wolf only moves closer or backs off when more than this far from the safe distance
    [SerializeField] private float followWeight = 2.5f; // Effect of following prey on movement
    [SerializeField] private float surroundWeight = 2f; // Effect of surrounding prey on movement
    [SerializeField] private float attackWeight = 3f;   // Effect of attacking the prey on movement
    [SerializeField] private float surroundSlowingRadius = 3f; // Wolf starts slowing down this close to the surround position

    [Header("Scatter")]
    [SerializeField] private float scatterDuration = 3f;  // seconds spent fleeing after a gunshot
    [SerializeField] private float scatterWeight = 4f;  // effect of fleeing the gunshot on movement

    [Header("Debug")]
    [SerializeField] private float debugForceScale = 1f;   // scales the drawn force lines

    private float scatterTimer;  // time left scattering (0 = not scattering)
    private Vector3 scatterFrom;  // where the gunshot came from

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
        Vector3 wanderForce = Vector3.zero;
        Vector3 followForce = Vector3.zero;
        Vector3 surroundForce = Vector3.zero;
        Vector3 wolfCohesionForce = Vector3.zero;
        Vector3 wolfAlignmentForce = Vector3.zero;
        Vector3 attackForce = Vector3.zero;
        Vector3 scatterForce = Vector3.zero;

        if (scatterTimer > 0f)
        {
            // Flee the gunshot instead of hunting or following the pack
            scatterTimer -= Time.deltaTime;
            scatterForce = Steering.Flee(transform.position, scatterFrom, velocity, maxSpeed) * scatterWeight;
        }
        else if (wolfManager.State == WolfManager.HuntState.Attacking)
        {
            attackForce = AttackPrey(Color.red) * attackWeight;
        }
        else if (wolfManager.State == WolfManager.HuntState.Surrounding)
        {
            surroundForce = SurroundPrey(Color.white) * surroundWeight;
        }
        else
        {
            wolfCohesionForce = WolfPackCohesion(Color.cyan) * wolfCohesionWeight;
            wolfAlignmentForce = WolfPackAlignment(Color.magenta) * wolfAlignmentWeight;

            if (wolfManager.State == WolfManager.HuntState.Roaming)
            {
                wanderForce = Wander(Color.red) * wanderWeight;
            }
            else if (wolfManager.State == WolfManager.HuntState.Following)
            {
                followForce = FollowPrey(Color.white) * followWeight;
            }
        }

        Vector3 boundaryForce = BoundaryAvoidance(Color.yellow) * boundaryAvoidanceWeight;
        Vector3 treeForce = EntityAvoidance(treeManager.Trees, treeAvoidRange, Color.green) * treeAvoidanceWeight;
        Vector3 wolfForce = EntityAvoidance(wolfManager.Wolves, wolfAvoidRange, Color.blue) * wolfAvoidanceWeight;

        // Combine the weighted steering forces and limit its magnitude by maxSteeringForce
        Vector3 steeringForce = 
            wanderForce + boundaryForce + treeForce + wolfForce + wolfCohesionForce 
            + wolfAlignmentForce + followForce + surroundForce + attackForce + scatterForce;

        steeringForce = Vector3.ClampMagnitude(steeringForce, maxSteeringForce);

        // Apply steering force over time to velocity
        velocity += steeringForce * Time.deltaTime;

        // Limit velocity's magnitude by maxSpeed
        velocity = Vector3.ClampMagnitude(velocity, maxSpeed);

        // Move wolf based on its current velocity
        transform.position += velocity * Time.deltaTime;

        // Rotate to face the direction we're moving
        if (velocity.magnitude > 0.01f)
        {
            transform.forward = velocity.normalized;
        }
    }

    // Seek a target that drifts around a circle in front of the wolf
    private Vector3 Wander(Color debugColour)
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
        Debug.DrawLine(transform.position, wanderTarget, debugColour);

        // Seeking force needed to move towards the position
        Vector3 steeringForce = Steering.Seek(transform.position, wanderTarget, velocity, maxSpeed);
        return steeringForce;
    }

    // Steer away from the play area boundaries to keep the wolf within bounds
    private Vector3 BoundaryAvoidance(Color debugColour)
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
        Debug.DrawRay(transform.position, steeringForce * debugForceScale, debugColour);

        return steeringForce;
    }

    // Steer away from nearby entities with closer entities pushing harder
    // Returns zero if no entity is within avoidRange
    private Vector3 EntityAvoidance(IReadOnlyList<Entity> entities, float avoidRange, Color debugColour)
    {
        Vector3 avoidanceDirection = Vector3.zero;

        foreach (Entity entity in entities)
        {
            // Skip itself if in list
            if (entity == this)
            {
                continue;
            }

            // Direction pointing from the other entity to this wolf
            Vector3 awayFromEntity = transform.position - entity.transform.position;
            awayFromEntity.y = 0f;
            
            // Distance between the two center positions
            float centerDistance = awayFromEntity.magnitude;

            // Gap between the two circle edges (0 = touching, negative = overlapping)
            float edgeGap = centerDistance - this.Radius - entity.Radius;

            // Skip entity if far enough away
            if (edgeGap > avoidRange)
            {
                continue;
            }

            // 1 when touching the entity and 0 at avoidRange
            float pushStrength = 1f - Mathf.Clamp01(edgeGap / avoidRange);

            // Add this entity's push to the total
            avoidanceDirection += awayFromEntity.normalized * pushStrength;
        }

        // No entity in range, so no avoidance force
        if (avoidanceDirection == Vector3.zero)
        {
            return Vector3.zero;
        }

        // Desired velocity away from entities
        Vector3 desiredVelocity = avoidanceDirection.normalized * maxSpeed;

        // Steering force needed to reach desired velocity
        Vector3 steeringForce = desiredVelocity - velocity;

        // Debug visual
        Debug.DrawRay(transform.position, steeringForce * debugForceScale, debugColour);

        return steeringForce;
    }

    // Steer towards the pack's center when farther than PackRadius from it
    private Vector3 WolfPackCohesion(Color debugColour)
    {
        Vector3 center = wolfManager.GetPackCenter();

        // Direction pointing from the wolf to the pack's center
        Vector3 towardsPackCenter = center - transform.position;
        towardsPackCenter.y = 0f;
        
        // Distance between the wolf and the pack's center
        float distance = towardsPackCenter.magnitude;

        // If within range of pack, no cohesion force
        if (distance < wolfManager.PackRadius)
        {
            return Vector3.zero;
        }

        // Debug visual
        Debug.DrawLine(transform.position, center, debugColour);

        // Seeking force needed to move towards the center of the pack
        Vector3 steeringForce = Steering.Seek(transform.position, center, velocity, maxSpeed);
        return steeringForce;
    }

    // Steer to match the pack's average velocity, so the pack travels together
    private Vector3 WolfPackAlignment(Color debugColour)
    {
        Vector3 averageVelocity = wolfManager.GetPackAverageVelocity();

        // If the pack has no clear direction, alignment does nothing
        if (averageVelocity.magnitude < 0.01f)
        {
            return Vector3.zero;
        }

        Vector3 desiredVelocity = averageVelocity.normalized * maxSpeed;

        // Steering force needed to reach desired velocity
        Vector3 steeringForce = desiredVelocity - velocity;

        // Debug visual
        Debug.DrawRay(transform.position, steeringForce * debugForceScale, debugColour);

        return steeringForce;
    }

    // Steer to follow prey from a safe distance
    private Vector3 FollowPrey(Color debugColour)
    {
        Vector3 preyPosition = wolfManager.Target.transform.position;
        float distance = Vector3.Distance(transform.position, preyPosition);

        float safeDistance = wolfManager.GetSafeDistance();

        // Approach if too far, and back off if too close. If neither, no force.
        Vector3 steeringForce = Vector3.zero;
        if (distance > safeDistance + safeDistanceBuffer)
        {
            steeringForce = Steering.Seek(transform.position, preyPosition, velocity, maxSpeed);
        }
        else if (distance < safeDistance - safeDistanceBuffer)
        {
            steeringForce = Steering.Flee(transform.position, preyPosition, velocity, maxSpeed);
        }

        Debug.DrawRay(transform.position, steeringForce * debugForceScale, debugColour);
        return steeringForce;
    }

    // Steer towards this wolf's spot on the ring around prey
    private Vector3 SurroundPrey(Color debugColour)
    {
        Vector3 surroundPosition = wolfManager.GetSurroundPosition(this);
        Debug.DrawLine(transform.position, surroundPosition, debugColour);
        return Steering.Arrive(transform.position, surroundPosition, velocity, maxSpeed, surroundSlowingRadius);
    }

    // Charge straight at the prey
    private Vector3 AttackPrey(Color debugColour)
    {
        Vector3 preyPosition = wolfManager.Target.transform.position;
        Debug.DrawLine(transform.position, preyPosition, debugColour);
        return Steering.Seek(transform.position, preyPosition, velocity, maxSpeed);
    }

    // Called by WolfManager when this wolf hears a gunshot
    public void Scatter(Vector3 shotPosition)
    {
        scatterFrom = shotPosition;
        scatterTimer = scatterDuration;
    }
}