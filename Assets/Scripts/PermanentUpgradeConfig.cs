using UnityEngine;

/// <summary>
/// 永久强化静态配置 — 定义有哪些强化、每级费用和加成。
/// 1-5级固定费用（新手友好），6-15级每级×1.5。
/// </summary>
public static class PermanentUpgradeConfig
{
    public enum PermType
    {
        Health,
        MoveSpeed,
        Damage,
        Ammo,
        Magnet
    }

    public static readonly PermDef[] All = new PermDef[]
    {
        new PermDef { name = "Health", permType = PermType.Health,     costs = new[]{ 50, 100, 200, 400, 800 },     bonusPerLevel = 1,     maxLevel = 15, unit = "",  desc = "Max HP +{0}" },
        new PermDef { name = "Move Speed", permType = PermType.MoveSpeed,  costs = new[]{ 50, 100, 200, 400, 800 },     bonusPerLevel = 0.05f, maxLevel = 15, unit = "%", desc = "Move Speed +{0:P0}" },
        new PermDef { name = "Damage", permType = PermType.Damage,     costs = new[]{ 80, 160, 320, 640, 1280 },   bonusPerLevel = 0.1f,  maxLevel = 15, unit = "%", desc = "Damage +{0:P0}" },
        new PermDef { name = "Ammo", permType = PermType.Ammo,       costs = new[]{ 60, 120, 240, 480, 960 },    bonusPerLevel = 0.15f, maxLevel = 15, unit = "%", desc = "Max Ammo +{0:P0}" },
        new PermDef { name = "Magnet", permType = PermType.Magnet,     costs = new[]{ 40, 80,  160, 320, 640 },    bonusPerLevel = 0.15f, maxLevel = 15, unit = "%", desc = "Pickup Range +{0:P0}" },
    };

    public class PermDef
    {
        public string name;
        public PermType permType;
        public int[] costs;          // 1-5级固定费用
        public float bonusPerLevel;
        public int maxLevel;
        public string unit;
        public string desc;

        /// <summary>算任意等级的费用。1-5级读数组，6级起 ×1.5 指数增长。</summary>
        public int GetCost(int currentLevel)
        {
            if (currentLevel < 0 || currentLevel >= maxLevel) return int.MaxValue;
            if (currentLevel < costs.Length)
                return costs[currentLevel];
            // 6级起：costs[4] × 1.5^(level-5)
            float baseCost = costs[costs.Length - 1];
            int extraLevels = currentLevel - costs.Length + 1;
            return Mathf.RoundToInt(baseCost * Mathf.Pow(1.5f, extraLevels));
        }
    }

    // ── PlayerPrefs 读写 ──

    public static int GetLevel(PermType type)
    {
        return PlayerPrefs.GetInt("Perm_" + type, 0);
    }

    public static void SetLevel(PermType type, int level)
    {
        PlayerPrefs.SetInt("Perm_" + type, level);
    }

    /// <summary>返回某类型的总加成值（用于战斗中应用）</summary>
    public static float GetTotalBonus(PermType type)
    {
        int level = GetLevel(type);
        var def = System.Array.Find(All, d => d.permType == type);
        if (def == null) return 0;
        return def.bonusPerLevel * level;
    }
}
