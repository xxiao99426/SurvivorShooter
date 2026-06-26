using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 中断存档 — 每波清完自动存，主菜单「继续游戏」恢复。
/// 用 JSON 字符串存 PlayerPrefs，一个 key 搞定。
/// </summary>

[System.Serializable]
public class SaveData
{
    public int wave;
    public int gold;
    public int fragment;
    public int health;
    public int maxHealth;
    public int grenade;
    public int[] weaponAmmo;   // 长度5，对应 allWeapons 下标 0-4
    public int[] specAmmo;     // 特殊武器弹药
    public int specIndex;      // 当前特殊武器下标 (-1 = 无)
    public int[] upgrades;     // 长度8，对应 UpgradeType 0-7 的叠层次数
}

public static class GameSaveData
{
    const string KEY = "Game_Save";
    const string ACTIVE_KEY = "Save_Active";

    public static bool Exists => PlayerPrefs.GetInt(ACTIVE_KEY, 0) == 1;

    /// <summary>保存当前状态到 PlayerPrefs</summary>
    public static void Save(int wave, int gold, int fragment, int health, int maxHealth,
        int grenade, Dictionary<WeaponType, int> weaponAmmo,
        Dictionary<int, int> specialAmmo, int specialIndex,
        Dictionary<UpgradeType, int> upgradeStacks)
    {
        SaveData data = new SaveData
        {
            wave      = wave,
            gold      = gold,
            fragment  = fragment,
            health    = health,
            maxHealth = maxHealth,
            grenade   = grenade,
            specIndex = specialIndex,
            weaponAmmo = new int[5],
            specAmmo   = new int[specialAmmo.Count],
            upgrades   = new int[8],
        };

        // 武器弹药（按 allWeapons 下标）
        data.weaponAmmo[0] = weaponAmmo.ContainsKey(WeaponType.Pistol)   ? weaponAmmo[WeaponType.Pistol]   : 0;
        data.weaponAmmo[1] = weaponAmmo.ContainsKey(WeaponType.Shotgun)  ? weaponAmmo[WeaponType.Shotgun]  : 0;
        data.weaponAmmo[2] = weaponAmmo.ContainsKey(WeaponType.SMG)      ? weaponAmmo[WeaponType.SMG]      : 0;
        data.weaponAmmo[3] = weaponAmmo.ContainsKey(WeaponType.Rifle)    ? weaponAmmo[WeaponType.Rifle]    : 0;
        data.weaponAmmo[4] = weaponAmmo.ContainsKey(WeaponType.Melee)    ? weaponAmmo[WeaponType.Melee]    : 0;

        // 特殊武器弹药
        int si = 0;
        foreach (var kv in specialAmmo)
            data.specAmmo[si++] = kv.Value;

        // 升级叠层次数
        for (int i = 0; i < 8; i++)
            data.upgrades[i] = upgradeStacks.ContainsKey((UpgradeType)i) ? upgradeStacks[(UpgradeType)i] : 0;

        string json = JsonUtility.ToJson(data);
        PlayerPrefs.SetString(KEY, json);
        PlayerPrefs.SetInt(ACTIVE_KEY, 1);
        PlayerPrefs.Save();
    }

    /// <summary>读取存档，返回 SaveData。没有存档返回 null。</summary>
    public static SaveData Load()
    {
        if (!Exists) return null;
        string json = PlayerPrefs.GetString(KEY, "");
        if (string.IsNullOrEmpty(json)) return null;
        return JsonUtility.FromJson<SaveData>(json);
    }

    /// <summary>清除存档（新游戏 / 死亡时调用）</summary>
    public static void Clear()
    {
        PlayerPrefs.SetInt(ACTIVE_KEY, 0);
        PlayerPrefs.Save();
    }
}
