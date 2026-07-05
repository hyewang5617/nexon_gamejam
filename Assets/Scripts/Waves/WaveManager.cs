using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    public GridManager grid;

    private WaveData wave;
    private float elapsed;
    private List<SpawnEvent> pending;
    private bool waveActive;

    public event Action OnWaveCleared;

    public void StartWave(WaveData waveData)
    {
        wave = waveData;
        elapsed = 0f;
        pending = new List<SpawnEvent>(wave.spawnEvents);
        waveActive = true;
    }

    void Update()
    {
        if (!waveActive) return;

        elapsed += Time.deltaTime;

        for (int i = pending.Count - 1; i >= 0; i--)
        {
            if (pending[i].time <= elapsed)
            {
                StartCoroutine(SpawnGroupRoutine(pending[i]));
                pending.RemoveAt(i);
            }
        }

        if (pending.Count == 0 && AnimalUnit.ActiveUnits.Count == 0)
        {
            waveActive = false;
            OnWaveCleared?.Invoke();
        }
    }

    private IEnumerator SpawnGroupRoutine(SpawnEvent evt)
    {
        for (int i = 0; i < evt.count; i++)
        {
            SpawnOne(evt.lane, evt.animal);
            if (i < evt.count - 1) yield return new WaitForSeconds(evt.spawnGap);
        }
    }

    private void SpawnOne(int lane, AnimalData animal)
    {
        Vector3 spawnPos = grid.GetSpawnWorldPosition(lane);
        var go = Instantiate(animal.unitPrefab, spawnPos, Quaternion.identity);
        var unit = go.GetComponent<AnimalUnit>();
        unit.Init(animal, lane);
    }
}
