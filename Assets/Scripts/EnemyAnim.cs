using UnityEngine;

/// <summary>
/// 敌人精灵动画 — 状态由 EnemyChaser 驱动。
/// 挂 Enemy/Tank/Boss 预制体上。
/// </summary>
public class EnemyAnim : MonoBehaviour
{
    [SerializeField] private Sprite[] idleFrames;
    [SerializeField] private Sprite[] walkFrames;
    [SerializeField] private Sprite[] attackFrames;     // Boss攻击帧
    [SerializeField] private Sprite[] deathFrame;
    [SerializeField] private float walkFPS = 10f;
    [SerializeField] private float attackDuration = 1.2f;   // 1.2秒够看清
    [SerializeField] private float deathDuration = 0.5f; // 死亡帧留多久再关

    private SpriteRenderer sr;
    private EnemyChaser enemy;
    private Rigidbody2D rb;
    private Sprite[] currentFrames;
    private int frameIndex;
    private float frameTimer;
    private bool dead;
    private float deadTimer;
    private bool attacking;
    private float attackTimer;
    private Vector3 baseScale;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        enemy = GetComponent<EnemyChaser>();
        rb = GetComponent<Rigidbody2D>();
        baseScale = transform.localScale;
    }

    void OnEnable()
    {
        dead = false;
        attacking = false;
        currentFrames = null;  // 强制下次 SwitchFrames 重新初始化
        frameIndex = 0;
        frameTimer = 0f;
        attackTimer = Random.Range(2f, 4f);
        if (rb != null) rb.simulated = true;
        var col = GetComponent<Collider2D>();
        if (col != null) col.enabled = true;
        // 初始显示 idle
        if (idleFrames != null && idleFrames.Length > 0)
            sr.sprite = idleFrames[0];
    }

    void Update()
    {
        if (dead) return;

        // 死了——立刻回池，死亡帧来不及播（以后加）
        if (enemy != null && enemy.IsDead) return;

        // 侧身朝向：面朝移动方向（美术朝右，向左移动则翻转）
        if (rb != null && sr != null && Mathf.Abs(rb.linearVelocity.x) > 0.1f)
            sr.flipX = rb.linearVelocity.x < 0f;

        // 攻击动画播放中
        if (attacking)
        {
            attackTimer -= Time.deltaTime;
            if (attackTimer <= 0f)
            {
                attacking = false;
                currentFrames = null; // 强制切回走路/待机
            }
            return;
        }

        // 移动还是静止
        bool moving = rb != null && rb.linearVelocity.magnitude > 0.1f;
        if (moving)
            SwitchFrames(walkFrames, walkFPS);
        else
            SwitchFrames(idleFrames, 0f);

        // 逐帧播放
        if (currentFrames == null || currentFrames.Length == 0) return;
        if (moving && currentFrames.Length > 1)
        {
            frameTimer += Time.deltaTime;
            float interval = 1f / walkFPS;
            if (frameTimer >= interval)
            {
                frameTimer -= interval;
                frameIndex = (frameIndex + 1) % currentFrames.Length;
                sr.sprite = currentFrames[frameIndex];
            }
            // 走路明显弹跳+摇摆
            float t = Time.time * walkFPS * Mathf.PI;
            float bounce = 1f + Mathf.Sin(t) * 0.12f;
            transform.localScale = new Vector3(baseScale.x * bounce, baseScale.y / bounce, baseScale.z);
            transform.localRotation = UnityEngine.Quaternion.Euler(0, 0, Mathf.Sin(t * 0.7f) * 4f);
        }
        else
        {
            transform.localScale = baseScale;
            transform.localRotation = UnityEngine.Quaternion.identity;
        }
    }

    /// <summary>由 EnemyChaser 在真正攻击时调用，同步动画</summary>
    public void TriggerAttack()
    {
        if (attackFrames == null || attackFrames.Length == 0) return;
        attacking = true;
        attackTimer = attackDuration;
        ShowFrame(attackFrames, 0);
    }

    void ShowFrame(Sprite[] frames, int idx)
    {
        if (frames != null && frames.Length > idx)
            sr.sprite = frames[idx];
    }

    void SwitchFrames(Sprite[] frames, float fps)
    {
        if (frames == null || frames.Length == 0) return;
        if (frames == currentFrames) return;
        currentFrames = frames;
        frameIndex = 0;
        frameTimer = 0f;
        sr.sprite = frames[0];
    }
}
