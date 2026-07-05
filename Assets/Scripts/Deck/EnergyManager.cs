using System;
using UnityEngine;

public class EnergyManager : MonoBehaviour
{
    public float maxEnergy = 10f;
    public float regenPerSecond = 1f;

    public float CurrentEnergy { get; private set; }
    public event Action<float, float> OnEnergyChanged;

    void Awake()
    {
        CurrentEnergy = maxEnergy * 0.5f;
    }

    void Update()
    {
        if (CurrentEnergy < maxEnergy)
        {
            CurrentEnergy = Mathf.Min(maxEnergy, CurrentEnergy + regenPerSecond * Time.deltaTime);
            OnEnergyChanged?.Invoke(CurrentEnergy, maxEnergy);
        }
    }

    public bool CanAfford(float cost) => CurrentEnergy >= cost;

    public void Spend(float cost)
    {
        CurrentEnergy = Mathf.Max(0f, CurrentEnergy - cost);
        OnEnergyChanged?.Invoke(CurrentEnergy, maxEnergy);
    }
}
