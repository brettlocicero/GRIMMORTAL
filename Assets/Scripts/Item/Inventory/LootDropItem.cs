using UnityEngine;

public class LootDropItem : MonoBehaviour, IInteractable
{
    public string Prompt => $"Pick up {item.itemName}";

    [SerializeField] ItemSO item;
    [SerializeField] int amount = 1;

    LootInventory inventory;

    void Start()
    {
        inventory = FindAnyObjectByType<LootInventory>();
    }

    public void Init(ItemSO item)
    {
        this.item = item;
    }

    public void Interact()
    {
        amount = inventory.Add(item, amount);

        if (amount <= 0)
            Destroy(gameObject);
    }
}