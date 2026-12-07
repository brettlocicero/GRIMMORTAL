using UnityEngine;

public class ShrineObject : MonoBehaviour, IInteractable
{
    [SerializeField] int soulCost = 50;

    public void Interact()
    {
        if (PlayerState.Instance.TrySpendCurrency(soulCost))
            ApplyEffect();
    }

    public void ApplyEffect()
    {
        // TODO: shrine effect
    }
}