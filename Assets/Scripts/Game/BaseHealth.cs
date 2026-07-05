using System;
using UnityEngine;

public class BaseHealth : MonoBehaviour
{
    public static BaseHealth Instance { get; private set; }

    public float MaxHealth { get; private set; }
    public float CurrentHealth { get; private set; }

    public event Action<float, float> OnHealthChanged;
    public event Action OnBaseDestroyed;

    private bool destroyed;

    void Awake()
    {
        Instance = this;
    }

    public void Init(float currentHealth, float maxHealth)
    {
        MaxHealth = maxHealth;
        CurrentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);
        destroyed = false;
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }

    public void TakeDamage(float amount)
    {
        if (destroyed) return;

        CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);

        if (CurrentHealth <= 0f)
        {
            destroyed = true;
            OnBaseDestroyed?.Invoke();
        }
    }
}
