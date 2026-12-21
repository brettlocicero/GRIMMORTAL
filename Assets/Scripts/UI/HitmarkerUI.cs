using DG.Tweening;
using UnityEngine;

[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
public class HitmarkerUI : MonoBehaviour
{
    public static HitmarkerUI Instance;

    [SerializeField] CanvasGroup canvasGroup;
    [SerializeField] float fadeDuration = 0.3f;

    void Awake()
    {
        Instance = this;
        canvasGroup.alpha = 0f;
    }

    public void TriggerHitmarker()
    {
        canvasGroup.DOKill();
        canvasGroup.alpha = 1f;
        canvasGroup.DOFade(0f, fadeDuration);
    }
}