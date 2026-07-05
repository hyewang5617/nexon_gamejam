using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SpawnEvent
{
    public float time;
    public int lane;
    public AnimalData animal;
    public int count = 1;
    public float spawnGap = 0.5f;
}

[CreateAssetMenu(fileName = "NewWave", menuName = "GameJam/Wave")]
public class WaveData : ScriptableObject
{
    public string waveName;
    public List<SpawnEvent> spawnEvents = new List<SpawnEvent>();
}
