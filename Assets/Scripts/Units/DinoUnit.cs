using UnityEngine;

[RequireComponent(typeof(Health))]
public class DinoUnit : MonoBehaviour
{
    private CardInstance data;
    private int lane;
    private int column;
    private GridManager grid;
    private Health health;
    private float attackTimer;

    public void Init(CardInstance cardInstance, int laneIndex, int columnIndex, GridManager gridManager)
    {
        data = cardInstance;
        lane = laneIndex;
        column = columnIndex;
        grid = gridManager;

        health = GetComponent<Health>();
        health.Init(data.GetMaxHealth());
        health.OnDeath += HandleDeath;

        var sr = GetComponent<SpriteRenderer>();
        if (sr != null && data.baseData.icon != null) sr.sprite = data.baseData.icon;
    }

    public void TakeDamage(float amount) => health.TakeDamage(amount);

    void Update()
    {
        attackTimer -= Time.deltaTime;
        if (attackTimer > 0f) return;

        var target = FindTargetInRange();
        if (target != null)
        {
            target.TakeDamage(data.GetDamage());
            attackTimer = data.baseData.attackInterval;
        }
    }

    private AnimalUnit FindTargetInRange()
    {
        AnimalUnit nearest = null;
        float nearestDist = float.MaxValue;

        foreach (var animal in AnimalUnit.ActiveUnits)
        {
            if (animal.Lane != lane) continue;

            float dist = animal.transform.position.x - transform.position.x;
            if (dist < 0f || dist > data.baseData.range) continue;

            if (dist < nearestDist)
            {
                nearestDist = dist;
                nearest = animal;
            }
        }

        return nearest;
    }

    private void HandleDeath()
    {
        grid.ClearCell(lane, column);
        Destroy(gameObject);
    }
}
