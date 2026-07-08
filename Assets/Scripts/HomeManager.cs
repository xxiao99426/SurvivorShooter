using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using TMPro;

public class HomeManager : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float interactRange = 2.5f;
    [SerializeField] private GameObject arsenalPanel;
    [SerializeField] private GameObject upgradePanel;
    [SerializeField] private GameObject questPanel;
    [SerializeField] private GameObject equipmentPanel;
    [SerializeField] private TMP_Text goldText;
    [SerializeField] private Sprite goldCoinIcon;      // 金币图标（拖入 icon_coin）
    [SerializeField] private GameObject[] interactables;
    [SerializeField] private Text hintText;               // 屏幕提示文字

    private Rigidbody2D rb;
    private GameObject openPanel;
    private GameObject nearbyObject;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (goldText != null)
        {
            // 创建金币图标（如果引用了图标且还没创建）
            if (goldCoinIcon != null)
            {
                // 避免重复创建（场景切换导致 Awake 重走）
                Transform existing = goldText.transform.parent.Find("GoldCoinIcon");
                if (existing == null)
                {
                    GameObject iconObj = new GameObject("GoldCoinIcon", typeof(RectTransform), typeof(Image));
                    RectTransform iconRT = iconObj.GetComponent<RectTransform>();
                    iconRT.SetParent(goldText.transform.parent, false);
                    iconRT.SetSiblingIndex(goldText.transform.GetSiblingIndex());
                    iconRT.anchorMin = new Vector2(0, 1);
                    iconRT.anchorMax = new Vector2(0, 1);
                    iconRT.pivot = new Vector2(0, 1);
                    iconRT.anchoredPosition = new Vector2(88, -43);
                    iconRT.sizeDelta = new Vector2(30, 30);

                    Image img = iconObj.GetComponent<Image>();
                    img.sprite = goldCoinIcon;
                    img.preserveAspect = true;
                    img.raycastTarget = false;
                }
            }
            goldText.text = "" + PlayerPrefs.GetInt("Gold", 0);
        }

        if (arsenalPanel != null) arsenalPanel.SetActive(false);
        if (upgradePanel != null) upgradePanel.SetActive(false);
        if (questPanel != null) questPanel.SetActive(false);
        if (equipmentPanel != null) equipmentPanel.SetActive(false);
    }

    void Update()
    {
        // 移动
        var kb = Keyboard.current;
        float h = 0f, v = 0f;
        if (kb != null)
        {
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) h = 1f;
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) h = -1f;
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed) v = 1f;
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed) v = -1f;
        }
        if (openPanel == null)
            rb.linearVelocity = new Vector2(h, v).normalized * moveSpeed;
        else
            rb.linearVelocity = Vector2.zero;

        // 检测最近交互物
        nearbyObject = null;
        float nearest = interactRange;
        foreach (var obj in interactables)
        {
            if (obj == null) continue;
            float d = Vector2.Distance(transform.position, obj.transform.position);
            if (d < nearest) { nearest = d; nearbyObject = obj; }
        }

        // 屏幕提示
        if (hintText != null)
        {
            if (nearbyObject != null && openPanel == null)
                hintText.text = nearbyObject.name;
            else
                hintText.text = "";
        }

        // 触控/鼠标:点击站点直接交互(手游主交互方式)
        bool tapped = false; Vector2 tapPos = Vector2.zero;
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        { tapped = true; tapPos = Touchscreen.current.primaryTouch.position.ReadValue(); }
        else if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        { tapped = true; tapPos = Mouse.current.position.ReadValue(); }
        bool overUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        if (tapped && openPanel == null && !overUI && Camera.main != null)
        {
            Vector2 world = Camera.main.ScreenToWorldPoint(tapPos);
            Collider2D hit = Physics2D.OverlapPoint(world);
            if (hit != null)
                foreach (var obj in interactables)
                    if (obj != null && hit.gameObject == obj) { Interact(obj); break; }
        }

        // F键(键盘回退:走近后按 F)
        if (kb != null && kb.fKey.wasPressedThisFrame)
        {
            if (openPanel != null)
                CloseAllPanels();
            else if (nearbyObject != null)
                Interact(nearbyObject);
        }

        // ESC
        if (kb != null && kb.escapeKey.wasPressedThisFrame && openPanel != null)
            CloseAllPanels();
    }

    void Interact(GameObject obj)
    {
        switch (obj.name)
        {
            case "Door":
                GameSaveData.Clear();
                SceneManager.LoadScene("ShotGame");
                break;
            case "Arsenal": OpenPanel(arsenalPanel); break;
            case "UpgradeStation": OpenPanel(upgradePanel); break;
            case "QuestBoard": OpenPanel(questPanel); break;
            case "EquipmentStation": OpenPanel(equipmentPanel); break;
        }
    }

    void OpenPanel(GameObject panel)
    {
        if (panel == null) return;
        panel.SetActive(true);
        openPanel = panel;
    }

    public void CloseAllPanels()
    {
        if (arsenalPanel != null) arsenalPanel.SetActive(false);
        if (upgradePanel != null) upgradePanel.SetActive(false);
        if (questPanel != null) questPanel.SetActive(false);
        if (equipmentPanel != null) equipmentPanel.SetActive(false);
        openPanel = null;
    }

    /// <summary>给 PermanentUpgradePanel 买完东西后刷新金币显示</summary>
    public void RefreshGold()
    {
        if (goldText != null)
            goldText.text = "" + PlayerPrefs.GetInt("Gold", 0);
    }
}
