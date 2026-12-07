using UnityEngine;

public abstract class RingSO : ScriptableObject
{
    [SerializeField] string ringName;
    [SerializeField, TextArea] string description;
    [SerializeField] Sprite icon;
    [SerializeField] AttackEvent trigger;

    public string RingName => ringName;
    public string Description => description;
    public Sprite Icon => icon;
    public AttackEvent Trigger => trigger;

    public abstract void Apply(WeaponContext context, int stacks);
}