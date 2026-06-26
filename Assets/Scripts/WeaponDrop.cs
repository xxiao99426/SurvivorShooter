using UnityEngine;

public class WeaponDrop : MonoBehaviour
{
    [SerializeField] private WeaponType weaponType;
    [SerializeField] private int ammo = 30;
    [SerializeField] private float lifeTime = 15f;
    [SerializeField] private SpriteRenderer glowSprite;       // 发光提示

    private float timer;

    void OnEnable()
    {
        timer = lifeTime;
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            Destroy(gameObject);
            return;
        }

        // 快消失时闪烁
        if (timer < 3f && glowSprite != null)
            glowSprite.enabled = Mathf.FloorToInt(timer * 4f) % 2 == 0;
    }

    // 玩家按F→PlayerController调用此方法
    public void Pickup(PlayerController pc)
    {
        // 特殊武器：走特殊弹药池
        if (weaponType == WeaponType.Special)
        {
            pc.AddSpecialWeapon(0, ammo);
        }
        else
        {
            // 普通武器：补充该类型的弹药
            pc.RefillWeaponAmmo(weaponType, ammo);
        }

        Destroy(gameObject);
    }

    // 设置数据（由刷怪器/掉落逻辑调用）
    public void SetData(WeaponType type, int ammoCount)
    {
        weaponType = type;
        ammo = ammoCount;
    }
}
