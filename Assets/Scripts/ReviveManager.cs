using UnityEngine;

/// <summary>
/// 复活管理：次数 + 假广告接口 + 执行复活。
/// 挂在 ShotGame 场景的一个空物体上。
/// </summary>
public class ReviveManager : MonoBehaviour
{
    [SerializeField] private int maxRevives = 3;
    private int remainingRevives;

    // UI 引用（第3步挂 RevivePanel 预制体）
    [SerializeField] private GameObject revivePanel;
    private RevivePanelUI revivePanelUI;  // 缓存，Awake 里拿

    // 暂存：死的时候记下结算数据，复活失败/跳过才真结算
    private System.Action pendingSettlement;

    void Awake()
    {
        remainingRevives = maxRevives;
        if (revivePanel != null)
            revivePanelUI = revivePanel.GetComponent<RevivePanelUI>();
    }

    public int RemainingRevives => remainingRevives;

    /// <summary>
    /// 玩家死了。由 PlayerController.Die() 调用。
    /// 返回 true = 弹出复活面板（拦截了结算）
    /// 返回 false = 没次数了，直接结算
    /// </summary>
    public bool TryOfferRevive()
    {
        if (remainingRevives <= 0) return false;
        if (revivePanelUI == null) return false;  // 没面板 = 不能复活，走结算

        // 先暂停
        Time.timeScale = 0f;

        // 弹出复活面板
        revivePanelUI.Show(remainingRevives);

        return true;
    }

    /// <summary>
    /// 玩家点了"观看广告复活"。调统一广告接口。
    /// </summary>
    public void RequestRevive(System.Action<bool> onComplete)
    {
        if (remainingRevives <= 0)
        {
            onComplete?.Invoke(false);
            return;
        }

        AdManager.ShowRewardedAd(success =>
        {
            if (success)
            {
                remainingRevives--;
                onComplete?.Invoke(true);
            }
            else
            {
                onComplete?.Invoke(false);
            }
        });
    }

    /// <summary>
    /// 执行复活：回满血、恢复时间、关面板。
    /// </summary>
    public void DoRevive()
    {
        PlayerController player = FindAnyObjectByType<PlayerController>();
        if (player != null)
            player.Revive();

        Time.timeScale = 1f;

        if (revivePanelUI != null)
            revivePanelUI.Hide();
    }

    /// <summary>
    /// 玩家跳过复活。走正常结算。
    /// </summary>
    public void SkipRevive()
    {
        if (revivePanelUI != null)
            revivePanelUI.Hide();

        pendingSettlement?.Invoke();
        pendingSettlement = null;
    }

    /// <summary>
    /// PlayerController.Die() 在弹出复活塞后，把结算逻辑委托过来。
    /// 复活失败/跳过时由这里触发。
    /// </summary>
    public void SetPendingSettlement(System.Action settlement)
    {
        pendingSettlement = settlement;
    }
}
