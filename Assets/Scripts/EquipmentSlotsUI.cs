using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>装备槽+道具商店。3槽+3道具卡片。</summary>
public class EquipmentSlotsUI : MonoBehaviour
{
    [Header("面板")]
    [SerializeField] private Vector2 panelSize = new Vector2(320, 0);
    [SerializeField] private float slotSize = 72;
    [SerializeField] private float itemIconSize = 48;
    [SerializeField] private float cardWidth = 96;

    [Header("碎片+槽位")]
    [SerializeField] private TMP_Text fragmentText;
    [SerializeField] private Sprite[] itemSprites;   // 手雷/弹药/急救
    [SerializeField] private Image[] slotFrames;  // 3
    [SerializeField] private Image[] slotIcons;   // 3
    [SerializeField] private Button[] slotBtns;   // 3

    [Header("道具卡片")]
    [SerializeField] private Image[] itemIcons;       // 3
    [SerializeField] private TMP_Text[] itemPrices;       // 3
    [SerializeField] private TMP_Text[] itemCounts;       // 3
    [SerializeField] private Button[] itemBuyBtns;    // 3
    [SerializeField] private Button[] itemAdBtns;     // 3

    [Header("选择弹窗")]
    [SerializeField] private GameObject pickerPopup;
    [SerializeField] private Button pickerGrenade;
    [SerializeField] private Button pickerAmmo;
    [SerializeField] private Button pickerMedkit;
    [SerializeField] private Button pickerUnequip;

    private int selSlot = -1;
    private ItemType[] types = { ItemType.Grenade, ItemType.AmmoBox, ItemType.Medkit };

    void OnEnable() { Refresh(); }
#if UNITY_EDITOR
    [ContextMenu("应用尺寸")]
    void ApplySizesEditor() { ApplySizes(); }
#endif

    void ApplySizes()
    {
        if (slotFrames != null)
            for (int i = 0; i < slotFrames.Length && i < 3; i++)
                if (slotFrames[i] != null) slotFrames[i].rectTransform.sizeDelta = new Vector2(slotSize, slotSize);
        if (itemIcons != null)
            for (int i = 0; i < itemIcons.Length && i < 3; i++)
                if (itemIcons[i] != null) itemIcons[i].rectTransform.sizeDelta = new Vector2(itemIconSize, itemIconSize);
        if (itemBuyBtns != null)
            for (int i = 0; i < itemBuyBtns.Length && i < 3; i++)
                if (itemBuyBtns[i] != null) itemBuyBtns[i].GetComponent<RectTransform>().sizeDelta = new Vector2(cardWidth - 16, 28);
    }

    void Start()
    {
        var rt = GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(panelSize.x, panelSize.y > 0 ? panelSize.y : rt.sizeDelta.y);
        ApplySizes();

        for (int i = 0; i < 3; i++)
        {
            int idx = i;
            slotBtns[i].onClick.AddListener(() => OnSlot(idx));
            itemBuyBtns[i].onClick.AddListener(() => BuyItem(idx));
            if (itemAdBtns != null && i < itemAdBtns.Length && itemAdBtns[i] != null)
                itemAdBtns[i].onClick.AddListener(() => AdGetItem(idx));
        }
        pickerGrenade.onClick.AddListener(() => Pick(0));
        pickerAmmo.onClick.AddListener(() => Pick(1));
        pickerMedkit.onClick.AddListener(() => Pick(2));
        pickerUnequip.onClick.AddListener(() => Pick(-1));
        pickerPopup.SetActive(false);
    }

    void Refresh()
    {
        EquipmentManager em = EquipmentManager.Instance;
        if (em == null) return;

        fragmentText.text = "Shards: " + em.Fragment;

        var sprites = itemSprites;

        // 槽位
        for (int i = 0; i < 3; i++)
        {
            if (slotFrames[i] == null) continue;
            if (em.IsSlotOpen(i))
            {
                int itemId = em.EquippedItem(i);
                if (slotIcons[i] != null)
                {
                    slotIcons[i].sprite = itemId >= 0 ? sprites[itemId] : null;
                    slotIcons[i].color = itemId >= 0 ? Color.white : Color.clear;
                }
                slotFrames[i].color = new Color(0.08f, 0.08f, 0.15f, 0.7f);
            }
            else
            {
                if (slotIcons[i] != null)
                {
                    slotIcons[i].sprite = em.GetLockIcon();
                    slotIcons[i].color = new Color(0.3f, 0.3f, 0.3f);
                }
                slotFrames[i].color = new Color(0.05f, 0.05f, 0.08f, 0.5f);
            }
        }

        // 道具
        for (int i = 0; i < 3; i++)
        {
            var d = em.GetItemData(types[i]);
            if (itemIcons[i] != null) itemIcons[i].sprite = sprites[i];
            if (itemPrices[i] != null) itemPrices[i].text = d.price + " Shards";
            if (itemBuyBtns[i] != null)
            {
                bool owned = (types[i] == ItemType.Grenade && em.HasGrenade);
                itemBuyBtns[i].interactable = !owned && em.Fragment >= d.price;
            }
            if (itemCounts[i] != null)
            {
                if (types[i] == ItemType.Grenade)
                    itemCounts[i].text = em.HasGrenade ? "Owned" : "";
                else if (types[i] == ItemType.AmmoBox)
                    itemCounts[i].text = "×" + em.AmmoBoxCount;
                else
                    itemCounts[i].text = "×" + em.MedkitCount;
            }
        }
    }

    void OnSlot(int i)
    {
        if (!EquipmentManager.Instance.IsSlotOpen(i)) return;
        selSlot = i;
        pickerPopup.SetActive(true);
    }

    void Pick(int itemId)
    {
        EquipmentManager.Instance.Equip(selSlot, itemId);
        pickerPopup.SetActive(false);
        Refresh();
    }

    void BuyItem(int i) { EquipmentManager.Instance.BuyItem(types[i]); Refresh(); }
    void AdGetItem(int i)
    {
        AdManager.ShowRewardedAd(success =>
        {
            if (success) { EquipmentManager.Instance.AdGetItem(types[i]); Refresh(); }
        });
    }
}
