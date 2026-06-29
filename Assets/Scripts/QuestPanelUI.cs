using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 任务面板 — 每日任务进度 + 领奖 + 每日碎片领取。
/// </summary>
public class QuestPanelUI : MonoBehaviour
{
    [SerializeField] private TMP_Text contentText;
    [SerializeField] private TMP_Text goldText;
    [SerializeField] private TMP_Text fragmentText;
    [SerializeField] private Button[] claimBtns = new Button[3];   // 领任务奖励
    [SerializeField] private Button[] adFragBtns = new Button[3];   // 领碎片

    private DailyQuest[] quests;

    void OnEnable() { Refresh(); }

    void Start()
    {
        for (int i = 0; i < 3; i++)
        {
            int idx = i;
            if (claimBtns[i] != null)
                claimBtns[i].onClick.AddListener(() => TryClaim(idx));
            if (adFragBtns[i] != null)
                adFragBtns[i].onClick.AddListener(() => ClaimFrag(idx));
        }
    }

    void ClaimFrag(int index)
    {
        EquipmentManager em = EquipmentManager.Instance;
        if (em == null) return;
        em.GetAdFragmentReward(index);
        Refresh();
    }

    void TryClaim(int index)
    {
        if (quests == null || index >= quests.Length) return;
        if (quests[index].state != QuestState.Completed) return;

        int reward = DailyQuestData.ClaimReward(index);
        if (reward > 0)
        {
            PlayerPrefs.SetInt("Gold", PlayerPrefs.GetInt("Gold", 0) + reward);
            PlayerPrefs.Save();
        }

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

        if (goldText != null) goldText.text = "Gold: " + gold;

        if (contentText == null) return;

        string text = "<b>== Daily Quests ==</b>\n\n";

        for (int i = 0; i < quests.Length; i++)
        {
            var q = quests[i];
            switch (q.state)
            {
                case QuestState.Active:
                    text += string.Format("{0}  {1}/{2}\n", DailyQuestData.GetSlotName(i), q.progress, q.target);
                    if (claimBtns[i] != null) claimBtns[i].gameObject.SetActive(false);
                    break;
                case QuestState.Completed:
                    text += string.Format("<color=#0f0>{0}  Done! +{1}g</color>\n", DailyQuestData.GetSlotName(i), q.reward);
                    if (claimBtns[i] != null) claimBtns[i].gameObject.SetActive(true);
                    break;
                default:
                    text += string.Format("<color=#888>{0}  Claimed</color>\n", DailyQuestData.GetSlotName(i));
                    if (claimBtns[i] != null) claimBtns[i].gameObject.SetActive(false);
                    break;
            }
        }

        // 每日碎片
        EquipmentManager em = EquipmentManager.Instance;
        if (em != null && fragmentText != null)
            fragmentText.text = "Frag: " + em.Fragment;

        text += "\n<b>== Daily Fragments ==</b>\n";
        int[] rewards = { 20, 40, 80 };
        for (int i = 0; i < 3; i++)
        {
            string key = "AdFragment_" + i + "_" + System.DateTime.Now.ToString("yyyyMMdd");
            bool claimed = PlayerPrefs.GetInt(key, 0) == 1;
            text += claimed ? string.Format("<color=#888>Slot{0} Claimed</color>\n", i + 1)
                            : string.Format("<color=#FFD700>Slot{0}  +{1}</color>\n", i + 1, rewards[i]);
            if (adFragBtns[i] != null) adFragBtns[i].gameObject.SetActive(!claimed);
        }

        contentText.text = text;
    }
}
