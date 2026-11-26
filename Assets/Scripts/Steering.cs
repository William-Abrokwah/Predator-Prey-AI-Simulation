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

        // Desired velocity away the threat's position
        Vector3 desiredVelocity = awayFromThreat.normalized * maxSpeed;

        // Steering force needed to reach desired velocity
        Vector3 steeringForce = desiredVelocity - velocity;
        return steeringForce;
    }
}
