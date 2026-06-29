using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// 屏幕虚拟摇杆。拖动手柄(knob),输出 -1..1 归一化向量。
/// 移动摇杆、瞄准摇杆各挂一个。只负责"读触控 → 出向量",不关心向量拿去干什么。
/// </summary>
public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [SerializeField] private RectTransform background;  // 底盘(不填则用自身)
    [SerializeField] private RectTransform knob;        // 手柄
    [SerializeField] private float radius = 90f;        // 手柄最大位移(像素，参考分辨率下)

    /// <summary>归一化方向(-1..1)，松手为零。</summary>
    public Vector2 Value { get; private set; }
    /// <summary>是否正被按住。</summary>
    public bool IsPressed { get; private set; }

    void Awake()
    {
        if (background == null) background = GetComponent<RectTransform>();
    }

    public void OnPointerDown(PointerEventData e)
    {
        IsPressed = true;
        OnDrag(e);
    }

    public void OnDrag(PointerEventData e)
    {
        Vector2 local;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                background, e.position, e.pressEventCamera, out local))
            return;

        Vector2 v = local / radius;
        if (v.sqrMagnitude > 1f) v = v.normalized;
        Value = v;
        if (knob != null) knob.anchoredPosition = v * radius;
    }

    public void OnPointerUp(PointerEventData e)
    {
        IsPressed = false;
        Value = Vector2.zero;
        if (knob != null) knob.anchoredPosition = Vector2.zero;
    }
}
