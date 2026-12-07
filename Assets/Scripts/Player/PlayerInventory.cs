using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [SerializeField] RingSO[] startingSigils;

    Dictionary<RingSO, int> sigils = new();

    void Awake()
    {
        foreach (RingSO sigil in startingSigils)
            Add(sigil);
    }

    public void Add(RingSO sigil)
    {
        sigils.TryGetValue(sigil, out int stacks);
        sigils[sigil] = stacks + 1;
    }

    public void Trigger(AttackEvent trigger, WeaponContext context)
    {
        foreach (var (sigil, stacks) in sigils)
        {
            if (sigil.Trigger == trigger)
                sigil.Apply(context, stacks);
        }
    }
}