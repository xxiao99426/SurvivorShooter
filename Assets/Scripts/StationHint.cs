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
        // 找或创建 HintLabel
        Transform t = transform.Find("HintLabel");
        if (t == null)
        {
            var go = new GameObject("HintLabel");
            go.transform.SetParent(transform, false);
            go.AddComponent<TextMeshPro>();
            t = go.transform;
        }
        labelRoot = t;
        basePos = new Vector3(0f, height, 0f);

        // 每次都把检视面板的值同步到 TextMeshPro（改检视面板也能即时生效）
        var tmp = t.GetComponent<TextMeshPro>();
        if (tmp != null)
        {
            tmp.text = label;
            tmp.fontSize = Mathf.Max(fontSize, 3f);
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = new Color(0.18f, 0.89f, 0.9f);
            tmp.fontStyle = FontStyles.Bold;
            if (Application.isPlaying)
            {
                tmp.outlineWidth = 0.22f;
                tmp.outlineColor = new Color32(8, 10, 22, 255);
            }
            tmp.rectTransform.sizeDelta = new Vector2(10f, 2.4f);
        }

        var mr = t.GetComponent<MeshRenderer>();
        if (mr != null) { mr.sortingLayerID = 0; mr.sortingOrder = sortingOrder; }
    }

    void OnDisable()
    {
        // 场景切换时清理动态创建的文字
        if (labelRoot != null && !Application.isPlaying)
            DestroyImmediate(labelRoot.gameObject);
    }

    void OnDestroy()
    {
        if (labelRoot != null)
            Destroy(labelRoot.gameObject);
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
