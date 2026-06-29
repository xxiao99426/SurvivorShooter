using UnityEngine;
using TMPro;

/// <summary>
/// 站点交互提示:在站点上方浮一个霓虹名字标签(轻微上下浮动 + 描边),
/// 提示玩家"这里可以点击交互"。挂在每个交互站点(军械库/强化台/任务板/装备站/门)上。
/// 只负责"显示提示",不处理点击(点击由 HomeManager 统一做)。
/// </summary>
public class StationHint : MonoBehaviour
{
    [SerializeField] private string label = "";
    [SerializeField] private float height = 1.8f;       // 标签离站点中心的高度(世界单位)
    [SerializeField] private float fontSize = 4f;
    [SerializeField] private float bobAmount = 0.18f;   // 浮动幅度
    [SerializeField] private float bobSpeed = 2.2f;     // 浮动速度
    [SerializeField] private int sortingOrder = 200;

    private Transform labelRoot;
    private Vector3 basePos;

    void Start()
    {
        var go = new GameObject("HintLabel");
        go.transform.SetParent(transform, false);
        labelRoot = go.transform;
        basePos = new Vector3(0f, height, 0f);
        labelRoot.localPosition = basePos;

        var tmp = go.AddComponent<TextMeshPro>();
        tmp.text = label;
        tmp.fontSize = fontSize;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = new Color(0.18f, 0.89f, 0.9f);          // 霓虹青
        tmp.fontStyle = FontStyles.Bold;
        tmp.outlineWidth = 0.22f;
        tmp.outlineColor = new Color32(8, 10, 22, 255);     // 深描边,背景上清晰
        tmp.rectTransform.sizeDelta = new Vector2(10f, 2.4f);

        var mr = go.GetComponent<MeshRenderer>();
        if (mr != null) { mr.sortingLayerID = 0; mr.sortingOrder = sortingOrder; }
    }

    void Update()
    {
        if (labelRoot == null) return;
        float bob = Mathf.Sin(Time.unscaledTime * bobSpeed) * bobAmount;
        labelRoot.localPosition = basePos + new Vector3(0f, bob, 0f);
    }
}
