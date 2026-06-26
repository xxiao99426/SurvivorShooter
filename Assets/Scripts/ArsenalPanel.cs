using UnityEngine;
using UnityEngine.UI;

public class ArsenalPanel : MonoBehaviour
{
    [SerializeField] private Text contentText;
    [Header("依次拖入 3 个图标（穿透/追踪/爆炸）")]
    [SerializeField] private Image[] iconSlots;

    // 三把特殊武器的解锁条件
    private string[] weaponNames = { "穿透枪", "追踪弹弹枪", "爆炸弩" };
    private string[] conditions  = { "一局存活超过 10 波", "一局存活超过 20 波", "一局存活超过 30 波" };
    private int[]    thresholds  = { 10, 20, 30 };

    void OnEnable()
    {
        Refresh();
    }

    void Refresh()
    {
        if (contentText == null) return;

        int maxWave = PlayerPrefs.GetInt("MaxWave", 0);
        string text = "<b>◆ 军械库</b>\n\n";

        for (int i = 0; i < weaponNames.Length; i++)
        {
            bool unlocked = maxWave >= thresholds[i];

            // 更新图标颜色（解锁→亮色，未解锁→暗色）
            if (iconSlots != null && i < iconSlots.Length && iconSlots[i] != null)
                iconSlots[i].color = unlocked ? Color.white : new Color(0.3f, 0.3f, 0.3f);

            string status;
            string nameColor;
            if (unlocked)
            {
                status = "<color=#00FF00>◆ 已解锁</color>";
                nameColor = "#FFFFFF";
            }
            else
            {
                status = string.Format("<color=#888888>◇ 未解锁（最高 {0}/{1} 波）</color>", maxWave, thresholds[i]);
                nameColor = "#888888";
            }

            text += string.Format(
                "<color={0}>{1}</color>\n{2}  {3}\n\n",
                nameColor, weaponNames[i], conditions[i], status);
        }

        contentText.text = text;
    }
}
