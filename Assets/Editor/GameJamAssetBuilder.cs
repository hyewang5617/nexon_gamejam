using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class GameJamAssetBuilder
{
    private const string SpriteDir = "Assets/Art/Placeholder";
    private const string PrefabDir = "Assets/Prefabs";
    private const string CardDir = "Assets/Data/Cards";
    private const string AnimalDir = "Assets/Data/Animals";
    private const string WaveDir = "Assets/Data/Waves";
    private const string StageDir = "Assets/Data/Stages";

    public struct Stages
    {
        public StageData grassland;
        public StageData jungle;
        public StageData ocean;
    }

    public static Stages BuildAll()
    {
        EnsureFolder("Assets/Art");
        EnsureFolder(SpriteDir);
        EnsureFolder(PrefabDir);
        EnsureFolder("Assets/Data");
        EnsureFolder(CardDir);
        EnsureFolder(AnimalDir);
        EnsureFolder(WaveDir);
        EnsureFolder(StageDir);

        var dinoFallback = CreateSquareSprite("dino_generic_fallback", Color.white);
        var animalFallback = CreateSquareSprite("animal_generic_fallback", Color.white);
        var dinoPrefab = BuildGenericUnitPrefab("Dino_Generic", dinoFallback, typeof(DinoUnit));
        var animalPrefab = BuildGenericUnitPrefab("Animal_Generic", animalFallback, typeof(AnimalUnit));

        var raptor = CreateDinoCard("raptor", "벨로시랩터", new Color(1f, 0.55f, 0.1f), 2, 40, 8, 0.6f, 2.5f, dinoPrefab);
        var triceratops = CreateDinoCard("triceratops", "트리케라톱스", new Color(0.2f, 0.7f, 0.3f), 3, 120, 10, 1.2f, 1.5f, dinoPrefab);
        var stego = CreateDinoCard("stego", "스테고사우루스", new Color(0.5f, 0.4f, 0.2f), 3, 90, 14, 1.0f, 2.0f, dinoPrefab);
        var trex = CreateDinoCard("trex", "티라노사우루스", new Color(0.8f, 0.15f, 0.15f), 5, 150, 30, 1.5f, 2.0f, dinoPrefab);
        var apato = CreateDinoCard("apato", "아파토사우루스", new Color(0.5f, 0.3f, 0.6f), 4, 200, 6, 1.5f, 1.5f, dinoPrefab);

        var starterDeck = new List<DinoCardData> { raptor, raptor, triceratops, stego };
        var rewardPool = new List<DinoCardData> { raptor, triceratops, stego, trex, apato };

        var zebra = CreateAnimal("zebra", "얼룩말", new Color(0.9f, 0.9f, 0.85f), 30, 4, 1.2f, 1.0f, 1.0f, animalPrefab);
        var lion = CreateAnimal("lion", "사자", new Color(0.85f, 0.65f, 0.2f), 60, 12, 1.0f, 0.8f, 1.2f, animalPrefab);
        var rhino = CreateAnimal("rhino", "코뿔소", new Color(0.55f, 0.55f, 0.55f), 150, 20, 0.6f, 1.2f, 1.3f, animalPrefab);
        var ostrich = CreateAnimal("ostrich", "타조", new Color(0.4f, 0.3f, 0.2f), 25, 6, 2.0f, 0.9f, 1.0f, animalPrefab);
        var grasslandWaves = new List<WaveData>();
        for (int f = 0; f < 4; f++) grasslandWaves.Add(BuildWave("Grassland", f, new[] { zebra, lion, rhino, ostrich }));
        var grassland = BuildStage("Stage_Grassland", "초원", new Color(0.7f, 0.85f, 0.4f), starterDeck, rewardPool, grasslandWaves);

        var snake = CreateAnimal("snake", "독사", new Color(0.3f, 0.6f, 0.2f), 35, 10, 1.0f, 0.6f, 1.0f, animalPrefab);
        var jaguar = CreateAnimal("jaguar", "재규어", new Color(0.8f, 0.7f, 0.2f), 50, 14, 1.8f, 0.7f, 1.2f, animalPrefab);
        var gorilla = CreateAnimal("gorilla", "고릴라", new Color(0.25f, 0.2f, 0.2f), 100, 18, 0.8f, 1.0f, 1.3f, animalPrefab);
        var elephant = CreateAnimal("elephant", "코끼리", new Color(0.5f, 0.5f, 0.55f), 220, 25, 0.5f, 1.4f, 1.4f, animalPrefab);
        var jungleWaves = new List<WaveData>();
        for (int f = 0; f < 4; f++) jungleWaves.Add(BuildWave("Jungle", f, new[] { snake, jaguar, gorilla, elephant }));
        var jungle = BuildStage("Stage_Jungle", "정글", new Color(0.15f, 0.5f, 0.25f), starterDeck, rewardPool, jungleWaves);

        var seaturtle = CreateAnimal("seaturtle", "바다거북", new Color(0.2f, 0.5f, 0.4f), 90, 6, 0.5f, 1.5f, 1.0f, animalPrefab);
        var shark = CreateAnimal("shark", "상어", new Color(0.5f, 0.55f, 0.6f), 70, 16, 1.3f, 0.8f, 1.2f, animalPrefab);
        var giantSquid = CreateAnimal("giantsquid", "대왕오징어", new Color(0.6f, 0.3f, 0.5f), 130, 15, 0.7f, 1.0f, 1.6f, animalPrefab);
        var orca = CreateAnimal("orca", "범고래", new Color(0.1f, 0.1f, 0.15f), 160, 22, 1.0f, 1.1f, 1.3f, animalPrefab);
        var oceanWaves = new List<WaveData>();
        for (int f = 0; f < 4; f++) oceanWaves.Add(BuildWave("Ocean", f, new[] { seaturtle, shark, giantSquid, orca }));
        var ocean = BuildStage("Stage_Ocean", "바다", new Color(0.2f, 0.5f, 0.75f), starterDeck, rewardPool, oceanWaves);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        return new Stages { grassland = grassland, jungle = jungle, ocean = ocean };
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path)?.Replace("\\", "/");
        string leaf = Path.GetFileName(path);
        AssetDatabase.CreateFolder(parent, leaf);
    }

    public static Sprite CreateSquareSprite(string name, Color color)
    {
        string path = $"{SpriteDir}/{name}.png";
        var already = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (already != null) return already;

        var tex = new Texture2D(64, 64, TextureFormat.RGBA32, false);
        var colors = new Color[64 * 64];
        for (int i = 0; i < colors.Length; i++) colors[i] = color;
        tex.SetPixels(colors);
        tex.Apply();

        string projectRoot = Directory.GetParent(Application.dataPath).FullName;
        string fullPath = Path.Combine(projectRoot, path);
        File.WriteAllBytes(fullPath, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);

        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 64;
        importer.filterMode = FilterMode.Point;
        importer.mipmapEnabled = false;
        importer.SaveAndReimport();

        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static GameObject BuildGenericUnitPrefab(string name, Sprite fallbackSprite, System.Type unitScriptType)
    {
        string path = $"{PrefabDir}/{name}.prefab";
        var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (existing != null) return existing;

        var go = new GameObject(name);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = fallbackSprite;
        sr.sortingOrder = 5;
        go.AddComponent<Health>();
        go.AddComponent(unitScriptType);

        var prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
        return prefab;
    }

    private static DinoCardData CreateDinoCard(string id, string displayName, Color color, int cost, float hp, float dmg, float atkInterval, float range, GameObject prefab)
    {
        string path = $"{CardDir}/{id}.asset";
        var existing = AssetDatabase.LoadAssetAtPath<DinoCardData>(path);
        if (existing != null) return existing;

        var card = ScriptableObject.CreateInstance<DinoCardData>();
        card.cardId = id;
        card.displayName = displayName;
        card.icon = CreateSquareSprite($"dino_{id}", color);
        card.cost = cost;
        card.maxHealth = hp;
        card.damage = dmg;
        card.attackInterval = atkInterval;
        card.range = range;
        card.unitPrefab = prefab;

        AssetDatabase.CreateAsset(card, path);
        return card;
    }

    private static AnimalData CreateAnimal(string id, string displayName, Color color, float hp, float dmg, float speed, float atkInterval, float range, GameObject prefab)
    {
        string path = $"{AnimalDir}/{id}.asset";
        var existing = AssetDatabase.LoadAssetAtPath<AnimalData>(path);
        if (existing != null) return existing;

        var animal = ScriptableObject.CreateInstance<AnimalData>();
        animal.animalId = id;
        animal.displayName = displayName;
        animal.icon = CreateSquareSprite($"animal_{id}", color);
        animal.maxHealth = hp;
        animal.damage = dmg;
        animal.moveSpeed = speed;
        animal.attackInterval = atkInterval;
        animal.range = range;
        animal.unitPrefab = prefab;

        AssetDatabase.CreateAsset(animal, path);
        return animal;
    }

    private static WaveData BuildWave(string stageId, int floorIndex, AnimalData[] animals)
    {
        string id = $"{stageId}_Wave{floorIndex + 1}";
        string path = $"{WaveDir}/{id}.asset";
        var existing = AssetDatabase.LoadAssetAtPath<WaveData>(path);
        if (existing != null) return existing;

        var wave = ScriptableObject.CreateInstance<WaveData>();
        wave.waveName = id;

        int weak = 0;
        int mid = Mathf.Min(1, animals.Length - 1);
        int strong = Mathf.Min(2, animals.Length - 1);
        int boss = animals.Length - 1;

        wave.spawnEvents.Add(new SpawnEvent { time = 2f, lane = 0, animal = animals[weak], count = 2 + floorIndex, spawnGap = 0.8f });
        wave.spawnEvents.Add(new SpawnEvent { time = 5f, lane = 2, animal = animals[weak], count = 2 + floorIndex, spawnGap = 0.8f });
        wave.spawnEvents.Add(new SpawnEvent { time = 9f, lane = 1, animal = animals[mid], count = 1 + floorIndex / 2, spawnGap = 1.0f });

        if (floorIndex >= 1)
            wave.spawnEvents.Add(new SpawnEvent { time = 13f, lane = 3, animal = animals[strong], count = floorIndex, spawnGap = 1.2f });

        if (floorIndex >= 3)
            wave.spawnEvents.Add(new SpawnEvent { time = 18f, lane = 1, animal = animals[boss], count = 1, spawnGap = 1f });

        AssetDatabase.CreateAsset(wave, path);
        return wave;
    }

    private static StageData BuildStage(string id, string displayName, Color bgColor, List<DinoCardData> starter, List<DinoCardData> rewardPool, List<WaveData> waves)
    {
        string path = $"{StageDir}/{id}.asset";
        var existing = AssetDatabase.LoadAssetAtPath<StageData>(path);
        if (existing != null) return existing;

        var stage = ScriptableObject.CreateInstance<StageData>();
        stage.stageName = displayName;
        stage.backgroundSprite = CreateSquareSprite($"bg_{id}", bgColor);
        stage.starterDeck = starter;
        stage.cardRewardPool = rewardPool;
        stage.battleWavePool = waves;
        stage.floorCount = 4;
        stage.minNodesPerFloor = 2;
        stage.maxNodesPerFloor = 3;
        stage.eventNodeChance = 0.4f;

        AssetDatabase.CreateAsset(stage, path);
        return stage;
    }
}
