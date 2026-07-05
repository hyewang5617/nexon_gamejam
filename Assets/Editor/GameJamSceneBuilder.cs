using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class GameJamSceneBuilder
{
    private const string SceneDir = "Assets/Scenes";

    public static void BuildScenes(GameJamAssetBuilder.Stages stages, GameJamUIPrefabBuilder.UIPrefabs uiPrefabs)
    {
        if (!AssetDatabase.IsValidFolder(SceneDir))
            AssetDatabase.CreateFolder("Assets", "Scenes");

        BuildMainMenuScene(stages);
        BuildMapScene(uiPrefabs);
        BuildGameplayScene(uiPrefabs);

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene($"{SceneDir}/MainMenu.unity", true),
            new EditorBuildSettingsScene($"{SceneDir}/Map.unity", true),
            new EditorBuildSettingsScene($"{SceneDir}/Gameplay.unity", true),
        };
    }

    private static Camera CreateCamera()
    {
        var camGO = new GameObject("Main Camera", typeof(Camera));
        camGO.tag = "MainCamera";
        var cam = camGO.GetComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 6f;
        cam.backgroundColor = new Color(0.1f, 0.1f, 0.15f);
        camGO.transform.position = new Vector3(0f, 0f, -10f);
        return cam;
    }

    private static void BuildMainMenuScene(GameJamAssetBuilder.Stages stages)
    {
        string path = $"{SceneDir}/MainMenu.unity";
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        CreateCamera();
        GameJamUIHelpers.CreateEventSystem();

        var canvasGO = GameJamUIHelpers.CreateCanvas("MainMenuCanvas");

        var title = GameJamUIHelpers.CreateText(canvasGO.transform, "TitleText", "공룡 디펜스", 64, Color.white);
        var titleRt = title.GetComponent<RectTransform>();
        titleRt.anchorMin = new Vector2(0.5f, 0.7f);
        titleRt.anchorMax = new Vector2(0.5f, 0.7f);
        titleRt.sizeDelta = new Vector2(800f, 120f);
        titleRt.anchoredPosition = Vector2.zero;

        var (startRoot, startButton, _) = GameJamUIHelpers.CreateButton(canvasGO.transform, "StartButton", "게임 시작", new Vector2(240f, 70f));
        var startRt = startRoot.GetComponent<RectTransform>();
        startRt.anchorMin = new Vector2(0.5f, 0.4f);
        startRt.anchorMax = new Vector2(0.5f, 0.4f);
        startRt.anchoredPosition = Vector2.zero;

        var gmGO = new GameObject("GameManager");
        var gm = gmGO.AddComponent<GameManager>();
        gm.stages = new[] { stages.grassland, stages.jungle, stages.ocean };
        gm.baseMaxHealth = 20f;

        var menuGO = new GameObject("MainMenuController");
        var menuCtrl = menuGO.AddComponent<MainMenuController>();
        menuCtrl.startButton = startButton;
        menuCtrl.titleLabel = title;

        EditorSceneManager.SaveScene(scene, path);
    }

    private static void BuildMapScene(GameJamUIPrefabBuilder.UIPrefabs uiPrefabs)
    {
        string path = $"{SceneDir}/Map.unity";
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        CreateCamera();
        GameJamUIHelpers.CreateEventSystem();

        var canvasGO = GameJamUIHelpers.CreateCanvas("MapCanvas");

        var mapContainer = GameJamUIHelpers.AddRect(canvasGO.transform, "MapContainer");
        mapContainer.anchorMin = new Vector2(0.5f, 0.5f);
        mapContainer.anchorMax = new Vector2(0.5f, 0.5f);
        mapContainer.sizeDelta = new Vector2(1600f, 800f);
        mapContainer.anchoredPosition = Vector2.zero;

        var mapUIGO = new GameObject("MapUIController");
        var mapUI = mapUIGO.AddComponent<MapUI>();
        mapUI.mapContainer = mapContainer;
        mapUI.nodeButtonPrefab = uiPrefabs.mapNodeButton;
        mapUI.lineImagePrefab = uiPrefabs.mapLineImage;
        mapUI.spacing = new Vector2(180f, 160f);

        BuildEventUI(canvasGO.transform, uiPrefabs);

        EditorSceneManager.SaveScene(scene, path);
    }

    private static void BuildEventUI(Transform canvasParent, GameJamUIPrefabBuilder.UIPrefabs uiPrefabs)
    {
        var rootGO = new GameObject("EventUIRoot");
        rootGO.transform.SetParent(canvasParent, false);
        var eventRoot = rootGO.AddComponent<EventUIRoot>();

        var cardPanel = GameJamUIHelpers.CreatePanel(canvasParent, "CardRewardPanel", new Color(0f, 0f, 0f, 0.75f));
        var cardRewardUI = cardPanel.AddComponent<CardRewardUI>();
        cardRewardUI.panel = cardPanel;
        var cardButtons = new Button[3];
        var cardLabels = new Text[3];
        for (int i = 0; i < 3; i++)
        {
            var (btnRoot, btn, label) = GameJamUIHelpers.CreateButton(cardPanel.transform, $"CardChoice{i}", "", new Vector2(240f, 320f));
            var rt = btnRoot.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2((i - 1) * 280f, 0f);
            cardButtons[i] = btn;
            cardLabels[i] = label;
        }
        cardRewardUI.cardButtons = cardButtons;
        cardRewardUI.cardLabels = cardLabels;
        cardPanel.SetActive(false);

        var upgradePanel = GameJamUIHelpers.CreatePanel(canvasParent, "UpgradePanel", new Color(0f, 0f, 0f, 0.75f));
        var listContainer = GameJamUIHelpers.AddRect(upgradePanel.transform, "ListContainer");
        listContainer.anchorMin = new Vector2(0.5f, 0.5f);
        listContainer.anchorMax = new Vector2(0.5f, 0.5f);
        listContainer.sizeDelta = new Vector2(360f, 500f);
        var vlg = listContainer.gameObject.AddComponent<VerticalLayoutGroup>();
        vlg.spacing = 8f;
        vlg.childAlignment = TextAnchor.UpperCenter;
        vlg.childForceExpandHeight = false;
        var upgradeUI = upgradePanel.AddComponent<UpgradeUI>();
        upgradeUI.panel = upgradePanel;
        upgradeUI.listContainer = listContainer;
        upgradeUI.cardButtonPrefab = uiPrefabs.listItemButton;
        upgradePanel.SetActive(false);

        var gamblePanel = GameJamUIHelpers.CreatePanel(canvasParent, "GamblePanel", new Color(0f, 0f, 0f, 0.75f));
        var infoText = GameJamUIHelpers.CreateText(gamblePanel.transform, "InfoText", "", 22, Color.white);
        var infoRt = infoText.GetComponent<RectTransform>();
        infoRt.anchorMin = new Vector2(0.2f, 0.55f);
        infoRt.anchorMax = new Vector2(0.8f, 0.85f);
        infoRt.offsetMin = Vector2.zero;
        infoRt.offsetMax = Vector2.zero;

        var (attemptRoot, attemptBtn, _) = GameJamUIHelpers.CreateButton(gamblePanel.transform, "AttemptButton", "도전하기", new Vector2(220f, 60f));
        var attemptRt = attemptRoot.GetComponent<RectTransform>();
        attemptRt.anchorMin = attemptRt.anchorMax = new Vector2(0.5f, 0.4f);
        attemptRt.anchoredPosition = new Vector2(-130f, 0f);

        var (skipRoot, skipBtn, _) = GameJamUIHelpers.CreateButton(gamblePanel.transform, "SkipButton", "포기하기", new Vector2(220f, 60f));
        var skipRt = skipRoot.GetComponent<RectTransform>();
        skipRt.anchorMin = skipRt.anchorMax = new Vector2(0.5f, 0.4f);
        skipRt.anchoredPosition = new Vector2(130f, 0f);

        var gambleUI = gamblePanel.AddComponent<GambleUI>();
        gambleUI.panel = gamblePanel;
        gambleUI.infoText = infoText;
        gambleUI.attemptButton = attemptBtn;
        gambleUI.skipButton = skipBtn;
        gamblePanel.SetActive(false);

        eventRoot.cardRewardUI = cardRewardUI;
        eventRoot.upgradeUI = upgradeUI;
        eventRoot.gambleUI = gambleUI;
    }

    private static void BuildGameplayScene(GameJamUIPrefabBuilder.UIPrefabs uiPrefabs)
    {
        string path = $"{SceneDir}/Gameplay.unity";
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var cam = CreateCamera();
        cam.transform.position = new Vector3(4.5f, -2.25f, -10f);
        GameJamUIHelpers.CreateEventSystem();

        var bgSprite = GameJamAssetBuilder.CreateSquareSprite("gameplay_bg_neutral", new Color(0.85f, 0.85f, 0.75f));
        var bgGO = new GameObject("Background", typeof(SpriteRenderer));
        var bgSr = bgGO.GetComponent<SpriteRenderer>();
        bgSr.sprite = bgSprite;
        bgSr.sortingOrder = -10;
        bgGO.transform.position = new Vector3(4.5f, -2.25f, 0f);
        bgGO.transform.localScale = new Vector3(14f, 8f, 1f);

        var gridGO = new GameObject("GridManager");
        var grid = gridGO.AddComponent<GridManager>();

        var deckGO = new GameObject("DeckManager");
        var deck = deckGO.AddComponent<DeckManager>();

        var energyGO = new GameObject("EnergyManager");
        var energy = energyGO.AddComponent<EnergyManager>();

        var placementGO = new GameObject("PlacementController");
        var placement = placementGO.AddComponent<PlacementController>();
        placement.grid = grid;
        placement.deck = deck;
        placement.energy = energy;

        var waveGO = new GameObject("WaveManager");
        var wave = waveGO.AddComponent<WaveManager>();
        wave.grid = grid;

        var baseHealthGO = new GameObject("BaseHealth");
        var baseHealth = baseHealthGO.AddComponent<BaseHealth>();

        var canvasGO = GameJamUIHelpers.CreateCanvas("GameplayCanvas");

        var (energyBarRoot, energyFill, energyLabel) = GameJamUIHelpers.CreateFillBar(canvasGO.transform, "EnergyBar", new Vector2(300f, 40f), new Color(0.2f, 0.6f, 1f));
        var energyRt = energyBarRoot.GetComponent<RectTransform>();
        energyRt.anchorMin = energyRt.anchorMax = new Vector2(0f, 1f);
        energyRt.pivot = new Vector2(0f, 1f);
        energyRt.anchoredPosition = new Vector2(20f, -20f);
        var energyBarUI = energyBarRoot.AddComponent<EnergyBarUI>();
        energyBarUI.energyManager = energy;
        energyBarUI.fillImage = energyFill;
        energyBarUI.label = energyLabel;

        var (baseBarRoot, baseFill, baseLabel) = GameJamUIHelpers.CreateFillBar(canvasGO.transform, "BaseHealthBar", new Vector2(300f, 40f), new Color(1f, 0.3f, 0.3f));
        var baseRt = baseBarRoot.GetComponent<RectTransform>();
        baseRt.anchorMin = baseRt.anchorMax = new Vector2(1f, 1f);
        baseRt.pivot = new Vector2(1f, 1f);
        baseRt.anchoredPosition = new Vector2(-20f, -20f);
        var baseHealthUI = baseBarRoot.AddComponent<BaseHealthUI>();
        baseHealthUI.baseHealth = baseHealth;
        baseHealthUI.fillImage = baseFill;
        baseHealthUI.label = baseLabel;

        var handContainer = GameJamUIHelpers.AddRect(canvasGO.transform, "HandContainer");
        handContainer.anchorMin = new Vector2(0.5f, 0f);
        handContainer.anchorMax = new Vector2(0.5f, 0f);
        handContainer.pivot = new Vector2(0.5f, 0f);
        handContainer.sizeDelta = new Vector2(700f, 220f);
        handContainer.anchoredPosition = new Vector2(0f, 20f);
        var hlg = handContainer.gameObject.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = 12f;
        hlg.childAlignment = TextAnchor.MiddleCenter;
        hlg.childForceExpandWidth = false;
        hlg.childForceExpandHeight = false;

        var handUIGO = new GameObject("HandUI");
        var handUI = handUIGO.AddComponent<HandUI>();
        handUI.deckManager = deck;
        handUI.placementController = placement;
        handUI.handContainer = handContainer;
        handUI.cardViewPrefab = uiPrefabs.cardViewItem;

        EditorSceneManager.SaveScene(scene, path);
    }
}
