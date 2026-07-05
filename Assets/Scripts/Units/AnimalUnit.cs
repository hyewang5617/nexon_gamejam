using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Health))]
public class AnimalUnit : MonoBehaviour
{
    public static readonly List<AnimalUnit> ActiveUnits = new List<AnimalUnit>();

    public int Lane { get; private set; }

    private AnimalData data;
    private Health health;
    private float attackTimer;

    public void Init(AnimalData animalData, int laneIndex)
    {
        data = animalData;
        Lane = laneIndex;

        health = GetComponent<Health>();
        health.Init(data.maxHealth);
        health.OnDeath += HandleDeath;

        var sr = GetComponent<SpriteRenderer>();
        if (sr != null && data.icon != null) sr.sprite = data.icon;
    }

    public void TakeDamage(float amount) => health.TakeDamage(amount);

    void OnEnable() => ActiveUnits.Add(this);
    void OnDisable() => ActiveUnits.Remove(this);

    void Update()
    {
        var blocker = FindBlockerInRange();
        if (blocker != null)
        {
            attackTimer -= Time.deltaTime;
            if (attackTimer <= 0f)
            {
                blocker.TakeDamage(data.damage);
                attackTimer = data.attackInterval;
            }
            return;
        }

        transform.position += Vector3.left * data.moveSpeed * Time.deltaTime;

        if (transform.position.x <= GridManager.Instance.BaseX)
        {
            BaseHealth.Instance.TakeDamage(data.damage);
            Destroy(gameObject);
        }
    }

    private DinoUnit FindBlockerInRange()
    {
        DinoUnit nearest = null;
        float nearestDist = float.MaxValue;

        foreach (var cell in GridManager.Instance.GetLaneCells(Lane))
        {
            if (!cell.IsOccupied) continue;

            float dist = transform.position.x - cell.Occupant.transform.position.x;
            if (dist < 0f || dist > data.range) continue;

            if (dist < nearestDist)
            {
                nearestDist = dist;
                nearest = cell.Occupant;
            }
        }

        return nearest;
    }

    private void HandleDeath()
    {
        Destroy(gameObject);
    }
}
