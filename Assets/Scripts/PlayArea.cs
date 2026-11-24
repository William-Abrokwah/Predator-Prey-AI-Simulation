using UnityEngine;

public class PlayArea : MonoBehaviour
{
    // To keep spawned objects at least this far from the edges of the area
    [SerializeField] private float edgeMargin = 2f;

    // World-space bounds of the ground
    private Bounds bounds;
    public Bounds Bounds => bounds;

    private void Awake()
    {
        bounds = GetComponent<Renderer>().bounds;
    }

    // Gives a random point within play area boundaries
    public Vector3 GetRandomPoint(float radius)
    {
        float boundaryOffset = edgeMargin + radius;
        float x = Random.Range(bounds.min.x + boundaryOffset, bounds.max.x - boundaryOffset);
        float z = Random.Range(bounds.min.z + boundaryOffset, bounds.max.z - boundaryOffset);
        return new Vector3(x, 0f, z);
    }
}
