using UnityEngine;
using System.Collections.Generic;

public class PlayerUpgrades : MonoBehaviour
{
    // 每种升级叠了几次
    private Dictionary<UpgradeType, int> stacks = new Dictionary<UpgradeType, int>();

    void Awake()
    {
        // 初始全部 0 层
        foreach (UpgradeType t in System.Enum.GetValues(typeof(UpgradeType)))
            stacks[t] = 0;
    }

    public void Apply(UpgradeData data)
    {
        stacks[data.upgradeType]++;

        // 血量升级：立刻回满
        if (data.upgradeType == UpgradeType.MaxHealth)
        {
            PlayerController pc = GetComponent<PlayerController>();
            if (pc != null) pc.ApplyMaxHealthUpgrade();
        }
    }

    /// <summary>存档恢复用：只加叠层，不触发回血等副作用</summary>
    public void ApplyRaw(UpgradeType type)
    {
        stacks[type]++;
    }

    // ── 各属性查询 ──
    public int Stacks(UpgradeType t) { return stacks[t]; }

    public float FireRateMult      => Mathf.Pow(1.15f, stacks[UpgradeType.FireRate]);
    public float DamageMult        => Mathf.Pow(1.2f,  stacks[UpgradeType.Damage]);
    public int   BulletCountBonus  => stacks[UpgradeType.BulletCount];
    public float SpreadMult        => Mathf.Pow(0.7f,  stacks[UpgradeType.Spread]);
    public float MoveSpeedMult     => Mathf.Pow(1.1f,  stacks[UpgradeType.MoveSpeed]);
    public int   MaxHealthBonus    => stacks[UpgradeType.MaxHealth] * 2;
    public float MagnetRangeMult   => Mathf.Pow(1.3f,  stacks[UpgradeType.MagnetRange]);
    public float MaxAmmoMult       => Mathf.Pow(1.2f,  stacks[UpgradeType.MaxAmmo]);
}
