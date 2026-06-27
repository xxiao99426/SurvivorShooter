using UnityEngine;

/// <summary>
/// 游戏全局配置——所有可调参数集中管理。
/// 创建：右键 Project → Create → Game → GameConfig
/// </summary>
[CreateAssetMenu(fileName = "GameConfig", menuName = "Game/GameConfig")]
public class GameConfig : ScriptableObject
{
    [Header("—— 特殊枪 ——")]
    public WeaponEntry[] weapons = new WeaponEntry[] {
        new WeaponEntry { name = "Pierce Rifle",  price = 200, waveRequired = 10 },
        new WeaponEntry { name = "Homing Gun",   price = 300, waveRequired = 20 },
        new WeaponEntry { name = "Explosive Bow", price = 400, waveRequired = 30 },
    };

    [Header("—— 道具 ——")]
    public int grenadePrice = 160;
    public int grenadePerBattle = 3;
    public int ammoBoxPrice = 20;
    public int medkitPrice = 30;

    [Header("—— 槽位 ——")]
    public int permanentSlots = 1;
    public int adSlots = 2;

    [Header("—— 广告碎片 ——")]
    public int[] adFragmentRewards = { 20, 40, 80 };

    [Header("—— 呼叫支援 ——")]
    public int airStrikeMaxUses = 3;
    public int airStrikeCooldownWaves = 5;
    public float airStrikeBossDamage = 0.2f;
    public float airStrikeFlashDuration = 0.3f;
    public float airStrikeFadeDuration = 0.2f;
}

[System.Serializable]
public class WeaponEntry
{
    public string name;
    public int price;
    public int waveRequired;
}
