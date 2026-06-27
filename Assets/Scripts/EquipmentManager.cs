using UnityEngine;

/// <summary>
/// 装备系统总管——碎片余额 / 道具持有 / 槽位解锁 / 战前配置。
/// 挂在 Home 场景 Canvas 上（单例）。
/// </summary>
public class EquipmentManager : MonoBehaviour
{
    public static EquipmentManager Instance;

    [Header("道具数据")]
    [SerializeField] private ItemData grenadeData;
    [SerializeField] private ItemData ammoBoxData;
    [SerializeField] private ItemData medkitData;

    [Header("图标")]
    [SerializeField] private Sprite lockIcon;
    [SerializeField] private Sprite adIcon;

    [Header("广告解锁槽位")]
    [SerializeField] private int permanentSlots = 1;   // 默认永久开几个
    [SerializeField] private int adSlots = 2;          // 看广告临时开几个

    private int slot2Ad;   // 槽2：0=锁 / 1=广告开（本次）
    private int slot3Ad;   // 槽3：同上
    private int[] equipped = new int[3]; // 每个槽装的道具：0=手雷 1=弹药箱 2=急救包 -1=空

    // ── 道具持有 ──
    public bool HasGrenade { get; private set; }         // 手雷永久
    public int AmmoBoxCount { get; private set; }        // 弹药箱存量
    public int MedkitCount { get; private set; }         // 急救包存量

    // ── 碎片 ──
    public int Fragment
    {
        get => PlayerPrefs.GetInt("Fragment", 0);
        set => PlayerPrefs.SetInt("Fragment", value);
    }

    public bool SpendFragment(int amount)
    {
        if (Fragment < amount) return false;
        Fragment -= amount;
        return true;
    }

    public void AddFragment(int amount)
    {
        Fragment += amount;
    }

    void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else { Destroy(gameObject); return; }

        Load();
    }

    void Load()
    {
        HasGrenade   = PlayerPrefs.GetInt("HasGrenade", 0) == 1;
        AmmoBoxCount = PlayerPrefs.GetInt("AmmoBoxCount", 0);
        MedkitCount  = PlayerPrefs.GetInt("MedkitCount", 0);

        // 加载装备槽
        equipped[0] = PlayerPrefs.GetInt("Equip0", -1);
        equipped[1] = PlayerPrefs.GetInt("Equip1", -1);
        equipped[2] = PlayerPrefs.GetInt("Equip2", -1);

        // 广告槽位—每局重置
        slot2Ad = 0;
        slot3Ad = 0;
    }

    void Save()
    {
        PlayerPrefs.SetInt("HasGrenade", HasGrenade ? 1 : 0);
        PlayerPrefs.SetInt("AmmoBoxCount", AmmoBoxCount);
        PlayerPrefs.SetInt("MedkitCount", MedkitCount);
        PlayerPrefs.SetInt("Equip0", equipped[0]);
        PlayerPrefs.SetInt("Equip1", equipped[1]);
        PlayerPrefs.SetInt("Equip2", equipped[2]);
        PlayerPrefs.Save();
    }

    // ── 槽位 ──
    public bool IsSlotOpen(int index)
    {
        if (index == 0) return true;              // 永久
        if (index == 1) return slot2Ad == 1;      // 广告临时
        if (index == 2) return slot3Ad == 1;
        return false;
    }

    public void UnlockSlotByAd(int index)
    {
        if (index == 1) slot2Ad = 1;
        if (index == 2) slot3Ad = 1;
    }

    public int EquippedItem(int slot) => (slot >= 0 && slot < 3) ? equipped[slot] : -1;

    /// <summary>装备道具到槽位</summary>
    public void Equip(int slot, int itemId)
    {
        if (slot < 0 || slot >= 3) return;
        if (!IsSlotOpen(slot)) return;
        equipped[slot] = itemId;
        Save();
    }

    // ── 购买 ──
    public bool BuyItem(ItemType type)
    {
        ItemData data = GetItemData(type);
        if (data == null) return false;
        if (Fragment < data.price) return false;
        if (data.isPermanent && type == ItemType.Grenade && HasGrenade) return false; // 已拥有

        Fragment -= data.price;

        if (data.isPermanent)
        {
            if (type == ItemType.Grenade) HasGrenade = true;
        }
        else
        {
            if (type == ItemType.AmmoBox) AmmoBoxCount++;
            if (type == ItemType.Medkit)  MedkitCount++;
        }

        Save();
        return true;
    }

    /// <summary>战斗中消耗一个道具</summary>
    public bool ConsumeItem(ItemType type)
    {
        if (type == ItemType.AmmoBox && AmmoBoxCount > 0)
        {
            AmmoBoxCount--;
            Save();
            return true;
        }
        if (type == ItemType.Medkit && MedkitCount > 0)
        {
            MedkitCount--;
            Save();
            return true;
        }
        return false;
    }

    /// <summary>看广告领碎片（每天3次）</summary>
    public int GetAdFragmentReward(int adIndex)
    {
        // adIndex: 0=20, 1=40, 2=80
        int[] rewards = { 20, 40, 80 };
        if (adIndex < 0 || adIndex >= 3) return 0;

        string key = "AdFragment_" + adIndex + "_" + System.DateTime.Now.ToString("yyyyMMdd");
        if (PlayerPrefs.GetInt(key, 0) == 1) return 0;  // 今天领过了

        int amount = rewards[adIndex];
        Fragment += amount;
        PlayerPrefs.SetInt(key, 1);
        PlayerPrefs.Save();
        return amount;
    }

    /// <summary>看广告免费领一个消耗品</summary>
    public bool AdGetItem(ItemType type)
    {
        if (type == ItemType.AmmoBox) { AmmoBoxCount++; Save(); return true; }
        if (type == ItemType.Medkit)  { MedkitCount++;  Save(); return true; }
        return false;
    }

    // ── 战斗中读取装备 ──
    public int GetGrenadeCount() => HasGrenade ? grenadeData.perBattleCount : 0;

    public bool HasAmmoBoxEquipped()
    {
        for (int i = 0; i < 3; i++)
            if (equipped[i] == 1 && AmmoBoxCount > 0) return true;
        return false;
    }

    public bool HasMedkitEquipped()
    {
        for (int i = 0; i < 3; i++)
            if (equipped[i] == 2 && MedkitCount > 0) return true;
        return false;
    }

    // ── 辅助 ──
    public ItemData GetItemData(ItemType type)
    {
        if (type == ItemType.Grenade)  return grenadeData;
        if (type == ItemType.AmmoBox)  return ammoBoxData;
        if (type == ItemType.Medkit)   return medkitData;
        return null;
    }

    public Sprite GetLockIcon() => lockIcon;
    public Sprite GetAdIcon() => adIcon;
}
