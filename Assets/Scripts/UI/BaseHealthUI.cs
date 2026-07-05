using UnityEngine;
using UnityEngine.UI;

public class BaseHealthUI : MonoBehaviour
{
    public BaseHealth baseHealth;
    public Image fillImage;
    public Text label;

    void OnEnable() => baseHealth.OnHealthChanged += Refresh;
    void OnDisable() => baseHealth.OnHealthChanged -= Refresh;

    void Start() => Refresh(baseHealth.CurrentHealth, baseHealth.MaxHealth);

    private void Refresh(float current, float max)
    {
        fillImage.fillAmount = max <= 0f ? 0f : current / max;
        if (label != null) label.text = $"{current:0}/{max:0}";
    }
}
