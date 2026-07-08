using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 任务面板 — 每日任务进度 + 领奖 + 每日碎片领取。
/// 3 行任务 UI 由代码动态创建，场景里只需挂好 goldText/fragmentText/adFragBtns。
/// [ExecuteAlways] 让编辑模式也能看到行，方便调位置。
/// </summary>
[ExecuteAlways]
public class QuestPanelUI : MonoBehaviour
{
    [Header("额外信息")]
    [SerializeField] private TMP_Text goldText;
    [SerializeField] private TMP_Text fragmentText;

    [Header("广告碎片按钮")]
    [SerializeField] private Button[] adFragBtns = new Button[3];

    [Header("行布局参数")]
    [SerializeField] private Vector2 rowSize = new Vector2(680, 60);
    [SerializeField] private float rowSpacing = 8f;
    [SerializeField] private float rowStartY = -60f;
    [SerializeField] private float fontSize = 26f;

    private bool created;
    private DailyQuest[] quests;
    private QuestRowUI[] rows = new QuestRowUI[3];

    class QuestRowUI
    {
        public GameObject root;
        public TMP_Text questName;
        public TMP_Text progressText;
        public TMP_Text rewardText;
        public Button claimBtn;
    }

    void OnEnable()
    {
        if (!created) CreateRows();
        if (Application.isPlaying) Refresh();
    }

    void OnDisable()
    {
        // 编辑模式：销毁行以免序列化进场景
        if (!Application.isPlaying && created)
        {
            for (int i = 0; i < rows.Length; i++)
            {
                if (rows[i]?.root != null)
                    DestroyImmediate(rows[i].root);
            }
            created = false;
        }
    }

    void Start()
    {
        for (int i = 0; i < 3; i++)
        {
            int idx = i;
            if (adFragBtns[i] != null)
                adFragBtns[i].onClick.AddListener(() => ClaimFrag(idx));
        }
    }

    void CreateRows()
    {
        if (created) return;
        created = true;
        rows = new QuestRowUI[3];

        for (int i = 0; i < 3; i++)
        {
            var row = new QuestRowUI();
            row.root = new GameObject("QuestRow" + i, typeof(RectTransform));
            row.root.hideFlags = HideFlags.DontSave; // 不序列化到场景
            RectTransform rt = row.root.GetComponent<RectTransform>();
            rt.SetParent(transform, false);
            rt.anchorMin = new Vector2(0.5f, 1);
            rt.anchorMax = new Vector2(0.5f, 1);
            rt.pivot = new Vector2(0.5f, 1);
            rt.sizeDelta = rowSize;
            rt.anchoredPosition = new Vector2(0, rowStartY - i * (rowSize.y + rowSpacing));

            row.questName = MakeLabel(row.root.transform, "QuestName", new Vector2(40, 0),
                new Vector2(300, rowSize.y), "", TextAlignmentOptions.Left, fontSize);

            row.progressText = MakeLabel(row.root.transform, "Progress", new Vector2(380, 0),
                new Vector2(200, rowSize.y * 0.5f), "", TextAlignmentOptions.Right, fontSize * 0.85f);

            row.rewardText = MakeLabel(row.root.transform, "Reward", new Vector2(40, -rowSize.y * 0.5f),
                new Vector2(150, rowSize.y * 0.5f), "", TextAlignmentOptions.Left, fontSize * 0.8f);

            row.claimBtn = MakeButton(row.root.transform, "ClaimBtn", new Vector2(540, -rowSize.y * 0.5f),
                new Vector2(120, rowSize.y * 0.5f - 8), "Claim");
            row.claimBtn.gameObject.SetActive(false);

            rows[i] = row;
        }

        // 编辑模式：填示例文本
        if (!Application.isPlaying)
        {
            string[] samples = { "Kill Enemies", "Survive Waves", "Collect Gold" };
            for (int i = 0; i < 3; i++)
            {
                if (rows[i].questName != null) rows[i].questName.text = samples[i];
                if (rows[i].progressText != null) rows[i].progressText.text = "30/60";
                if (rows[i].rewardText != null) rows[i].rewardText.text = "+30g";
            }
        }
    }

    TMP_Text MakeLabel(Transform parent, string name, Vector2 pos, Vector2 size, string text, TextAlignmentOptions align, float fSize)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        go.hideFlags = HideFlags.DontSave;
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        TMP_Text tmp = go.GetComponent<TMP_Text>();
        tmp.text = text;
        tmp.fontSize = fSize;
        tmp.alignment = align;
        tmp.color = Color.white;
        tmp.raycastTarget = false;

        return tmp;
    }

    Button MakeButton(Transform parent, string name, Vector2 pos, Vector2 size, string label)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        go.hideFlags = HideFlags.DontSave;
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        Image img = go.GetComponent<Image>();
        img.color = new Color(0.2f, 0.5f, 0.2f);

        GameObject labelGo = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        labelGo.hideFlags = HideFlags.DontSave;
        RectTransform lrt = labelGo.GetComponent<RectTransform>();
        lrt.SetParent(rt, false);
        lrt.anchorMin = Vector2.zero;
        lrt.anchorMax = Vector2.one;
        lrt.offsetMin = Vector2.zero;
        lrt.offsetMax = Vector2.zero;

        TMP_Text tmp = labelGo.GetComponent<TMP_Text>();
        tmp.text = label;
        tmp.fontSize = 22;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;

        return go.GetComponent<Button>();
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

        for (int i = 0; i < 3; i++)
        {
            var row = rows[i];
            if (row?.root == null) continue;

            if (i < quests.Length)
            {
                var q = quests[i];
                row.root.SetActive(true);
                if (row.questName != null) row.questName.text = DailyQuestData.GetSlotName(i);

                switch (q.state)
                {
                    case QuestState.Active:
                        row.progressText.text = q.progress + "/" + q.target;
                        row.rewardText.text = "+" + q.reward + "g";
                        row.claimBtn.gameObject.SetActive(false);
                        break;
                    case QuestState.Completed:
                        row.progressText.text = "<color=#0f0>Done!</color>";
                        row.rewardText.text = "+" + q.reward + "g";
                        row.claimBtn.gameObject.SetActive(true);
                        row.claimBtn.interactable = true;
                        break;
                    default:
                        row.progressText.text = "<color=#888>Claimed</color>";
                        row.rewardText.text = "";
                        row.claimBtn.gameObject.SetActive(false);
                        break;
                }
            }
            else
            {
                row.root.SetActive(false);
            }
        }

        // ── 每日碎片 ──
        EquipmentManager em = EquipmentManager.Instance;
        if (em != null && fragmentText != null)
            fragmentText.text = "Frag: " + em.Fragment;

        int[] rewards = { 20, 40, 80 };
        for (int i = 0; i < 3; i++)
        {
            string key = "AdFragment_" + i + "_" + System.DateTime.Now.ToString("yyyyMMdd");
            bool claimed = PlayerPrefs.GetInt(key, 0) == 1;
            if (adFragBtns[i] != null) adFragBtns[i].gameObject.SetActive(!claimed);
        }
    }
}
