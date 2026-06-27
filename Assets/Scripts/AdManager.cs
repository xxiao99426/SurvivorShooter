using UnityEngine;

/// <summary>
/// 广告管理 — 统一激励广告入口。
/// 现在全是假接口，以后接真广告 SDK 只改这一个文件。
/// </summary>
public class AdManager : MonoBehaviour
{
    public enum AdType
    {
        AirStrike,      // 呼叫支援（已有）
        DoubleReward,   // 结算翻倍（已有）
        TrialWeapon,    // 试用特殊枪
        AdFragment,     // 领碎片
        UnlockSlot,     // 开槽位
        AdGetItem       // 看广告领消耗品
    }

    /// <summary>播放激励广告。假接口：直接成功。</summary>
    public static void ShowRewardedAd(System.Action<bool> onComplete)
    {
        onComplete?.Invoke(true);
    }
}
