using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class MapUI : MonoBehaviour
{
    public RectTransform mapContainer;
    public GameObject nodeButtonPrefab;
    public GameObject lineImagePrefab;
    public Vector2 spacing = new Vector2(160f, 140f);

    private List<MapNode> nodes;
    private readonly Dictionary<int, RectTransform> nodeViews = new Dictionary<int, RectTransform>();

    public void BuildMap(List<MapNode> generatedNodes)
    {
        nodes = generatedNodes;

        foreach (Transform child in mapContainer) Destroy(child.gameObject);
        nodeViews.Clear();

        foreach (var node in nodes)
        {
            var go = Instantiate(nodeButtonPrefab, mapContainer);
            var rt = (RectTransform)go.transform;
            rt.anchoredPosition = new Vector2(node.position.x * spacing.x, node.position.y * spacing.y);

            var label = go.GetComponentInChildren<Text>();
            if (label != null)
            {
                label.text = node.nodeType == MapNodeType.Battle ? "전투" : EventLabel(node.eventType);
            }

            var button = go.GetComponent<Button>();
            int capturedId = node.id;
            button.onClick.AddListener(() => OnNodeClicked(capturedId));

            nodeViews[node.id] = rt;
        }

        foreach (var node in nodes)
        {
            foreach (var nextId in node.nextNodeIds)
            {
                DrawConnection(nodeViews[node.id], nodeViews[nextId]);
            }
        }

        RefreshInteractable();
    }

    public void OnReturnToMap()
    {
        RefreshInteractable();
    }

    private string EventLabel(MapEventType type) => type switch
    {
        MapEventType.CardReward => "카드 획득",
        MapEventType.Upgrade => "강화",
        MapEventType.Gamble => "도박",
        _ => "이벤트",
    };

    private void DrawConnection(RectTransform a, RectTransform b)
    {
        var line = Instantiate(lineImagePrefab, mapContainer);
        var rt = (RectTransform)line.transform;
        rt.SetAsFirstSibling();

        Vector2 dir = b.anchoredPosition - a.anchoredPosition;
        rt.pivot = new Vector2(0f, 0.5f);
        rt.anchoredPosition = a.anchoredPosition;
        rt.sizeDelta = new Vector2(dir.magnitude, rt.sizeDelta.y);
        rt.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);
    }

    private void RefreshInteractable()
    {
        var reachable = GetReachableNodeIds();
        foreach (var node in nodes)
        {
            nodeViews[node.id].GetComponent<Button>().interactable = reachable.Contains(node.id);
        }
    }

    private HashSet<int> GetReachableNodeIds()
    {
        int currentId = GameManager.Instance.CurrentMapNodeId;
        if (currentId == -1)
        {
            return new HashSet<int>(nodes.Where(n => n.floor == 0).Select(n => n.id));
        }

        var current = nodes.First(n => n.id == currentId);
        return new HashSet<int>(current.nextNodeIds);
    }

    private void OnNodeClicked(int nodeId)
    {
        var node = nodes.First(n => n.id == nodeId);
        GameManager.Instance.EnterNode(node);
    }
}
