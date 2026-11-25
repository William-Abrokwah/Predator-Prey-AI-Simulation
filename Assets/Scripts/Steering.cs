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

        // Steering force to reach desired velocity
        Vector3 steeringForce = desiredVelocity - velocity;

        return steeringForce;
    }
}
