using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Tooltip("고정 진행 순서: 초원 -> 정글 -> 바다")]
    public StageData[] stages;
    public float baseMaxHealth = 20f;

    public List<CardInstance> PlayerDeck { get; private set; } = new List<CardInstance>();
    public float CurrentBaseHealth { get; set; }
    public int CurrentMapNodeId { get; private set; } = -1;
    public bool LastRunVictory { get; private set; }

    private int currentStageIndex = -1;
    private List<MapNode> currentMapNodes;
    private MapNode pendingNode;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public StageData CurrentStage => stages[currentStageIndex];

    public void StartNewRun()
    {
        currentStageIndex = -1;
        PlayerDeck.Clear();
        CurrentBaseHealth = baseMaxHealth;
        AdvanceToNextStage();
    }

    public void AdvanceToNextStage()
    {
        currentStageIndex++;

        if (currentStageIndex >= stages.Length)
        {
            LastRunVictory = true;
            SceneManager.LoadScene("MainMenu");
            return;
        }

        var stage = stages[currentStageIndex];
        if (currentStageIndex == 0 && PlayerDeck.Count == 0)
        {
            foreach (var c in stage.starterDeck) PlayerDeck.Add(new CardInstance(c));
        }

        CurrentBaseHealth = baseMaxHealth;
        CurrentMapNodeId = -1;
        currentMapNodes = MapGenerator.Generate(stage);

        SceneManager.sceneLoaded += OnMapSceneLoaded;
        SceneManager.LoadScene("Map");
    }

    private void OnMapSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != "Map") return;
        SceneManager.sceneLoaded -= OnMapSceneLoaded;
        FindObjectOfType<MapUI>().BuildMap(currentMapNodes);
    }

    public void EnterNode(MapNode node)
    {
        pendingNode = node;
        CurrentMapNodeId = node.id;
        node.cleared = true;

        if (node.nodeType == MapNodeType.Battle)
        {
            SceneManager.sceneLoaded += OnGameplaySceneLoaded;
            SceneManager.LoadScene("Gameplay");
        }
        else
        {
            FindObjectOfType<EventUIRoot>().ShowEvent(node.eventType, CurrentStage, OnNodeResolved);
        }
    }

    private void OnGameplaySceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != "Gameplay") return;
        SceneManager.sceneLoaded -= OnGameplaySceneLoaded;

        var deckManager = FindObjectOfType<DeckManager>();
        var waveManager = FindObjectOfType<WaveManager>();
        var baseHealth = FindObjectOfType<BaseHealth>();

        deckManager.InitDeck(PlayerDeck);
        baseHealth.Init(CurrentBaseHealth, baseMaxHealth);
        baseHealth.OnBaseDestroyed += HandleGameOver;
        waveManager.OnWaveCleared += HandleWaveCleared;
        waveManager.StartWave(pendingNode.assignedWave);
    }

    private void HandleWaveCleared()
    {
        CurrentBaseHealth = FindObjectOfType<BaseHealth>().CurrentHealth;

        bool isLastFloorNode = pendingNode.floor == currentMapNodes.Max(n => n.floor);
        if (isLastFloorNode)
        {
            AdvanceToNextStage();
        }
        else
        {
            SceneManager.sceneLoaded += OnReturnToMapAfterBattle;
            SceneManager.LoadScene("Map");
        }
    }

    private void OnReturnToMapAfterBattle(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != "Map") return;
        SceneManager.sceneLoaded -= OnReturnToMapAfterBattle;
        FindObjectOfType<MapUI>().BuildMap(currentMapNodes);
    }

    private void OnNodeResolved()
    {
        FindObjectOfType<MapUI>().OnReturnToMap();
    }

    private void HandleGameOver()
    {
        LastRunVictory = false;
        SceneManager.LoadScene("MainMenu");
    }
}
