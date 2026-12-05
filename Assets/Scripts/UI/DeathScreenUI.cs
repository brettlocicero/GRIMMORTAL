using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class DeathScreenUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] CanvasGroup canvasGroup;
    [SerializeField] PlayerController player;
    [SerializeField] Transform hubSpawn;

    [Header("Stats")]
    [SerializeField] TMP_Text killsText;
    [SerializeField] TMP_Text soulsText;
    [SerializeField] TMP_Text damageDealtText;
    [SerializeField] TMP_Text timeText;

    [Header("Animation")]
    [SerializeField] float fadeDuration = 1f;
    [SerializeField] float countDuration = 1.5f;

    void OnEnable()
    {
        PlayerState.OnPlayerDied += Show;
    }

    void OnDisable()
    {
        PlayerState.OnPlayerDied -= Show;
    }

    void Show()
    {
        RunStats stats = RunStats.Instance;

        player.MovementLocked = true;
        player.SensitivityLocked = true;
        CursorManager.UnlockCursor();
        Time.timeScale = 0f;

        timeText.text = TimeSpan.FromSeconds(stats.TimeAlive).ToString(@"mm\:ss");

        SetInteractable(true);
        canvasGroup.DOFade(1f, fadeDuration).SetUpdate(true);
        DOVirtual.Float(0f, 1f, countDuration, t => CountUp(stats, t)).SetUpdate(true);
    }

    void CountUp(RunStats stats, float t)
    {
        killsText.SetText("{0}", Mathf.RoundToInt(stats.Kills * t));
        soulsText.SetText("{0}", Mathf.RoundToInt(stats.Souls * t));
        damageDealtText.SetText("{0}", Mathf.RoundToInt(stats.DamageDealt * t));
    }

    // Hook this to the button's OnClick
    public void ReturnToHub()
    {
        canvasGroup.DOKill();
        canvasGroup.alpha = 0f;
        SetInteractable(false);

        Time.timeScale = 1f;
        player.MovementLocked = false;
        player.SensitivityLocked = false;
        CursorManager.LockCursor();

        PlayerState.Instance.ResetHealth();
        RegionGenerator.Instance.ReturnToHub();
        player.Teleport(hubSpawn.position, hubSpawn.rotation);
    }

    void SetInteractable(bool value)
    {
        canvasGroup.interactable = value;
        canvasGroup.blocksRaycasts = value;
    }
}