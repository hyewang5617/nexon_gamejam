using System.Collections.Generic;
using UnityEngine;

public enum MapNodeType { Battle, Event }
public enum MapEventType { CardReward, Upgrade, Gamble }

[System.Serializable]
public class MapNode
{
    public int id;
    public int floor;
    public MapNodeType nodeType;
    public MapEventType eventType;
    public Vector2 position;
    public List<int> nextNodeIds = new List<int>();
    public bool cleared;
    public WaveData assignedWave;
}
