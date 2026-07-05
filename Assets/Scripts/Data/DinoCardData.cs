using UnityEngine;

[CreateAssetMenu(fileName = "NewDinoCard", menuName = "GameJam/Dino Card")]
public class DinoCardData : ScriptableObject
{
    public string cardId;
    public string displayName;
    public Sprite icon;
    public int cost;
    public float maxHealth;
    public float damage;
    public float attackInterval;
    public float range;
    public GameObject unitPrefab;
}
