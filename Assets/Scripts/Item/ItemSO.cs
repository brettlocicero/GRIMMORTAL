using UnityEngine;

[CreateAssetMenu(fileName = "ItemSO", menuName = "Scriptable Objects/Items/ItemSO")]
public class ItemSO : ScriptableObject
{
    public string itemName;
    [TextArea] public string description;
    public Sprite icon;
    public int maxStack = 1;

    public virtual string GetStats()
    {
        return maxStack > 1 ? $"Max Stack: {maxStack}" : "";
    }
}