using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

public class UpgradePanelManager : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Button[] buttons;           // 3 个按钮
    [SerializeField] private TMP_Text[] buttonTexts;          // 3 个文字
    [Header("依次拖入 3 个卡牌图标（Image 放按钮里）")]
    [SerializeField] private Image[] cardIcons;           // 3 个图标（可选）

    private UpgradeData[] currentOptions;
    private System.Action<UpgradeData> onSelected;

    void Awake()
    {
        buttons[0].onClick.AddListener(OnClick0);
        buttons[1].onClick.AddListener(OnClick1);
        buttons[2].onClick.AddListener(OnClick2);
    }

    void OnClick0() { OnClick(0); }
    void OnClick1() { OnClick(1); }
    void OnClick2() { OnClick(2); }

    public void Show(List<UpgradeData> options, System.Action<UpgradeData> callback)
    {
        currentOptions = new UpgradeData[3];
        onSelected = callback;

        for (int i = 0; i < 3; i++)
        {
            currentOptions[i] = options[i];

            // 文字：升级名 + 描述
            buttonTexts[i].text = "<b>" + options[i].upgradeName + "</b>\n" + options[i].description;

            // 图标：如果拖了 Image 字段，就把图标颜色还原
            if (cardIcons != null && i < cardIcons.Length && cardIcons[i] != null)
                cardIcons[i].color = Color.white;
        }

        panel.SetActive(true);
    }

    void OnClick(int index)
    {
        panel.SetActive(false);
        if (onSelected != null)
            onSelected(currentOptions[index]);
    }
}
