using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class InfoPanelUI : MonoBehaviour
{
    [SerializeField] CanvasGroup canvasGroup;
    [SerializeField] TMP_Text nameText;
    [SerializeField] TMP_Text descriptionText;
    [SerializeField] TMP_Text statsText;

    void Awake()
    {
        canvasGroup.blocksRaycasts = false;
        Hide();
    }

    void LateUpdate()
    {
        FollowCursor();
    }

    public void Show(ItemSO item)
    {
        nameText.text = item.itemName;
        descriptionText.text = item.description;
        statsText.text = item.GetStats();

        FollowCursor();
        canvasGroup.alpha = 1f;
    }

    public void Hide()
    {
        canvasGroup.alpha = 0f;
    }

    void FollowCursor()
    {
        Vector2 cursor = Mouse.current.position.ReadValue();
        RectTransform rect = (RectTransform)transform;

        // Opens toward the screen center, with a small gap from the cursor
        rect.pivot = new Vector2(cursor.x > Screen.width / 2f ? 1.05f : -0.05f, cursor.y > Screen.height / 2f ? 1.05f : -0.05f);
        rect.position = cursor;
    }
}