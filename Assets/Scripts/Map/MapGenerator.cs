using System.Collections.Generic;
using UnityEngine;
using Random = System.Random;

public static class MapGenerator
{
    public static List<MapNode> Generate(StageData stage, Random rng = null)
    {
        rng ??= new Random();

        var nodes = new List<MapNode>();
        var floors = new List<List<MapNode>>();
        int nextId = 0;
        int floorCount = Mathf.Max(2, stage.floorCount);

        for (int f = 0; f < floorCount; f++)
        {
            bool isLastFloor = f == floorCount - 1;
            int nodeCount = isLastFloor ? 1 : rng.Next(stage.minNodesPerFloor, stage.maxNodesPerFloor + 1);

            var floorNodes = new List<MapNode>();
            for (int n = 0; n < nodeCount; n++)
            {
                var node = new MapNode
                {
                    id = nextId++,
                    floor = f,
                    position = new Vector2(n - (nodeCount - 1) / 2f, f),
                };
                floorNodes.Add(node);
                nodes.Add(node);
            }
            floors.Add(floorNodes);
        }

        var eventTypes = (MapEventType[])System.Enum.GetValues(typeof(MapEventType));

        for (int f = 0; f < floors.Count; f++)
        {
            bool firstOrLast = f == 0 || f == floors.Count - 1;
            foreach (var node in floors[f])
            {
                if (firstOrLast || rng.NextDouble() >= stage.eventNodeChance)
                {
                    node.nodeType = MapNodeType.Battle;
                }
                else
                {
                    node.nodeType = MapNodeType.Event;
                    node.eventType = eventTypes[rng.Next(eventTypes.Length)];
                }
            }
        }

        var wavePool = stage.battleWavePool;
        foreach (var node in nodes)
        {
            if (node.nodeType != MapNodeType.Battle || wavePool == null || wavePool.Count == 0) continue;
            int idx = Mathf.Clamp(node.floor, 0, wavePool.Count - 1);
            node.assignedWave = wavePool[idx];
        }

        for (int f = 0; f < floors.Count - 1; f++)
        {
            var current = floors[f];
            var next = floors[f + 1];
            var incoming = new HashSet<int>();

            foreach (var node in current)
            {
                int connections = next.Count == 1 ? 1 : rng.Next(1, 3);
                var chosen = new HashSet<int>();
                while (chosen.Count < System.Math.Min(connections, next.Count))
                {
                    chosen.Add(rng.Next(next.Count));
                }

                foreach (var idx in chosen)
                {
                    node.nextNodeIds.Add(next[idx].id);
                    incoming.Add(next[idx].id);
                }
            }

            foreach (var node in next)
            {
                if (incoming.Contains(node.id)) continue;
                var randomParent = current[rng.Next(current.Count)];
                randomParent.nextNodeIds.Add(node.id);
            }
        }

        return nodes;
    }
}
