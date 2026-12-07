using DG.Tweening;
using TMPro;
using UnityEngine;

public class PlayerCurrency : MonoBehaviour
{
    [SerializeField] int currency = 0;

    [Header("References")]
    [SerializeField] TextMeshProUGUI currencyText;
    [SerializeField] TextMeshProUGUI gainText;

    [Header("Gain Popup")]
    [SerializeField] float fadeInTime = 0.1f;
    [SerializeField] float holdTime = 0.6f;
    [SerializeField] float fadeOutTime = 0.4f;

    int recentGain;
    Sequence gainSequence;

    void Start()
    {
        UpdateCurrencyUI();
        gainText.alpha = 0f;
    }

    public void AddCurrency(int amount)
    {
        currency += amount;
        recentGain += amount;

        UpdateCurrencyUI();
        PlayGainAnimation();
    }

    public bool TrySpend(int amount)
    {
        bool canAfford = currency >= amount;

        if (canAfford)
        {
            currency -= amount;
            UpdateCurrencyUI();
        }

        return canAfford;
    }

    void UpdateCurrencyUI()
    {
        currencyText.SetText("{0}", currency);
    }

    void PlayGainAnimation()
    {
        gainText.SetText("+{0}", recentGain);

        gainSequence?.Kill();
        gainSequence = DOTween.Sequence();

        gainSequence.Append(gainText.DOFade(1f, fadeInTime));
        gainSequence.AppendInterval(holdTime);
        gainSequence.Append(gainText.DOFade(0f, fadeOutTime));
        gainSequence.OnComplete(() => recentGain = 0);
    }
}