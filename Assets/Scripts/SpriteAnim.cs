using UnityEngine;

/// <summary>
/// 精灵帧动画 — 挂 Player 或 Enemy 上，配好帧数组自动切换。
/// </summary>
public class SpriteAnim : MonoBehaviour
{
    [Header("帧（检视面板拖）")]
    [SerializeField] private Sprite[] idleFrames;      // 待机
    [SerializeField] private Sprite[] walkFrames;      // 走路
    [SerializeField] private Sprite[] shootFrames;     // 开枪
    [SerializeField] private Sprite[] deathFrame;      // 死亡（单帧）

    [Header("枪管（攻击帧覆盖手枪）")]
    [SerializeField] private SpriteRenderer barrelRenderer;

    [Header("速度")]
    [SerializeField] private float walkFPS = 6f;       // 走路每秒几帧
    [SerializeField] private float shootDuration = 0.12f; // 开枪帧持续多久后回待机

    private SpriteRenderer sr;
    private PlayerController player;
    private Sprite[] currentFrames;
    private int frameIndex;
    private float frameTimer;
    private bool shooting;
    private float shootTimer;
    private bool dead;
    private bool wasOverrideShoot;      // 这次射击是否临时覆盖了武器图（如刀）

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        player = GetComponent<PlayerController>();
        currentFrames = idleFrames;
    }

    void Update()
    {
        if (dead) return;

        // 死亡（家场景无 PlayerController，跳过）
        if (player != null && player.CurrentHealth <= 0)
        {
            dead = true;
            if (deathFrame.Length > 0)
                sr.sprite = deathFrame[0];
            return;
        }

        // 开枪（播完回待机/走路）
        if (shooting)
        {
            shootTimer -= Time.deltaTime;
            if (shootTimer <= 0f)
            {
                shooting = false;
                // 如果这次是临时覆盖的武器图（如刀），恢复成当前武器的图
                if (wasOverrideShoot && player != null)
                {
                    player.RestoreBarrelSprite();
                }
            }
            return;
        }

        // 状态切换（家场景无 PlayerController，自己读键盘）
        bool isMoving;
        if (player != null)
        {
            isMoving = player.MoveInput.magnitude > 0.1f;
        }
        else
        {
            var kb = UnityEngine.InputSystem.Keyboard.current;
            bool left  = kb != null && (kb.aKey.isPressed || kb.leftArrowKey.isPressed);
            bool right = kb != null && (kb.dKey.isPressed || kb.rightArrowKey.isPressed);
            isMoving = left || right || (kb != null && (kb.wKey.isPressed || kb.sKey.isPressed || kb.upArrowKey.isPressed || kb.downArrowKey.isPressed));
            // 家场景无 PlayerController，自己翻转向
            if (left  && !right) sr.flipX = true;
            if (right && !left)  sr.flipX = false;
        }
        if (isMoving)
            SwitchFrames(walkFrames, walkFPS);
        else
            SwitchFrames(idleFrames, 0f);

        // 逐帧播放
        if (currentFrames == null || currentFrames.Length == 0)
            return;

        frameTimer += Time.deltaTime;
        float interval = currentFrames.Length > 1 && walkFPS > 0f ? 1f / walkFPS : float.MaxValue;

        if (frameTimer >= interval)
        {
            frameTimer -= interval;
            frameIndex = (frameIndex + 1) % currentFrames.Length;
            sr.sprite = currentFrames[frameIndex];
        }
    }

    void SwitchFrames(Sprite[] frames, float fps)
    {
        if (frames == null || frames.Length == 0) return;
        if (frames == currentFrames) return;  // 没变不用切

        currentFrames = frames;
        frameIndex = 0;
        frameTimer = 0f;
        if (frames.Length > 0)
            sr.sprite = frames[0];
    }

    /// <summary>开枪时灰（PlayerController.Fire() 灰）</summary>
    public void TriggerShoot(float duration = -1, Sprite overrideSprite = null)
    {
        if (shootFrames == null || shootFrames.Length == 0) return;
        shooting = true;
        wasOverrideShoot = (overrideSprite != null);
        if (duration > 0) shootTimer = duration;
        else shootTimer = shootDuration;
        sr.sprite = shootFrames[0];

        // 攻击帧：显示武器精灵（可被近战覆盖）
        if (overrideSprite != null && barrelRenderer != null)
        {
            barrelRenderer.sprite = overrideSprite;
            barrelRenderer.enabled = true;
        }
        else if (barrelRenderer != null && barrelRenderer.sprite != null)
        {
            barrelRenderer.enabled = true;
        }
    }
}
