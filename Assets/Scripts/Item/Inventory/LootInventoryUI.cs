using UnityEngine;

public class LootInventoryUI : MonoBehaviour
{
    [SerializeField] LootInventory inventory;
    [SerializeField] InventorySlotUI slotPrefab;
    [SerializeField] Transform uiRoot;
    [SerializeField] InfoPanelUI infoPanel;

    [Header("Toggle")]
    [SerializeField] CanvasGroup rootInventoryUI;
    [SerializeField] PlayerController player;

    InventorySlotUI[] slots;
    bool isOpen;

    void Start()
    {
        slots = new InventorySlotUI[inventory.SlotCount];

        for (int i = 0; i < slots.Length; i++)
        {
            slots[i] = Instantiate(slotPrefab, uiRoot);
            slots[i].Init(inventory, infoPanel, i);
        }

        inventory.OnChanged += Refresh;
        Refresh();
        SetOpen(false);
    }

    void OnDestroy()
    {
        inventory.OnChanged -= Refresh;
    }

    void Update()
    {
        if (InputManager.Actions.Player.Inventory.WasPressedThisFrame())
            SetOpen(!isOpen);
    }

    void SetOpen(bool open)
    {
        isOpen = open;

        rootInventoryUI.alpha = open ? 1f : 0f;
        rootInventoryUI.interactable = open;
        rootInventoryUI.blocksRaycasts = open;

        player.SensitivityLocked = open;

        if (open)
        {
            CursorManager.UnlockCursor();
        }

        else
        {
            infoPanel.Hide();
            CursorManager.LockCursor();
        }
    }

    void Refresh()
    {
        foreach (InventorySlotUI slot in slots)
            slot.Refresh();
    }
}