using UnityEngine;

/// <summary>
/// 游戏设置 — PlayerPrefs 存取音量/震动。
/// </summary>
public static class GameSettings
{
    const string BGM_KEY   = "Settings_BGM";
    const string SFX_KEY   = "Settings_SFX";
    const string VIB_KEY   = "Settings_Vibration";

    public static float BGMVolume
    {
        get => PlayerPrefs.GetFloat(BGM_KEY, 0.5f);
        set { PlayerPrefs.SetFloat(BGM_KEY, Mathf.Clamp01(value)); ApplyBGM(); }
    }

    public static float SFXVolume
    {
        get => PlayerPrefs.GetFloat(SFX_KEY, 0.7f);
        set { PlayerPrefs.SetFloat(SFX_KEY, Mathf.Clamp01(value)); ApplySFX(); }
    }

    public static bool VibrationOn
    {
        get => PlayerPrefs.GetInt(VIB_KEY, 1) == 1;
        set => PlayerPrefs.SetInt(VIB_KEY, value ? 1 : 0);
    }

    // ── 应用设置 ──
    static void ApplyBGM()
    {
        var bgms = Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None);
        foreach (var src in bgms)
        {
            if (src.loop && src.clip != null && src.clip.name.StartsWith("BGM"))
                src.volume = BGMVolume;
        }
    }

    static void ApplySFX()
    {
        var player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            var src = player.GetComponent<AudioSource>();
            if (src != null) src.volume = SFXVolume;
        }
    }

    /// <summary>游戏启动时调用一次</summary>
    public static void Init()
    {
        ApplyBGM();
        ApplySFX();
    }

    /// <summary>保存所有设置</summary>
    public static void Save()
    {
        PlayerPrefs.Save();
        ApplyBGM();
        ApplySFX();
    }
}
