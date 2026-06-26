using UnityEngine;

/// <summary>
/// 广告管理 — 统一激励广告入口。
/// 现在全是假接口，以后接真广告 SDK 只改这一个文件。
/// 挂在场景里的空物体上（和 ReviveManager 同级）。
/// </summary>
public class AdManager : MonoBehaviour
{
    /// <summary>播放激励广告。现在直接回调 true，以后换成 SDK。</summary>
    public static void ShowRewardedAd(System.Action<bool> onComplete)
    {
        // ── 假接口：直接成功 ──
        // 以后改为：拉起激励广告 SDK → 看完 → onComplete(true)
        // 跳过/失败 → onComplete(false)
        onComplete?.Invoke(true);
    }
}
