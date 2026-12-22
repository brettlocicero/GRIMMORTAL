using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventorySlotUI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] Image icon;
    [SerializeField] TMP_Text countText;

    LootInventory inventory;
    InfoPanelUI infoPanel;
    Canvas canvas;
    int index;

    public void Init(LootInventory inventory, InfoPanelUI infoPanel, int index)
    {
        this.inventory = inventory;
        this.infoPanel = infoPanel;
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

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!eventData.dragging)
            ShowInfo();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        infoPanel.Hide();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        infoPanel.Hide();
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
        {
            inventory.Move(source.index, index);
            ShowInfo();
        }
    }

    void ShowInfo()
    {
        ItemSO item = inventory.Get(index).Item;

        if (item)
            infoPanel.Show(item);
    }
}