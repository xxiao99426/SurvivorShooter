using UnityEngine;

/// <summary>
/// 每日任务数据层 — 静态类，定义任务模板 + PlayerPrefs 读写。
/// PlayerController 上报进度，QuestPanelUI 显示/领奖，都调这里。
/// </summary>

public enum QuestType
{
    KillEnemies,        // 击杀N个敌人
    SurviveWaves,       // 存活N波
    PrimaryKills,       // 主武器击杀
    MeleeKills,         // 近战击杀
    CollectGold         // 收集N金币
}

public enum QuestState
{
    Active,             // 进行中
    Completed,          // 已完成，待领奖
    Claimed             // 已领奖
}

[System.Serializable]
public struct DailyQuest
{
    public QuestType type;
    public int target;        // 本难度下的目标值
    public int reward;        // 奖励金币
    public int progress;      // 当前进度
    public QuestState state;
}

public static class DailyQuestData
{
    // ── 任务模板定义 ──
    [System.Serializable]
    public class Template
    {
        public string name;
        public QuestType type;
        public int[] targets = new int[3];   // 低/中/高 三档目标
        public int[] rewards = new int[3];   // 对应奖励
    }

    public static readonly Template[] Templates = new Template[]
    {
        new Template { name = "Kill Enemies",   type = QuestType.KillEnemies,  targets = new[]{ 30,  60, 100}, rewards = new[]{30, 50, 80} },
        new Template { name = "Survive Waves",   type = QuestType.SurviveWaves, targets = new[]{  5,  10,  15}, rewards = new[]{40, 60, 80} },
        new Template { name = "Primary Kills", type = QuestType.PrimaryKills, targets = new[]{ 15,  30,  50}, rewards = new[]{30, 50, 70} },
        new Template { name = "Melee Kills",   type = QuestType.MeleeKills,  targets = new[]{  5,  10,  20}, rewards = new[]{40, 60, 80} },
        new Template { name = "Collect Gold",   type = QuestType.CollectGold, targets = new[]{ 50, 100, 200}, rewards = new[]{30, 50, 70} },
    };

    // ── PlayerPrefs key ──
    static string Key(int index, string field) => $"Quest_{index}_{field}";

    // ── 每日刷新 ──
    public static bool ShouldRefresh()
    {
        int savedDay = PlayerPrefs.GetInt("Quest_Day", 0);
        int today = System.DateTime.Now.DayOfYear + System.DateTime.Now.Year * 1000;
        return savedDay != today;
    }

    public static void RefreshDailyQuests()
    {
        int today = System.DateTime.Now.DayOfYear + System.DateTime.Now.Year * 1000;
        PlayerPrefs.SetInt("Quest_Day", today);

        for (int i = 0; i < 3; i++)
        {
            int tIdx = Random.Range(0, Templates.Length);
            int diff = Random.Range(0, 3);
            var t = Templates[tIdx];

            PlayerPrefs.SetInt(Key(i, "Type"), (int)t.type);
            PlayerPrefs.SetInt(Key(i, "TIdx"),  tIdx);
            PlayerPrefs.SetInt(Key(i, "Diff"),  diff);
            PlayerPrefs.SetInt(Key(i, "Prog"),  0);
            PlayerPrefs.SetInt(Key(i, "State"), (int)QuestState.Active);
        }
        PlayerPrefs.SetInt("Quest_Bonus", 0); // 重置额外奖励
        PlayerPrefs.Save();
    }

    // ── 读取今日任务 ──
    public static DailyQuest[] GetTodayQuests()
    {
        if (ShouldRefresh())
            RefreshDailyQuests();

        DailyQuest[] quests = new DailyQuest[3];
        for (int i = 0; i < 3; i++)
        {
            int tIdx = PlayerPrefs.GetInt(Key(i, "TIdx"), 0);
            if (tIdx < 0 || tIdx >= Templates.Length) tIdx = 0;

            var t = Templates[tIdx];
            int diff = PlayerPrefs.GetInt(Key(i, "Diff"), 0);

            quests[i] = new DailyQuest
            {
                type     = t.type,
                target   = t.targets[diff],
                reward   = t.rewards[diff],
                progress = PlayerPrefs.GetInt(Key(i, "Prog"), 0),
                state    = (QuestState)PlayerPrefs.GetInt(Key(i, "State"), 0),
            };
        }
        return quests;
    }

    // ── 进度上报（PlayerController 调用）──
    public static void ReportProgress(QuestType type, int amount)
    {
        if (ShouldRefresh())
            RefreshDailyQuests();

        for (int i = 0; i < 3; i++)
        {
            QuestState state = (QuestState)PlayerPrefs.GetInt(Key(i, "State"), 0);
            if (state != QuestState.Active) continue;

            QuestType qType = (QuestType)PlayerPrefs.GetInt(Key(i, "Type"), 0);
            if (qType != type) continue;

            int prog = PlayerPrefs.GetInt(Key(i, "Prog"), 0);
            int target = PlayerPrefs.GetInt(Key(i, "Target"), 0);
            // 注意：target 需要从 Template 读，因为 PlayerPrefs 里没存
            int tIdx = PlayerPrefs.GetInt(Key(i, "TIdx"), 0);
            int diff  = PlayerPrefs.GetInt(Key(i, "Diff"), 0);
            int actualTarget = Templates[tIdx].targets[diff];

            prog += amount;
            if (prog >= actualTarget)
            {
                prog = actualTarget;
                PlayerPrefs.SetInt(Key(i, "State"), (int)QuestState.Completed);
            }
            PlayerPrefs.SetInt(Key(i, "Prog"), prog);
        }
        PlayerPrefs.Save();
    }

    // ── 领奖 ──
    public static int ClaimReward(int index)
    {
        QuestState state = (QuestState)PlayerPrefs.GetInt(Key(index, "State"), 0);
        if (state != QuestState.Completed) return 0;

        int tIdx = PlayerPrefs.GetInt(Key(index, "TIdx"), 0);
        int diff = PlayerPrefs.GetInt(Key(index, "Diff"), 0);
        int reward = Templates[tIdx].rewards[diff];

        PlayerPrefs.SetInt(Key(index, "State"), (int)QuestState.Claimed);
        PlayerPrefs.Save();
        return reward;
    }

    // ── 全完成额外奖励 ──
    public static bool AllThreeClaimed()
    {
        for (int i = 0; i < 3; i++)
        {
            QuestState state = (QuestState)PlayerPrefs.GetInt(Key(i, "State"), 0);
            if (state != QuestState.Claimed) return false;
        }
        return true;
    }

    // ── 模板名（UI用）──
    public static string GetSlotName(int slotIndex)
    {
        int tIdx = PlayerPrefs.GetInt(Key(slotIndex, "TIdx"), 0);
        if (tIdx < 0 || tIdx >= Templates.Length) tIdx = 0;
        return Templates[tIdx].name;
    }
}
