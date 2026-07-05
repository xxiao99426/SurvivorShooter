using UnityEngine;
using TMPro;

/// <summary>
/// 站点交互提示：在站点上方浮一个霓虹名字标签。
/// 检视面板调参数即时生效，动态创建的标签不保存到场景。
/// </summary>
public class StationHint : MonoBehaviour
{
    [SerializeField] private string label = "";
    [SerializeField] private float offsetX = 0f;       // 水平偏移，负=左移
    [SerializeField] private float height = 1.8f;
    [SerializeField] private float fontSize = 4f;
    [SerializeField] private float bobAmount = 0.18f;
    [SerializeField] private float bobSpeed = 2.2f;
    [SerializeField] private int sortingOrder = 200;

    private Transform labelRoot;
    private Vector3 basePos;

    void OnEnable()
    {
        // 删除可能被意外序列化的旧标签（只删有问题的）
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            var child = transform.GetChild(i);
            if (child.name == "HintLabel")
                DestroyImmediate(child.gameObject);
        }

        var go = new GameObject("HintLabel");
        go.hideFlags = HideFlags.DontSave;
        go.transform.SetParent(transform, false);
        go.AddComponent<TextMeshPro>();
        labelRoot = go.transform;
        basePos = new Vector3(offsetX, height, 0f);

        var tmp = go.GetComponent<TextMeshPro>();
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

        var mr = go.GetComponent<MeshRenderer>();
        if (mr != null) { mr.sortingLayerID = 0; mr.sortingOrder = sortingOrder; }
    }

    void Update()
    {
        if (labelRoot == null) return;

        Vector3 ps = transform.lossyScale;
        labelRoot.localScale = new Vector3(1f / ps.x, 1f / ps.y, 1f / ps.z);

        float bob = Mathf.Sin(Time.unscaledTime * bobSpeed) * bobAmount;
        labelRoot.localPosition = basePos + new Vector3(0f, bob, 0f);
    }
}
