using UnityEngine;

public enum WeaponType { Pistol, Shotgun, SMG, Rifle, Melee, Special, None }

[CreateAssetMenu(fileName = "NewWeapon", menuName = "Game/WeaponData")]
public class WeaponData : ScriptableObject
{
    public string weaponName;      // 武器名字
    public WeaponType weaponType;  // 武器类型
    public int damage;             // 每颗子弹伤害
    public float bulletSpeed = 20f;  // 子弹飞行速度
    public int bulletCount;        // 一次几颗（霰弹枪=5，手枪=1）
    public float fireRate;         // 射击间隔（秒）
    public float spreadAngle;      // 散布角度（0=精准，越大越散）
    public int magazineSize;       // ⚠️ 旧版字段，已废弃——改用 ammoCapacity
    public int maxAmmo;            // ⚠️ 旧版字段，已废弃——改用 ammoCapacity
    public int ammoCapacity;       // 弹药上限（0=无限，手枪/匕首用0）
    public float fireRange;        // 子弹飞多远自动回收

    [Header("特殊弹道")]
    public BulletBehavior bulletBehavior;  // Normal / HomingBounce / Piercing / Explosive
    public int bounceCount;                // 弹射次数（HomingBounce）
    public float bounceRange = 5f;         // 弹射搜索半径（HomingBounce）
    public float homingStrength = 4f;      // 追踪转向速度（HomingBounce）
    public int pierceCount;                // 穿透次数（Piercing）
    public float explosionRadius = 3f;     // 爆炸半径（Explosive）

    [Header("手感 / 后坐（武器层用）")]
    public float recoilKick = 0.15f;       // 开火后坐位移量（霰弹大、冲锋小）
    public float recoilAngle = 6f;         // 开火枪口上抬角度
    public float swayDamping = 10f;        // 瞄准迟滞跟随阻尼（越大越跟手，很大≈瞬间贴死）
    public Sprite barrelSprite;            // 持握枪图（武器层显示；为空则按武器类型回退）
    public float barrelScale = 1f;         // 枪管缩放
    public float barrelRotation = 0f;      // 枪管旋转角度（度）
}
