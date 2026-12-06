using System;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class PlayerHealth : MonoBehaviour
{
    [SerializeField, Min(1)] private int maximumHealth = 3;

    public int MaximumHealth => Mathf.Max(1, maximumHealth);
    public int CurrentHealth { get; private set; }
    public bool IsDepleted => CurrentHealth == 0;

    public event Action Depleted;

    private void Awake()
    {
        CurrentHealth = MaximumHealth;
    }

    public void TakeDamage(int amount)
    {
        if (amount <= 0 || IsDepleted)
            return;

        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        if (IsDepleted)
            Depleted?.Invoke();
    }
}
