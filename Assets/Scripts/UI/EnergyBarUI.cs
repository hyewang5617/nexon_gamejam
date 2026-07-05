using UnityEngine;
using UnityEngine.UI;

public class EnergyBarUI : MonoBehaviour
{
    public EnergyManager energyManager;
    public Image fillImage;
    public Text label;

    void OnEnable() => energyManager.OnEnergyChanged += Refresh;
    void OnDisable() => energyManager.OnEnergyChanged -= Refresh;

    void Start() => Refresh(energyManager.CurrentEnergy, energyManager.maxEnergy);

    private void Refresh(float current, float max)
    {
        fillImage.fillAmount = max <= 0f ? 0f : current / max;
        if (label != null) label.text = $"{current:0}/{max:0}";
    }
}
