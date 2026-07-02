using UnityEngine;
using TMPro;

/// <summary>
/// 站点交互提示：在站点上方浮一个霓虹名字标签。
/// 挂在站点（军械库/强化台/任务板/装备站/门）上。
/// </summary>
[ExecuteAlways]
public class StationHint : MonoBehaviour
{
    [SerializeField] private string label = "";
    [SerializeField] private float height = 1.8f;
    [SerializeField] private float fontSize = 4f;
    [SerializeField] private float bobAmount = 0.18f;
    [SerializeField] private float bobSpeed = 2.2f;
    [SerializeField] private int sortingOrder = 200;

    private Transform labelRoot;
    private Vector3 basePos;

    void OnEnable()
    {
        // 先找是否已经创建过（不管是 Start 创建还是上次 Enable 创建的）
        Transform existing = transform.Find("HintLabel");
        if (existing != null)
        {
            labelRoot = existing;
            basePos = new Vector3(0f, height, 0f);
            return;
        }

        var go = new GameObject("HintLabel");
        go.transform.SetParent(transform, false);
        go.hideFlags = HideFlags.HideAndDontSave;
        labelRoot = go.transform;
        basePos = new Vector3(0f, height, 0f);
        labelRoot.localPosition = basePos;

        var tmp = go.AddComponent<TextMeshPro>();
        tmp.text = label;
        tmp.fontSize = fontSize;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = new Color(0.18f, 0.89f, 0.9f);
        tmp.fontStyle = FontStyles.Bold;
        if (Application.isPlaying)
        {
            tmp.outlineWidth = 0.22f;
            tmp.outlineColor = new Color32(8, 10, 22, 255);
        }
        tmp.rectTransform.sizeDelta = new Vector2(10f, 2.4f);

        var mr = go.GetComponent<MeshRenderer>();
        if (mr != null) { mr.sortingLayerID = 0; mr.sortingOrder = sortingOrder; }
    }

    void Update()
    {
        if (labelRoot == null) return;

        // 抵消父物体的缩放，文字始终正常大小
        Vector3 ps = transform.lossyScale;
        labelRoot.localScale = new Vector3(1f / ps.x, 1f / ps.y, 1f / ps.z);

        float bob = Mathf.Sin(Time.unscaledTime * bobSpeed) * bobAmount;
        labelRoot.localPosition = basePos + new Vector3(0f, bob, 0f);
    }
}
