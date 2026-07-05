using UnityEngine;

[CreateAssetMenu(fileName = "NewAnimal", menuName = "GameJam/Animal")]
public class AnimalData : ScriptableObject
{
    public string animalId;
    public string displayName;
    public Sprite icon;
    public float maxHealth;
    public float damage;
    public float moveSpeed;
    public float attackInterval;
    public float range;
    public GameObject unitPrefab;
}
