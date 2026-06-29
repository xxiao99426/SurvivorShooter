using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

/// <summary>
/// 永久强化面板 UI — 挂在家里的 UpgradePanel 物体上。
/// iconSlots[0..4] 对应 5 个强化项的图标。
/// </summary>
public class PermanentUpgradePanel : MonoBehaviour
{
    [SerializeField] private TMP_Text contentText;
    [SerializeField] private TMP_Text goldText;
    [Header("依次拖入 5 个图标（生命/移速/伤害/弹药/磁铁）")]
    [SerializeField] private Image[] iconSlots;        // 5 个 Image，对应 5 个强化项

    [Header("模板（改文字/格式，保留 {LV0}~{LV4} {NEXT_LV0}~{NEXT_LV4} {COST0}~{COST4}）")]
    [SerializeField] [Multiline(8)] private string templateString =
        "Health  Max HP +1  Lv.{LV0}->{NEXT_LV0}  {COST0} Gold\n\n" +
        "Move Speed  +5%  Lv.{LV1}->{NEXT_LV1}  {COST1} Gold\n\n" +
        "Damage  +10%  Lv.{LV2}->{NEXT_LV2}  {COST2} Gold\n\n" +
        "Ammo  Max Ammo +15%  Lv.{LV3}->{NEXT_LV3}  {COST3} Gold\n\n" +
        "Magnet  Pickup +15%  Lv.{LV4}->{NEXT_LV4}  {COST4} Gold";

    void OnEnable()
    {
        RefreshUI();
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        for (int i = 0; i < PermanentUpgradeConfig.All.Length; i++)
        {
            Key key = i switch
            {
                0 => Key.Digit1, 1 => Key.Digit2, 2 => Key.Digit3,
                3 => Key.Digit4, 4 => Key.Digit5, _ => Key.None
            };
            if (kb[key].wasPressedThisFrame)
            {
                TryBuy(i);
                break;
            }
        }
    }

    void TryBuy(int index)
    {
        var def = PermanentUpgradeConfig.All[index];
        int level = PermanentUpgradeConfig.GetLevel(def.permType);
        if (level >= def.maxLevel) return;

        int cost = def.GetCost(level);
        int gold = PlayerPrefs.GetInt("Gold", 0);
        if (gold < cost) return;

        PlayerPrefs.SetInt("Gold", gold - cost);
        PermanentUpgradeConfig.SetLevel(def.permType, level + 1);
        PlayerPrefs.Save();

        RefreshUI();
    }

    void RefreshUI()
    {
        int gold = PlayerPrefs.GetInt("Gold", 0);
        if (goldText != null)
            goldText.text = "Gold  " + gold;

        // 同步刷新 HomeManager 的金币显示
        HomeManager hm = FindAnyObjectByType<HomeManager>();
        if (hm != null) hm.RefreshGold();

        if (contentText == null) return;

        // 从 templateString 字段（检视面板可改）替换占位符
        // 保留 {LV0}~{LV4} {NEXT_LV0}~{NEXT_LV4} {COST0}~{COST4}
        string text = templateString;
        for (int i = 0; i < PermanentUpgradeConfig.All.Length; i++)
        {
            var def = PermanentUpgradeConfig.All[i];
            int level = PermanentUpgradeConfig.GetLevel(def.permType);
            bool maxed = level >= def.maxLevel;

            string lvText = maxed ? "MAX" : level.ToString();
            string nextLvText = maxed ? "-" : (level + 1).ToString();
            int cost = maxed ? 0 : def.GetCost(level);

            text = text.Replace("{LV" + i + "}", lvText);
            text = text.Replace("{NEXT_LV" + i + "}", nextLvText);
            text = text.Replace("{COST" + i + "}", cost.ToString());

            // 图标颜色
            if (iconSlots != null && i < iconSlots.Length && iconSlots[i] != null)
                iconSlots[i].color = maxed ? new Color(1f, 0.84f, 0f) : Color.white;
        }
        contentText.text = text;
    }
}
