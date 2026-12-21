using System.Collections.Generic;
using UnityEngine;

public class RingInventory : MonoBehaviour
{
    [SerializeField] RingSO[] startingRings;

    Dictionary<RingSO, int> rings = new();

    void Start()
    {
        foreach (RingSO ring in startingRings)
            Add(ring);
    }

    public void Add(RingSO ring)
    {
        rings.TryGetValue(ring, out int stacks);
        rings[ring] = stacks + 1;
    }

    public void Trigger(AttackEvent trigger, WeaponContext context)
    {
        foreach (var (ring, stacks) in rings)
        {
            if (ring.Trigger == trigger)
                ring.Apply(context, stacks);
        }
    }
}