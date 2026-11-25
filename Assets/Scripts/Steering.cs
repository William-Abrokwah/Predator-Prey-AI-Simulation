using UnityEngine;

public static class Steering
{
    // Steer towards a target position at max speed
    public static Vector3 Seek(Vector3 position, Vector3 target, Vector3 velocity, float maxSpeed)
    {
        // Direction towards the target position
        Vector3 direction = target - position;
        direction.y = 0;

        // Desired velocity towards the target position
        Vector3 desiredVelocity = direction.normalized * maxSpeed;

        // Steering force needed to reach desired velocity
        Vector3 steeringForce = desiredVelocity - velocity;
        return steeringForce;
    }

    // Steer away from a threat's position at max speed
    public static Vector3 Flee(Vector3 position, Vector3 threat, Vector3 velocity, float maxSpeed)
    {
        // Direction away from the threat's position
        Vector3 direction = position - threat;
        direction.y = 0;

        // Desired velocity away the threat's position
        Vector3 desiredVelocity = direction.normalized * maxSpeed;

        // Steering force needed to reach desired velocity
        Vector3 steeringForce = desiredVelocity - velocity;
        return steeringForce;
    }
}
