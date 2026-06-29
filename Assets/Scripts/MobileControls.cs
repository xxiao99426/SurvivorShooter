using UnityEngine;

/// <summary>
/// 触控输入聚合层。把"两个摇杆 + 动作按钮"的状态暴露给 PlayerController 读,
/// 让"怎么输入(触控)"和"输入后干什么(PlayerController)"解耦。
/// 动作按钮的 onClick 在检视面板里连到这里的 Trigger*();PlayerController 每帧 Consume*()。
/// </summary>
public class MobileControls : MonoBehaviour
{
    [SerializeField] private VirtualJoystick moveStick;  // 左:移动
    [SerializeField] private VirtualJoystick aimStick;   // 右:瞄准 + 按住自动开火

    public bool HasMoveStick => moveStick != null;
    public bool HasAimStick => aimStick != null;

    /// <summary>左摇杆移动向量。</summary>
    public Vector2 Move => moveStick != null ? moveStick.Value : Vector2.zero;
    /// <summary>右摇杆瞄准向量。</summary>
    public Vector2 Aim => aimStick != null ? aimStick.Value : Vector2.zero;
    /// <summary>右摇杆被推动(twin-stick:推动右摇杆即自动开火)。</summary>
    public bool Aiming => aimStick != null && aimStick.IsPressed && aimStick.Value.sqrMagnitude > 0.04f;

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
}
