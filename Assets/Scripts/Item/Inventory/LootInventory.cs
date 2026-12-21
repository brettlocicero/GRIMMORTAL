using System;
using UnityEngine;

public class LootInventory : MonoBehaviour
{
    [SerializeField] int slotCount = 20;

    ItemStack[] slots;

    public event Action OnChanged;
    public int SlotCount => slotCount;

    void Awake()
    {
        slots = new ItemStack[slotCount];
    }

    public ItemStack Get(int index)
    {
        return slots[index];
    }

    public int Add(ItemSO item, int amount = 1)
    {
        for (int i = 0; i < slots.Length && amount > 0; i++)
        {
            bool canStack = slots[i].Item == item || slots[i].Item == null;
            int moved = canStack ? Mathf.Min(item.maxStack - slots[i].Count, amount) : 0;

            if (moved > 0)
            {
                slots[i] = new ItemStack { Item = item, Count = slots[i].Count + moved };
                amount -= moved;
            }
        }

        OnChanged?.Invoke();
        return amount;
    }

    public void Move(int from, int to)
    {
        if (slots[from].Item != null)
        {
            (slots[from], slots[to]) = (slots[to], slots[from]);
            OnChanged?.Invoke();
        }
    }
}