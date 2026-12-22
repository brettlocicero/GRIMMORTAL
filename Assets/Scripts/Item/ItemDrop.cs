using UnityEngine;

[System.Serializable]
public struct ItemDrop
{
    public ItemSO item;
    [Range(0f, 1f)] public float chance;

    public readonly bool RollDrop()
    {
        return Random.value <= chance;
    }
}
