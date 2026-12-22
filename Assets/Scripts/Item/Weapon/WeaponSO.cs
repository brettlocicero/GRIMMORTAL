using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "WeaponSO", menuName = "Scriptable Objects/Items/WeaponSO")]
public class WeaponSO : ItemSO
{
    [Header("")]
    public Attack[] attacks;

    [Header("Stats")]
    public float range = 3f;
    public float attackRate = 1f;

    [Header("FX")]
    public AudioClip attackSound;
    public AudioClip heavyAttackSound;
    public AudioClip contactSound;
    public Vector2 attackSoundPitchRange;

    public override string GetStats()
    {
        string damage = string.Join(" / ", attacks.Select(attack => attack.damage));

        return $"Damage: {damage}\nRange: {range}\nCooldown: {attackRate}s";
    }
}