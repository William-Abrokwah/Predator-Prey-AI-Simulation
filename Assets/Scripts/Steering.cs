using UnityEngine;

public static class Steering
{
    // Steer towards a target position at max speed
    public static Vector3 Seek(Vector3 position, Vector3 target, Vector3 velocity, float maxSpeed)
    {
        // Direction towards the target position
        Vector3 towardsTarget = target - position;
        towardsTarget.y = 0;

        // Desired velocity towards the target position
        Vector3 desiredVelocity = towardsTarget.normalized * maxSpeed;

        // Steering force needed to reach desired velocity
        Vector3 steeringForce = desiredVelocity - velocity;
        return steeringForce;
    }

    // Steer away from a threat's position at max speed
    public static Vector3 Flee(Vector3 position, Vector3 threat, Vector3 velocity, float maxSpeed)
    {
        // Direction away from the threat's position
        Vector3 awayFromThreat = position - threat;
        awayFromThreat.y = 0;

        // Desired velocity away from the threat's position
        Vector3 desiredVelocity = awayFromThreat.normalized * maxSpeed;

        // Steering force needed to reach desired velocity
        Vector3 steeringForce = desiredVelocity - velocity;
        return steeringForce;
    }

    // Like Seek, but slows down within slowingRadius so the agent stops at the target
    public static Vector3 Arrive(Vector3 position, Vector3 target, Vector3 velocity, float maxSpeed, float slowingRadius)
    {
        // Direction towards the target position
        Vector3 towardsTarget = target - position;
        towardsTarget.y = 0;

        float distance = towardsTarget.magnitude;

        // If already at target steer to cancel current velocity
        if (distance < 0.01f)
        {
            return -velocity;
        }

        // Proportionally slower the closer we get when within slowingRadius
        float desiredSpeed = maxSpeed * Mathf.Min(1f, distance / slowingRadius);
        Vector3 desiredVelocity = towardsTarget.normalized *  desiredSpeed;

        // Steering force needed to reach desired velocity
        Vector3 steeringForce = desiredVelocity - velocity;
        return steeringForce;
    }
}
