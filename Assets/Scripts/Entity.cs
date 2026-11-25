using UnityEngine;

public abstract class Entity : MonoBehaviour
{
    [SerializeField] private float radius = 1f;
    public float Radius => radius;
}
