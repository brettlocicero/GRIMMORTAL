using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventorySlotUI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
{
    [SerializeField] Image icon;
    [SerializeField] TMP_Text countText;

    LootInventory inventory;
    Canvas canvas;
    int index;

    public void Init(LootInventory inventory, int index)
    {
        this.inventory = inventory;
        this.index = index;
        canvas = GetComponentInParent<Canvas>();
    }

    public void Refresh()
    {
        ItemStack stack = inventory.Get(index);

        icon.enabled = stack.Item != null;
        icon.sprite = stack.Item ? stack.Item.icon : null;
        countText.text = stack.Count > 1 ? stack.Count.ToString() : "";
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        icon.raycastTarget = false;
        icon.transform.SetParent(canvas.transform);
    }

    public void OnDrag(PointerEventData eventData)
    {
        icon.transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        icon.raycastTarget = true;
        icon.transform.SetParent(transform);
        icon.rectTransform.anchoredPosition = Vector2.zero;
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag.TryGetComponent(out InventorySlotUI source))
            inventory.Move(source.index, index);
    }
}