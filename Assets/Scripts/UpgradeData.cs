using UnityEngine;

// 升级类型
public enum UpgradeType
{
    FireRate,       // 射速
    Damage,         // 伤害
    BulletCount,    // 弹丸数
    Spread,         // 散布（越小越准）
    MoveSpeed,      // 移速
    MaxHealth,      // 最大血量
    MagnetRange,    // 拾取范围
    MaxAmmo         // 最大弹药
}

[CreateAssetMenu(fileName = "NewUpgrade", menuName = "Game/UpgradeData")]
public class UpgradeData : ScriptableObject
{
    public string upgradeName;       // "急速射击"
    public string description;       // "射速 ×1.15"
    public UpgradeType upgradeType;
    public float multiplier = 1f;    // 叠乘倍数（射速/伤害/移速/磁铁/弹药用）
    public int intBonus;             // 整数加成（弹丸数+1、血量+2用）
}
