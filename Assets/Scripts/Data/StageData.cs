using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewStage", menuName = "GameJam/Stage")]
public class StageData : ScriptableObject
{
    public string stageName;
    public Sprite backgroundSprite;

    [Header("Deck")]
    public List<DinoCardData> starterDeck = new List<DinoCardData>();
    public List<DinoCardData> cardRewardPool = new List<DinoCardData>();

    [Header("Battle")]
    [Tooltip("난이도 순으로 정렬. 노드의 floor 인덱스로 클램프하여 선택됨.")]
    public List<WaveData> battleWavePool = new List<WaveData>();

    [Header("Map")]
    public int floorCount = 4;
    public int minNodesPerFloor = 2;
    public int maxNodesPerFloor = 3;
    [Range(0f, 1f)] public float eventNodeChance = 0.4f;
}
