using UnityEngine;

// 敌人状态枚举：巡逻 / 追击
enum EnemyState { Patrol, Chase }

public class EnemyChaser : MonoBehaviour
{
    // ── 数据驱动 ——————————————————
    public EnemyData data;                           // 由池子生成时赋值

    // ── 死亡特效 ——————————————————
    [SerializeField] private GameObject damagePopUpPrefab;
    [SerializeField] private AudioClip deathClip;
    [SerializeField] private float deathShakeStrength = 0.4f;
    [SerializeField] private float deathShakeDuration = 0.12f;
    [SerializeField] private GameObject currencyDropPrefab;      // 金币/碎片预制体
    [SerializeField] private GameObject weaponDropPrefab;         // 武器掉落预制体
    // [SerializeField] private GameObject healthPickupPrefab;    // ⛔ P0已废弃 — 敌人不再掉血包
    // [SerializeField] private GameObject speedPickupPrefab;     // ⛔ P0已废弃
    // [SerializeField] private GameObject invincibilityPickupPrefab; // ⛔ P0已废弃
    [SerializeField] private GameObject enemyBulletPrefab;        // 敌人子弹预制体（Chaser用）
    [SerializeField] private GameObject bossBulletPrefab;         // Boss弹幕预制体
    [SerializeField] private GameObject trackingBulletPrefab;     // Boss追踪球预制体
    [SerializeField] private GameObject areaWarningPrefab;        // 预警圈预制体
    [SerializeField] private float roamRadius = 10f;

    // ── 精英怪 ——————————————————
    public bool isElite;
    private float damageMultiplier = 1f;
    private float speedMultiplier = 1f;
    private float scoreMultiplier = 1f;

    // ── 内部状态 ——————————————————
    private int currentHealth;
    private SpriteRenderer spriteRenderer;        // 缓存（受击白闪）
    private float hitFlashTimer;
    private Color hitFlashBaseColor = Color.white;
    private Rigidbody2D rb;
    private Transform player;
    public EnemyPool pool;
    private EnemyState currentState;
    private Vector2 patrolDirection;
    private float patrolTimer;
    private float attackTimer;                 // 攻击倒计时
    private bool bossPhase2;                   // Boss二阶段
    private bool isDead;                       // 防Die()被同一帧多次调用
    public bool IsDead => isDead;               // 给 EnemyAnim 读
    private enum BossState { Vulnerable, Attacking }
    private BossState bossState;               // Boss当前阶段
    private float bossStateTimer;              // 阶段倒计时
    private int bossCurrentAttack;             // 当前用哪招(0-2)
    private float bossSubTimer;                // 招内子步骤计时
    private int bossAttackStep;                // Boss攻击步骤
    private Vector3 lastPlayerPos;             // 预判射击用
    private int burstCount;                    // 短点射剩余发数
    private float burstTimer;                  // 点射间隔

    // ── 给外部读的（玩家碰撞伤害）——————
    public int ContactDamage => data != null ? Mathf.RoundToInt(data.damage * damageMultiplier) : 1;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindWithTag("Player").transform;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void OnEnable()
    {
        if (data == null) return;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();

        if (data.enemyType == EnemyType.Boss)
        {
            damageMultiplier = 1f;
            speedMultiplier = 1f;
            scoreMultiplier = 1f;
            currentHealth = data.maxHealth;
            transform.localScale = Vector3.one * 1.5f;   // Boss 最大（新美术同画布465px，约1.5×玩家；可调）
            if (sr != null) sr.color = data.tintColor;
        }
        else if (isElite)
        {
            damageMultiplier = 2f;
            speedMultiplier = 1.3f;
            scoreMultiplier = 3f;
            currentHealth = data.maxHealth * 3;
            transform.localScale = Vector3.one * 1.5f;  // 精英1.5x
            if (sr != null) sr.color = Color.white;   // 精英白色
        }
        else
        {
            damageMultiplier = 1f;
            speedMultiplier = 1f;
            scoreMultiplier = 1f;
            currentHealth = data.maxHealth;
            transform.localScale = Vector3.one;

            // 普通颜色从数据读，在编辑器里改
            if (sr != null) sr.color = data.tintColor;
        }

        attackTimer = data.attackCooldown;
        bossPhase2 = false;
        isDead = false;                // 池子复用，重置死亡标记
        bossAttackStep = 0;
        bossState = BossState.Vulnerable;
        bossStateTimer = 0.8f;   // 开局 0.8 秒脆皮窗口
    }

    void Start()
    {
        currentState = EnemyState.Patrol;
        patrolDirection = Random.insideUnitCircle.normalized;
        patrolTimer = 2f;
    }

    void FixedUpdate()
    {
        if (data == null) return;

        // 受击白闪消退
        if (hitFlashTimer > 0f)
        {
            hitFlashTimer -= Time.fixedDeltaTime;
            if (hitFlashTimer <= 0f && spriteRenderer != null)
                spriteRenderer.color = hitFlashBaseColor;
        }

        float distance = Vector2.Distance(player.position, transform.position);

        // ── 射击型：永远追着你打 ──
        if (data.attackType == EnemyAttackType.Shoot)
        {
            // 移动
            if (distance > 2.5f)
                MoveToward(player.position, data.speed * speedMultiplier);
            else
                MoveToward(player.position, -(data.speed * speedMultiplier));   // 后退

            // 攻击：二连点射
            if (burstCount > 0)
            {
                burstTimer -= Time.fixedDeltaTime;
                if (burstTimer <= 0f)
                {
                    ShootBullet(1, 8f);
                    burstCount--;
                    burstTimer = 0.1f;
                }
            }
            else
            {
                attackTimer -= Time.fixedDeltaTime;
                if (attackTimer <= 0f)
                {
                    burstCount = 2;
                    burstTimer = 0f;
                    attackTimer = data.attackCooldown;
                }
            }
        }
        // ── Tank：蓄力冲锋 + 红圈 ──
        else if (data.attackType == EnemyAttackType.Circle)
        {
            if (distance < data.detectionRange)
            {
                // 蓄力冲锋
                attackTimer -= Time.fixedDeltaTime;
                if (attackTimer <= 0f)
                {
                    GetComponent<EnemyAnim>()?.TriggerAttack();
                    // 红圈预警放在玩家脚下
                    SpawnWarning(player.position, 0.2f);
                    // 精英：额外红圈
                    if (isElite)
                    {
                        SpawnWarning(player.position + (Vector3)Random.insideUnitCircle * 3f, 0.15f);
                        Vector2 throwTarget = (Vector2)player.position + Random.insideUnitCircle * 5f;
                        SpawnWarning(throwTarget, 0.2f);
                    }
                    // 朝玩家方向猛冲
                    Vector2 chargeDir = (player.position - transform.position).normalized;
                    rb.linearVelocity = chargeDir * data.speed * speedMultiplier * 3f;
                    attackTimer = data.attackCooldown;
                }
                else
                {
                    // 蓄力中：中速靠近
                    MoveToward(player.position, data.speed * speedMultiplier * 0.6f);
                }
            }
            else
            {
                // 巡逻
                patrolTimer -= Time.fixedDeltaTime;
                if (patrolTimer <= 0f)
                {
                    patrolDirection = Random.insideUnitCircle.normalized;
                    patrolTimer = 2f;
                }
                if (Vector2.Distance(transform.position, player.position) > roamRadius)
                    patrolDirection = (player.position - transform.position).normalized;
                rb.linearVelocity = patrolDirection * data.patrolSpeed * speedMultiplier;
            }
        }
        // ── Boss：输出窗口 → 随机招式 → 循环 ──
        else if (data.attackType == EnemyAttackType.Boss)
        {
            // Boss 缓慢靠近
            if (distance > 5f)
                MoveToward(player.position, data.speed * 0.5f);
            else
                rb.linearVelocity = Vector2.zero;

            bossStateTimer -= Time.fixedDeltaTime;

            if (bossState == BossState.Vulnerable)
            {
                // 脆皮窗口：不攻击，让玩家输出
                if (bossStateTimer <= 0f)
                {
                    bossState = BossState.Attacking;
                    GetComponent<EnemyAnim>()?.TriggerAttack();
                    bossCurrentAttack = Random.Range(0, 3);
                    bossAttackStep = 0;
                    bossSubTimer = 0f;
                    bossStateTimer = 3f;
                }
            }
            else // Attacking
            {
                bossSubTimer -= Time.fixedDeltaTime;
                BossAttackCycle();
                if (bossStateTimer <= 0f)
                {
                    bossState = BossState.Vulnerable;
                    bossStateTimer = 0.8f;   // 脆皮窗口
                }
            }

            // 半血进二阶段
            if (!bossPhase2 && currentHealth <= data.maxHealth * 0.5f)
            {
                bossPhase2 = true;
                SpriteRenderer sr = GetComponent<SpriteRenderer>();
                if (sr != null) sr.color = Color.red;
                transform.localScale = Vector3.one * 2.2f;   // 二阶段更大（随1.5×基准上调；可调）
            }
        }
        // ── 其他类型：保持原逻辑 ──
        else
        {
            if (distance < data.detectionRange)
                currentState = EnemyState.Chase;
            else
                currentState = EnemyState.Patrol;

            if (currentState == EnemyState.Patrol)
            {
                patrolTimer -= Time.fixedDeltaTime;
                if (patrolTimer <= 0f)
                {
                    patrolDirection = Random.insideUnitCircle.normalized;
                    patrolTimer = 2f;
                }
                if (Vector2.Distance(transform.position, player.position) > roamRadius)
                    patrolDirection = (player.position - transform.position).normalized;
                rb.linearVelocity = patrolDirection * data.patrolSpeed * speedMultiplier;
            }
            else
            {
                Vector2 direction = (player.position - transform.position).normalized;
                rb.linearVelocity = direction * data.speed * speedMultiplier;

                attackTimer -= Time.fixedDeltaTime;
                if (attackTimer <= 0f)
                {
                    PerformAttack();
                    attackTimer = data.attackCooldown;
                }
            }
        }
        lastPlayerPos = player.position;
    }

    // ── 攻击 ──
    void PerformAttack()
    {
        if (data == null || player == null) return;

        switch (data.attackType)
        {
            case EnemyAttackType.Shoot:
                ShootBullet(1, 0f);   // 单发直线
                break;
            case EnemyAttackType.Circle:
                SpawnWarning(player.position, 0.2f);   // 红圈追玩家
                break;
            // Boss 攻击由 FixedUpdate 专属分支驱动，不经过此处
            default:   // Contact — 纯碰撞，不主动攻击
                break;
        }

        // 精英加强
        if (isElite && data.attackType != EnemyAttackType.Boss)
            EliteExtraAttack();
    }

    // ── 移动辅助 ──
    void MoveToward(Vector3 target, float speed)
    {
        Vector2 dir = (target - transform.position).normalized;
        rb.linearVelocity = dir * speed;
    }

    // ── 射击子弹 ──
    void ShootBullet(int count, float spreadAngle)
    {
        if (enemyBulletPrefab == null) return;

        // 预判瞄准：子弹飞到玩家当前位置要多久，提前那么多
        float dist = Vector2.Distance(transform.position, player.position);
        float travelTime = dist / Mathf.Max(data.bulletSpeed, 0.1f);
        Vector3 playerVel = (player.position - lastPlayerPos) / Mathf.Max(Time.fixedDeltaTime, 0.0001f);
        Vector3 predictedPos = player.position + playerVel * travelTime;
        Vector2 baseDir = (predictedPos - transform.position).normalized;

        for (int i = 0; i < count; i++)
        {
            GameObject go = Instantiate(enemyBulletPrefab, transform.position, Quaternion.identity);
            EnemyBullet bullet = go.GetComponent<EnemyBullet>();
            if (bullet != null)
            {
                float angle = 0f;
                if (count > 1)
                    angle = Mathf.Lerp(-spreadAngle, spreadAngle, (float)i / (count - 1));
                Vector3 dir = Quaternion.Euler(0, 0, angle) * (Vector3)baseDir;
                bullet.Shoot(dir, Mathf.RoundToInt(data.bulletDamage * damageMultiplier), data.bulletSpeed);
            }
        }
    }

    // ── 红圈预警 ──
    void SpawnWarning(Vector2 position, float size)
    {
        GameObject prefab = areaWarningPrefab != null ? areaWarningPrefab : data.warningPrefab;
        if (prefab == null) return;
        GameObject go = Instantiate(prefab, position, Quaternion.identity);
        go.transform.localScale = Vector3.one * size;
        AreaWarning aw = go.GetComponent<AreaWarning>();
        if (aw != null)
            aw.SetDamage(Mathf.RoundToInt(data.bulletDamage * damageMultiplier));
    }

    // ── 精英额外攻击 ──
    void EliteExtraAttack()
    {
        // Tank精英：双圈 + 扔东西
        if (data.enemyType == EnemyType.Tank)
        {
            SpawnWarning(player.position + (Vector3)Random.insideUnitCircle * 3f, 0.15f);  // 第二圈
            // 远处扔东西
            Vector2 throwTarget = (Vector2)player.position + Random.insideUnitCircle * 5f;
            SpawnWarning(throwTarget, 0.2f);
        }
        // Chaser精英：三连射
        else
        {
            ShootBullet(3, 20f);
        }
    }

    // ── Boss 攻击循环 ──
    void BossAttackCycle()
    {
        int count = bossPhase2 ? 24 : 16;       // 二阶段弹幕更密
        float interval = bossPhase2 ? 0.15f : 0.25f;

        switch (bossCurrentAttack)
        {
            case 0: // 螺旋开花：每隔 interval 射一波
                if (bossSubTimer <= 0f)
                {
                    float baseAngle = bossAttackStep * 40f + Time.time * 60f;
                    for (int i = 0; i < 4; i++)
                    {
                        float a = (baseAngle + i * 90f) * Mathf.Deg2Rad;
                        Vector2 dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                        SpawnBossBullet(dir);
                    }
                    bossAttackStep++;
                    bossSubTimer = interval;
                }
                break;

            case 1: // 扇形三连：0s/1s/2s 各一波
                if (bossSubTimer <= 0f)
                {
                    float spread = 30f + bossAttackStep * 20f; // 越来越宽
                    ShootBullet(bossPhase2 ? 12 : 8, spread);
                    bossAttackStep++;
                    bossSubTimer = bossAttackStep < 3 ? 1f : 99f; // 3波后不再触发
                }
                break;

            case 2: // 环形扩散：0s 正转、0.5s 反转
                if (bossSubTimer <= 0f)
                {
                    float angleOffset = bossAttackStep * 30f; // 每波旋转
                    for (int i = 0; i < count; i++)
                    {
                        float a = (i * 360f / count + angleOffset) * Mathf.Deg2Rad;
                        Vector2 dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                        SpawnBossBullet(dir);
                    }
                    bossAttackStep++;
                    bossSubTimer = bossAttackStep < 2 ? 0.5f : 99f; // 2波
                }
                break;
        }

        // 二阶段追踪球——每2秒吐2颗，一直追玩家
        if (bossPhase2 && bossState == BossState.Attacking && Mathf.Abs(bossStateTimer % 2f) < 0.1f)
        {
            for (int i = 0; i < 2; i++)
                SpawnTrackingBall();
        }
    }

    void SpawnTrackingBall()
    {
        var prefab = trackingBulletPrefab != null ? trackingBulletPrefab : enemyBulletPrefab;
        if (prefab == null) return;
        GameObject go = Instantiate(prefab, transform.position, Quaternion.identity);
        EnemyBullet bullet = go.GetComponent<EnemyBullet>();
        if (bullet != null)
            bullet.ShootTracking(player, Mathf.RoundToInt(data.bulletDamage * 2));
    }

    void SpawnBossBullet(Vector2 dir)
    {
        var prefab = bossBulletPrefab != null ? bossBulletPrefab : enemyBulletPrefab;
        if (prefab == null) return;
        GameObject go = Instantiate(prefab, transform.position, Quaternion.identity);
        EnemyBullet bullet = go.GetComponent<EnemyBullet>();
        if (bullet != null)
            bullet.Shoot(dir, Mathf.RoundToInt(data.bulletDamage * damageMultiplier), data.bulletSpeed);
    }

    // SummonMinion 保留——以后 Boss 召唤用，现在不触发
    void SummonMinion()
    {
        WaveSpawner ws = FindAnyObjectByType<WaveSpawner>();
        if (ws == null) return;
        Vector2 spawnPos = (Vector2)transform.position + Random.insideUnitCircle * 2f;
        GameObject minion = ws.SpawnEnemyAt(spawnPos, EnemyType.Chaser);
        if (minion != null && pool != null)
        {
            EnemyChaser ec = minion.GetComponent<EnemyChaser>();
            if (ec != null) ec.pool = pool;
        }
    }

    // ── 受伤 ——————————————————
    public void TakeDamage(int amount)
    {
        if (data == null) return;

        currentHealth -= amount;

        // 受击白闪
        if (spriteRenderer != null)
        {
            if (hitFlashTimer <= 0f) hitFlashBaseColor = spriteRenderer.color;
            spriteRenderer.color = Color.white;
            hitFlashTimer = 0.08f;
        }

        if (damagePopUpPrefab != null)
        {
            GameObject popUp = Instantiate(damagePopUpPrefab,
                Camera.main.WorldToScreenPoint(transform.position),
                Quaternion.identity,
                GameObject.Find("HUD").transform);
            DamagePopUp dp = popUp != null ? popUp.GetComponent<DamagePopUp>() : null;
            if (dp != null) dp.Show(amount);
        }

        if (currentHealth <= 0)
            Die();
    }

    // ── 死亡 ——————————————————
    void Die()
    {
        if (isDead) return;    // 防同帧多次调用，避免 aliveCount 多减
        isDead = true;

        // 通知刷怪器：我死了（清场刷新用）
        WaveSpawner ws = FindAnyObjectByType<WaveSpawner>();
        if (ws != null) ws.OnEnemyDied();

        // 加分
        PlayerController pc = FindAnyObjectByType<PlayerController>();
        if (pc != null)
        {
            pc.AddKill();
            pc.AddScore(Mathf.RoundToInt(data.scoreValue * scoreMultiplier));
        }

        if (deathClip != null)
            AudioSource.PlayClipAtPoint(deathClip, transform.position);

        if (Camera.main != null)
        {
            CameraShake shake = Camera.main.GetComponent<CameraShake>();
            if (shake != null)
                shake.Shake(deathShakeStrength, deathShakeDuration);
        }

        // 掉落
        TryDrop();

        if (pool != null)
            pool.ReturnEnemy(gameObject);
    }

    // ── 掉落 ──
    void TryDrop()
    {
        // 1. 武器掉落（精英 → 普通武器，Boss → 特殊武器）
        if (isElite || (data != null && data.enemyType == EnemyType.Boss))
        {
            if (weaponDropPrefab != null && data.weaponToDrop != WeaponType.None)
            {
                WeaponDrop wd = Instantiate(weaponDropPrefab, transform.position, Quaternion.identity).GetComponent<WeaponDrop>();
                int dropAmmo = data.enemyType == EnemyType.Boss ? 20 : 10;
                wd.SetData(data.weaponToDrop, dropAmmo);
            }
        }

        // 2. 金币掉落（60%概率）
        if (Random.value < 0.6f && currencyDropPrefab != null)
        {
            int goldAmount = Random.Range(1, 3);
            CurrencyDrop.Spawn(currencyDropPrefab.GetComponent<CurrencyDrop>(), transform.position, CurrencyType.Gold, goldAmount);
        }

        // 3. 碎片掉落（每只敌人独立概率 + 数量，精英 ×2）
        if (data != null && Random.value < data.fragmentDropChance && currencyDropPrefab != null)
        {
            int amount = Random.Range(data.fragmentDropMin, data.fragmentDropMax + 1);
            if (isElite) amount *= 2;
            CurrencyDrop.Spawn(currencyDropPrefab.GetComponent<CurrencyDrop>(), transform.position, CurrencyType.Fragment, amount);
        }
    }
}
