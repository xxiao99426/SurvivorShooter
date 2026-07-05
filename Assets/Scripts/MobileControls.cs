using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 触控输入聚合层。把"两个摇杆 + 动作按钮"的状态暴露给 PlayerController 读,
/// 让"怎么输入(触控)"和"输入后干什么(PlayerController)"解耦。
/// 动作按钮的 onClick 在检视面板里连到这里的 Trigger*();PlayerController 每帧 Consume*()。
/// 编辑器下自动用键盘鼠标模拟(无须切场景或配真机)。
/// </summary>
public class MobileControls : MonoBehaviour
{
    [SerializeField] private VirtualJoystick moveStick;  // 左:移动
    [SerializeField] private VirtualJoystick aimStick;   // 右:瞄准 + 按住自动开火

    public bool HasMoveStick => moveStick != null;
    public bool HasAimStick => aimStick != null;

    /// <summary>左摇杆移动向量。</summary>
    public Vector2 Move => GetMove();
    /// <summary>右摇杆瞄准向量。</summary>
    public Vector2 Aim => GetAim();
    /// <summary>右摇杆被推动(twin-stick:推动右摇杆即自动开火)。</summary>
    public bool Aiming => GetAiming();

    // ── 动作按钮:单次触发,读一次即清(WasPressedThisFrame 语义)──
    private bool dash, melee, grenade, airstrike, switchWeapon, pickup, pause;

    public void TriggerDash()      { dash = true; }
    public void TriggerMelee()     { melee = true; }
    public void TriggerGrenade()   { grenade = true; }
    public void TriggerAirstrike() { airstrike = true; }
    public void TriggerSwitch()    { switchWeapon = true; }
    public void TriggerPickup()    { pickup = true; }
    public void TriggerPause()     { pause = true; }

    public bool ConsumeDash()      { bool v = dash;        dash = false;        return v; }
    public bool ConsumeMelee()     { bool v = melee;       melee = false;       return v; }
    public bool ConsumeGrenade()   { bool v = grenade;     grenade = false;     return v; }
    public bool ConsumeAirstrike() { bool v = airstrike;   airstrike = false;   return v; }
    public bool ConsumeSwitch()    { bool v = switchWeapon; switchWeapon = false; return v; }
    public bool ConsumePickup()    { bool v = pickup;      pickup = false;      return v; }
    public bool ConsumePause()     { bool v = pause;       pause = false;       return v; }

    // ── 输入源选择:有摇杆→触控,编辑器下→键盘 ──
    Vector2 GetMove()
    {
#if UNITY_EDITOR
        var kb = Keyboard.current;
        if (kb == null) return Vector2.zero;
        Vector2 v = Vector2.zero;
        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) v.x = 1f;
        if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) v.x = -1f;
        if (kb.wKey.isPressed || kb.upArrowKey.isPressed) v.y = 1f;
        if (kb.sKey.isPressed || kb.downArrowKey.isPressed) v.y = -1f;
        return v.normalized;
#else
        return moveStick != null ? moveStick.Value : Vector2.zero;
#endif
    }

    Vector2 GetAim()
    {
#if UNITY_EDITOR
        var ms = Mouse.current;
        if (ms == null) return Vector2.zero;
        Vector2 screenCenter = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
        Vector2 dir = ms.position.ReadValue() - screenCenter;
        return dir.sqrMagnitude > 100f ? dir.normalized : Vector2.zero;
#else
        return aimStick != null ? aimStick.Value : Vector2.zero;
#endif
    }

    bool GetAiming()
    {
#if UNITY_EDITOR
        var ms = Mouse.current;
        if (ms == null) return false;
        if (!ms.leftButton.isPressed) return false;
        Vector2 screenCenter = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
        return (ms.position.ReadValue() - screenCenter).sqrMagnitude > 100f;
#else
        return aimStick != null && aimStick.IsPressed && aimStick.Value.sqrMagnitude > 0.04f;
#endif
    }

#if UNITY_EDITOR
    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        // 动作按钮键盘映射（与真机按钮等价的单帧触发）
        if (kb.spaceKey.wasPressedThisFrame)            TriggerDash();
        if (kb.digit1Key.wasPressedThisFrame)            TriggerMelee();
        if (kb.digit2Key.wasPressedThisFrame)            TriggerGrenade();
        if (kb.digit3Key.wasPressedThisFrame)            TriggerAirstrike();
        if (kb.qKey.wasPressedThisFrame)                TriggerSwitch();
        if (kb.eKey.wasPressedThisFrame)                TriggerPickup();
        if (kb.escapeKey.wasPressedThisFrame)            TriggerPause();
    }
#endif
}
