using UnityEngine;

[System.Serializable]
public class CardInstance
{
    public DinoCardData baseData;
    public int upgradeLevel;

    private const float UpgradeDamageMult = 1.25f;

    public CardInstance(DinoCardData data, int level = 0)
    {
        baseData = data;
        upgradeLevel = level;
    }

    public int GetCost() => Mathf.Max(1, baseData.cost - upgradeLevel);
    public float GetDamage() => baseData.damage * Mathf.Pow(UpgradeDamageMult, upgradeLevel);
    public float GetMaxHealth() => baseData.maxHealth;

    public string GetDisplayName() =>
        upgradeLevel > 0 ? $"{baseData.displayName}+{upgradeLevel}" : baseData.displayName;
}
