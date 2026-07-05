using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static class GameJamUIPrefabBuilder
{
    private const string Dir = "Assets/Prefabs/UI";

    public struct UIPrefabs
    {
        public GameObject cardViewItem;
        public GameObject mapNodeButton;
        public GameObject mapLineImage;
        public GameObject listItemButton;
    }

    public static UIPrefabs BuildAll()
    {
        if (!AssetDatabase.IsValidFolder(Dir))
            AssetDatabase.CreateFolder("Assets/Prefabs", "UI");

        return new UIPrefabs
        {
            cardViewItem = BuildCardViewItem(),
            mapNodeButton = BuildMapNodeButton(),
            mapLineImage = BuildMapLineImage(),
            listItemButton = BuildListItemButton(),
        };
    }

    private static GameObject LoadOrNull(string path) => AssetDatabase.LoadAssetAtPath<GameObject>(path);

    private static GameObject SaveAndDestroy(GameObject go, string path)
    {
        var prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
        return prefab;
    }

    private static GameObject BuildCardViewItem()
    {
        string path = $"{Dir}/CardViewItem.prefab";
        var existing = LoadOrNull(path);
        if (existing != null) return existing;

        var go = new GameObject("CardViewItem", typeof(RectTransform), typeof(Image), typeof(Button));
        ((RectTransform)go.transform).sizeDelta = new Vector2(140f, 190f);
        go.GetComponent<Image>().color = Color.white;

        var nameLabel = GameJamUIHelpers.CreateText(go.transform, "NameText", "", 16, Color.black);
        var nameRt = nameLabel.GetComponent<RectTransform>();
        nameRt.anchorMin = new Vector2(0f, 0.75f);
        nameRt.anchorMax = new Vector2(1f, 1f);
        nameRt.offsetMin = Vector2.zero;
        nameRt.offsetMax = Vector2.zero;

        var costLabel = GameJamUIHelpers.CreateText(go.transform, "CostText", "", 20, new Color(0.1f, 0.3f, 0.9f));
        var costRt = costLabel.GetComponent<RectTransform>();
        costRt.anchorMin = new Vector2(0f, 0f);
        costRt.anchorMax = new Vector2(1f, 0.2f);
        costRt.offsetMin = Vector2.zero;
        costRt.offsetMax = Vector2.zero;

        var cardView = go.AddComponent<CardView>();
        cardView.icon = go.GetComponent<Image>();
        cardView.nameLabel = nameLabel;
        cardView.costLabel = costLabel;
        cardView.button = go.GetComponent<Button>();

        return SaveAndDestroy(go, path);
    }

    private static GameObject BuildMapNodeButton()
    {
        string path = $"{Dir}/MapNodeButton.prefab";
        var existing = LoadOrNull(path);
        if (existing != null) return existing;

        var go = new GameObject("MapNodeButton", typeof(RectTransform), typeof(Image), typeof(Button));
        ((RectTransform)go.transform).sizeDelta = new Vector2(140f, 90f);
        go.GetComponent<Image>().color = new Color(0.85f, 0.85f, 0.9f);
        GameJamUIHelpers.CreateText(go.transform, "Label", "", 16, Color.black);

        return SaveAndDestroy(go, path);
    }

    private static GameObject BuildMapLineImage()
    {
        string path = $"{Dir}/MapLineImage.prefab";
        var existing = LoadOrNull(path);
        if (existing != null) return existing;

        var go = new GameObject("MapLineImage", typeof(RectTransform), typeof(Image));
        ((RectTransform)go.transform).sizeDelta = new Vector2(100f, 4f);
        go.GetComponent<Image>().color = new Color(0.4f, 0.4f, 0.4f);

        return SaveAndDestroy(go, path);
    }

    private static GameObject BuildListItemButton()
    {
        string path = $"{Dir}/ListItemButton.prefab";
        var existing = LoadOrNull(path);
        if (existing != null) return existing;

        var (root, _, _) = GameJamUIHelpers.CreateButton(null, "ListItemButton", "", new Vector2(320f, 50f));
        return SaveAndDestroy(root, path);
    }
}
