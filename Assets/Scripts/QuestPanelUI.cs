using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

/// <summary>
/// 任务面板 UI — 挂在家里的 QuestPanel 物体上。
/// 显示今日 3 个任务进度，按数字键 1-3 领奖。
/// </summary>
public class QuestPanelUI : MonoBehaviour
{
    [SerializeField] private Text contentText;
    [SerializeField] private Text goldText;

    private DailyQuest[] quests;

    void OnEnable()
    {
        Refresh();
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        for (int i = 0; i < 3; i++)
        {
            Key key = i switch { 0 => Key.Digit1, 1 => Key.Digit2, 2 => Key.Digit3, _ => Key.None };
            if (kb[key].wasPressedThisFrame)
            {
                TryClaim(i);
                break;
            }
        }
    }

    void TryClaim(int index)
    {
        if (quests == null || index >= quests.Length) return;
        if (quests[index].state != QuestState.Completed) return;

        int reward = DailyQuestData.ClaimReward(index);
        if (reward > 0)
        {
            int savedGold = PlayerPrefs.GetInt("Gold", 0);
            PlayerPrefs.SetInt("Gold", savedGold + reward);
            PlayerPrefs.Save();
        }

        // 检查三个全领完 → 额外奖励（每天一次）
        if (DailyQuestData.AllThreeClaimed() && PlayerPrefs.GetInt("Quest_Bonus", 0) == 0)
        {
            PlayerPrefs.SetInt("Quest_Bonus", 1);
            PlayerPrefs.SetInt("Gold", PlayerPrefs.GetInt("Gold", 0) + 100);
            PlayerPrefs.Save();
        }

        Refresh();
    }

    void Refresh()
    {
        quests = DailyQuestData.GetTodayQuests();
        int gold = PlayerPrefs.GetInt("Gold", 0);

        if (goldText != null)
            goldText.text = "金币: " + gold;

        if (contentText == null) return;

        string text = "<b>== 每日任务 ==</b>\n\n";

        for (int i = 0; i < quests.Length; i++)
        {
            var q = quests[i];
            string statusLine;

            switch (q.state)
            {
                case QuestState.Active:
                    float pct = q.target > 0 ? (float)q.progress / q.target : 0;
                    string bar = MakeBar(pct);
                    statusLine = string.Format("[{0}] {1}  {2}  {3}/{4}\n",
                        i + 1, DailyQuestData.GetSlotName(i), bar, q.progress, q.target);
                    break;

                case QuestState.Completed:
                    statusLine = string.Format("[{0}] {1}  <color=#00FF00>完成! 领 {2} 金币</color>\n",
                        i + 1, DailyQuestData.GetSlotName(i), q.reward);
                    break;

                default: // Claimed
                    statusLine = string.Format("[{0}] {1}  <color=#888888>已领取</color>\n",
                        i + 1, DailyQuestData.GetSlotName(i));
                    break;
            }
            text += statusLine;
        }

        text += "\n<size=12>按 1-3 领奖  |  每天 0 点刷新</size>";
        contentText.text = text;
    }

    string MakeBar(float pct)
    {
        int blocks = Mathf.RoundToInt(pct * 8);
        string filled = new string('█', blocks);
        string empty  = new string('░', 8 - blocks);
        return filled + empty;
    }
}
