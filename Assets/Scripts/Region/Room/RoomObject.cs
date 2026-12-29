using UnityEngine;

public class RoomObject : MonoBehaviour
{
    [SerializeField] Transform[] connectors;
    [SerializeField] BoxCollider bounds;

    public Transform[] Connectors => connectors;

    public bool Fits(Transform spot)
    {
        Vector3 center = spot.position + spot.rotation * bounds.center;
        Vector3 halfExtents = bounds.size * 0.5f - Vector3.one * 0.1f; // lets neighbouring rooms touch

        return !Physics.CheckBox(center, halfExtents, spot.rotation, 1 << bounds.gameObject.layer, QueryTriggerInteraction.Collide);
    }
}