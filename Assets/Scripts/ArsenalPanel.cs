using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>军械库——解锁/试用特殊枪。3把枪+碎片余额。</summary>
public class ArsenalPanel : MonoBehaviour
{
    [Header("面板")]
    public Vector2 panelSize = new Vector2(320, 0); // 0=自动高度
    public float rowHeight = 60;
    public float iconSize = 48;

    [Header("UI引用")]
    [SerializeField] private TMP_Text fragmentText;
    [SerializeField] private Sprite[] weaponSprites; // 穿透/追踪/爆炸
    [SerializeField] private Image[] weaponIcons;   // 3个
    [SerializeField] private TMP_Text[] weaponNames;    // 3个
    [SerializeField] private TMP_Text[] weaponPrices;   // 3个
    [SerializeField] private Button[] weaponRows;   // 3个——点整行弹出购买/试用
    [SerializeField] private GameObject buyTrialPopup;
    [SerializeField] private Button popupBuyBtn;
    [SerializeField] private Button popupTrialBtn;
    [SerializeField] private TMP_Text popupTitle;

    [Header("武器配置（在检视面板调）")]
    [SerializeField] private int[] prices = { 200, 300, 400 };
    [SerializeField] private int[] waves  = { 10, 20, 30 };
    [SerializeField] private string[] names = { "Pierce Rifle", "Homing Gun", "Explosive Bow" };
    private int selectedWeapon = -1;

#if UNITY_EDITOR
    [ContextMenu("应用尺寸")]
    void ApplySizesEditor() { ApplySizes(); RefreshEditor(); }
#endif

    void RefreshEditor()
    {
        if (weaponNames == null || weaponPrices == null || weaponIcons == null) return;
        for (int i = 0; i < 3 && i < names.Length && i < prices.Length; i++)
        {
            if (i < weaponNames.Length && weaponNames[i] != null)
                weaponNames[i].text = names[i];
            if (i < weaponPrices.Length && weaponPrices[i] != null)
                weaponPrices[i].text = prices[i] + " frag";
        }
        ApplySizes();
    }

    void ApplySizes()
    {
        if (weaponRows == null) return;
        for (int i = 0; i < weaponRows.Length; i++)
        {
            if (weaponRows[i] == null) continue;
            weaponRows[i].GetComponent<RectTransform>().sizeDelta = new Vector2(0, rowHeight);
            var icon = weaponRows[i].transform.Find("Icon");
            if (icon != null) icon.GetComponent<RectTransform>().sizeDelta = new Vector2(iconSize, iconSize);
        }
    }

    void OnEnable() { Refresh(); }

    void Start()
    {
        var rt = GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(panelSize.x, panelSize.y > 0 ? panelSize.y : rt.sizeDelta.y);
        ApplySizes();

        for (int i = 0; i < weaponRows.Length; i++)
        {
            if (weaponRows[i] == null) continue;
            int idx = i;
            weaponRows[i].onClick.AddListener(() => OnWeaponRow(idx));
        }
        if (popupBuyBtn != null) popupBuyBtn.onClick.AddListener(BuyWeapon);
        if (popupTrialBtn != null) popupTrialBtn.onClick.AddListener(TrialWeapon);
        if (buyTrialPopup != null) buyTrialPopup.SetActive(false);
    }

    void Refresh()
    {
        EquipmentManager em = EquipmentManager.Instance;
        if (em == null) return;

        int maxWave = PlayerPrefs.GetInt("MaxWave", 0);
        fragmentText.text = "Shards: " + em.Fragment;

        var sprites = weaponSprites;

        for (int i = 0; i < 3; i++)
        {
            bool owned = IsOwned(i);
            if (weaponIcons[i] != null) weaponIcons[i].sprite = sprites[i];
            if (weaponIcons[i] != null) weaponIcons[i].color = owned ? Color.white : new Color(0.3f, 0.3f, 0.3f);
            if (weaponNames[i] != null) weaponNames[i].text = names[i];
            if (weaponPrices[i] != null)
            {
                if (owned)
                    weaponPrices[i].text = "Owned";
                else if (maxWave >= waves[i])
                    weaponPrices[i].text = prices[i] + " Shards";
                else
                    weaponPrices[i].text = "Unlock @W" + waves[i];
            }
        }
    }

    void OnWeaponRow(int i)
    {
        int maxWave = PlayerPrefs.GetInt("MaxWave", 0);
        if (IsOwned(i)) return;
        if (maxWave < waves[i]) return;

        selectedWeapon = i;
        popupTitle.text = names[i] + " - " + prices[i] + " Shards";
        popupBuyBtn.interactable = EquipmentManager.Instance.Fragment >= prices[i];
        buyTrialPopup.SetActive(true);
    }

    void BuyWeapon()
    {
        if (selectedWeapon < 0) return;
        EquipmentManager em = EquipmentManager.Instance;
        if (!em.SpendFragment(prices[selectedWeapon])) return;
        PlayerPrefs.SetInt("WeaponUnlock_" + selectedWeapon, 1);
        PlayerPrefs.Save();
        buyTrialPopup.SetActive(false);
        Refresh();
    }

    void TrialWeapon()
    {
        if (selectedWeapon < 0) return;
        AdManager.ShowRewardedAd(success =>
        {
            if (success)
            {
                PlayerPrefs.SetInt("TrialWeapon", selectedWeapon);
                PlayerPrefs.SetInt("TrialWeapon_Active", 1);
            }
        });
        buyTrialPopup.SetActive(false);
    }

    bool IsOwned(int i) => PlayerPrefs.GetInt("WeaponUnlock_" + i, 0) == 1;
    public static bool IsSpecialWeaponUnlocked(int i) => PlayerPrefs.GetInt("WeaponUnlock_" + i, 0) == 1;
}
