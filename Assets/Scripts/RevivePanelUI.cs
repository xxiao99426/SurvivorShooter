using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 复活弹窗 UI——"免费复活"按钮 + "放弃"按钮。
/// 挂在 RevivePanel 预制体上，所有 Text/Button 引用在检视面板拖。
/// </summary>
public class RevivePanelUI : MonoBehaviour
{
    [Header("文字")]
    [SerializeField] private TMP_Text titleText;          // "Watch ad to revive?"
    [SerializeField] private TMP_Text remainingText;      // "剩余 3/3 次"
    [SerializeField] private TMP_Text reviveButtonLabel;  // 按钮上的"免费复活"标签

    [Header("按钮")]
    [SerializeField] private Button reviveButton;     // 看广告
    [SerializeField] private Button skipButton;       // 放弃

    private ReviveManager reviveManager;

    void Awake()
    {
        reviveManager = FindAnyObjectByType<ReviveManager>();
    }

    /// <summary>弹出面板</summary>
    public void Show(int remainingRevives)
    {
        gameObject.SetActive(true);

        // 文字
        if (titleText != null)
            titleText.text = "Watch ad to revive?";
        if (remainingText != null)
            remainingText.text = remainingRevives + "/3 left";
        if (reviveButtonLabel != null)
            reviveButtonLabel.text = "Free Revive";

        // 绑定按钮（每次 Show 都重置状态）
        if (reviveButton != null)
        {
            reviveButton.interactable = true;
            reviveButton.onClick.RemoveAllListeners();
            reviveButton.onClick.AddListener(OnReviveClicked);
        }
        if (skipButton != null)
        {
            skipButton.interactable = true;
            skipButton.onClick.RemoveAllListeners();
            skipButton.onClick.AddListener(OnSkipClicked);
        }
    }

    /// <summary>关闭面板</summary>
    public void Hide()
    {
        gameObject.SetActive(false);
    }

    void OnReviveClicked()
    {
        // 禁用按钮，防止连点
        if (reviveButton != null) reviveButton.interactable = false;
        if (skipButton != null) skipButton.interactable = false;

        if (reviveManager == null)
        {
            reviveManager = FindAnyObjectByType<ReviveManager>();
            if (reviveManager == null) { OnSkipClicked(); return; }
        }

        reviveManager.RequestRevive(success =>
        {
            if (success)
                reviveManager.DoRevive();
            else
                reviveManager.SkipRevive();
        });
    }

    void OnSkipClicked()
    {
        if (reviveManager == null)
        {
            reviveManager = FindAnyObjectByType<ReviveManager>();
            if (reviveManager == null) return;
        }
        reviveManager.SkipRevive();
    }
}
