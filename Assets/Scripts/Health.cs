using System;
using UnityEngine;

public sealed class Health : MonoBehaviour
{
    [SerializeField, Min(1)] private int baseMaxHealth = 100;

    public int Current { get; private set; }
    public int Maximum { get; private set; }
    public bool IsAlive => Current > 0;

    public event Action Changed;

    private void Awake()
    {
        Maximum = Mathf.Max(1, baseMaxHealth);
        Current = Maximum;
    }

    public bool TakeDamage(int amount)
    {
        if (!IsAlive || amount <= 0)
        {
            return false;
        }

        Current = Mathf.Max(0, Current - amount);
        Changed?.Invoke();
        return true;
    }

    public bool TryHeal(int amount)
    {
        if (!IsAlive || amount <= 0 || Current >= Maximum)
        {
            return false;
        }

        Current += Mathf.Min(amount, Maximum - Current);
        Changed?.Invoke();
        return true;
    }

    public void SetEquipmentMaxHealthBonus(int bonus)
    {
        int newMaximum = Mathf.Max(1, baseMaxHealth + bonus);
        if (Maximum == newMaximum)
        {
            return;
        }

        Maximum = newMaximum;
        Current = Mathf.Min(Current, Maximum);
        Changed?.Invoke();
    }
}
