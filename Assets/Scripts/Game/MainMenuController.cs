using UnityEngine;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    public Button startButton;
    public Text titleLabel;

    void Start()
    {
        if (GameManager.Instance != null && GameManager.Instance.LastRunVictory)
        {
            if (titleLabel != null) titleLabel.text = "승리! 다시 도전하기";
        }

        startButton.onClick.AddListener(() => GameManager.Instance.StartNewRun());
    }
}
