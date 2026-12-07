using UnityEngine;

[CreateAssetMenu(fileName = "SwiftHandsRing", menuName = "Scriptable Objects/Rings/SwiftHandsRing")]
public class SwiftHandsRingSO : RingSO
{
    [SerializeField, Range(0f, 0.9f)] float speedBonus = 0.2f;

    public override void Apply(WeaponContext context, int stacks)
    {
        context.Stats.AttackRate *= Mathf.Pow(1f - speedBonus, stacks);
    }
}