
using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class PlayerController : MonoBehaviour 
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float moveAccel = 60f;   // 加速度（越大起步越快）
    [SerializeField] private float moveDecel = 50f;   // 减速度（越大急停越快）
    [SerializeField] private float walkBobAmount = 0.13f;  // 走路上下挤压幅度
    [SerializeField] private float walkTiltDegrees = 7f;   // 走路左右摇摆角度
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private Transform gunTransform;         // 枪管——跟鼠标转
    [SerializeField] private int maxHealth = 5;
    [SerializeField] private TMP_Text hpText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private Text scoreResultText;   // 死亡面板：本次分数
    [SerializeField] private Text highScoreText;     // 死亡面板：最高分
    [SerializeField] private Text goldResultText;    // 死亡面板：金币
    [SerializeField] private Text fragmentResultText;// 死亡面板：碎片（旧，SettlementPanel接管后闲置）
    [SerializeField] private ReviveManager reviveManager;     // 复活管理（可拖引用，不拖自动Find）
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private SettlementPanel settlementPanel; // 新结算面板
    private SpriteRenderer spriteRenderer;               // 缓存，用于闪白/拉长
    private Vector3 baseScale = Vector3.one;              // 原始缩放
    private float hurtFlashTimer;                         // 受伤闪白计时
    private float recoilTimer;                            // 后坐力计时
    private Vector3 recoilDir;                            // 后坐力方向
    private int facingDir = 1;                            // 朝向：1=右 -1=左
    private Vector3 gunBaseLocalPos;                      // 枪枢轴初始局部位置（朝向镜像用）
    [SerializeField] private GameObject pausePanel;
    private bool isPaused;
    [SerializeField] private float dashSpeed = 20f;
    [SerializeField] private float dashDuration = 0.15f;
    [SerializeField] private float dashCooldown = 1f;
    [SerializeField] private BulletPool bulletPool;
    [SerializeField] private AudioClip shootClip;
    [SerializeField] private AudioClip hurtClip;
    [SerializeField] private float shootShakeStrength = 0.15f;
    [SerializeField] private float shootShakeDuration = 0.06f;
    [SerializeField] private float comboTimeout = 2f;   // combo=连杀  Timeout=超时→连杀超时时间
    [SerializeField] private TMP_Text comboText;              // 连杀显示文字
    [SerializeField] private TMP_Text ammoText;               // 弹药显示文字
    [SerializeField] private TMP_Text grenadeText;            // 手雷数量文字
    [SerializeField] private TMP_Text goldText;               // 金币显示
    [SerializeField] private TMP_Text fragmentText;           // 碎片显示
    [SerializeField] private GameObject grenadePrefab;   // 手雷预制体
    [SerializeField] private Sprite bulletSpritePistol;   // 手枪子弹精灵
    [SerializeField] private Sprite bulletSpriteShotgun;  // 霰弹子弹精灵
    [SerializeField] private Sprite bulletSpriteSmg;      // SMG子弹精灵
    [SerializeField] private Sprite bulletSpriteRifle;    // 步枪子弹精灵
    [SerializeField] private SpriteRenderer barrelSpriteRenderer;  // 枪管（挂在Gun/Barrel上）
    [SerializeField] private Sprite barrelSpriteShotgun;  // 霰弹枪精灵
    [SerializeField] private Sprite barrelSpriteSmg;      // SMG精灵
    [SerializeField] private Sprite barrelSpriteRifle;    // 步枪精灵
    [SerializeField] private Sprite barrelSpriteKnife;    // 匕首精灵
    private int grenadeCount;
    private int comboCount;     // 当前连杀数，比如杀了3个就是3
    private float comboTimer;   // 倒计时，归零就清空连杀
    [SerializeField] private WeaponData[] allWeapons;     // 全武器数据（编辑器里拖）
    private int currentWeaponIndex;                       // 当前用第几把枪（0=手枪）
    [SerializeField] private WeaponData[] specialWeapons; // 特殊武器池（追踪枪等）
    private int specialWeaponIndex = -1;                  // -1=没有切到特殊武器
    private bool isSpecialMode;
    private List<int> validSpecialIndices;               // 特殊武器数组里非空的下标
    private Dictionary<int, int> specialAmmo;            // 特殊武器弹药（key=specialWeapons下标）
    private Dictionary<WeaponType, int> weaponAmmo;       // 各枪当前剩几发（ammoCapacity=0=无限）
    private AudioSource audioSource;
    private InputSystem_Actions controls;
    private Rigidbody2D rb;
    private Vector2 moveInput;
    public Vector2 MoveInput => moveInput;      // 给 SpriteAnim 读
    private float fireTimer;
    private int currentHealth;
    public int CurrentHealth => currentHealth;   // 给 SpriteAnim 读
    private int score;
    private float dashTimer;
    private float dashCooldownTimer;
    private float meleeTimer;          // 近战冷却
    private float meleeDashTimer;      // 近战突进计时（防止FixedUpdate覆盖速度）
    private WeaponData knifeData;      // 匕首数据（Awake里找）
    private List<int> primaryIndices;  // 主武器下标（霰弹/冲锋枪/步枪）
    private float lastScrollY;         // 滚轮防抖
    private bool isDashing;
    private float invincibleTimer;
    private float speedBoostTimer;
    private PlayerUpgrades upgrades;
    public bool canAct = true;                               // 升级选卡时临时禁用
    private int gold;                                        // 金币
    private int fragment;                                    // 碎片
    private WeaponDrop nearbyWeapon;                         // 附近可捡的武器（F键拾取）

    private float permDamageMult = 1f;   // 永久强化：伤害乘数
    private float permMagnetMult = 1f;   // 永久强化：磁铁乘数
    private QuestType lastAttackSpecificType; // 任务上报：上一次攻击的类型

    [SerializeField] private MobileControls mobile;          // 触控输入(可不拖,Awake 自动找)
    private Vector2 lastAimDir = Vector2.right;              // 触控:松开瞄准摇杆时保持的朝向
    private bool dashRequested;                              // 触控:冲刺按钮请求(FixedUpdate 消费)

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        controls = new InputSystem_Actions();
        rb = GetComponent<Rigidbody2D>();
        upgrades = GetComponent<PlayerUpgrades>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        baseScale = transform.localScale;
        if (gunTransform != null) gunBaseLocalPos = gunTransform.localPosition;
        if (mobile == null) mobile = FindAnyObjectByType<MobileControls>();

        weaponAmmo = new Dictionary<WeaponType, int>();
        foreach (var weapon in allWeapons)
            weaponAmmo[weapon.weaponType] = 0; // 先占位，后面会填

        // 特殊武器弹药（LoadGame 要用，必须先初始化）
        validSpecialIndices = new List<int>();
        specialAmmo = new Dictionary<int, int>();
        if (specialWeapons != null)
            for (int i = 0; i < specialWeapons.Length; i++)
                if (specialWeapons[i] != null)
                    specialAmmo[i] = 0;

        // ── 继续游戏？──
        bool isContinue = PlayerPrefs.GetInt("Game_Continue", 0) == 1;
        PlayerPrefs.SetInt("Game_Continue", 0); // 阅后即焚
        if (isContinue && GameSaveData.Exists)
        {
            LoadGame();
        }
        else
        {
            // 永久强化：在 currentHealth = maxHealth 之前应用
            ApplyPermanentUpgrades();
            currentHealth = maxHealth;
            // 装备系统：手雷数
            EquipmentManager eq = FindAnyObjectByType<EquipmentManager>();
            grenadeCount = (eq != null) ? eq.GetGrenadeCount() : 1;
            float permAmmoMult = 1f + PermanentUpgradeConfig.GetTotalBonus(PermanentUpgradeConfig.PermType.Ammo);
            foreach (var weapon in allWeapons)
                weaponAmmo[weapon.weaponType] = Mathf.RoundToInt(weapon.ammoCapacity * permAmmoMult);
            // 装备：给3把特殊枪初始弹药（调试阶段全开放）
            for (int si = 0; si < 3; si++)
            {
                if (specialWeapons != null && si < specialWeapons.Length && specialWeapons[si] != null)
                {
                    int initAmmo = specialWeapons[si].ammoCapacity;
                    if (initAmmo <= 0) initAmmo = 30;
                    AddSpecialWeapon(si, initAmmo);
                }
            }
        }

        currentWeaponIndex = 0;
        foreach (var weapon in allWeapons)
        {
            if (weapon.weaponType == WeaponType.Melee)
            {
                knifeData = weapon;
                break;
            }
        }
        // 收集所有主武器下标（不包括近战，手枪可切出来）
        primaryIndices = new List<int>();
        for (int i = 0; i < allWeapons.Length; i++)
        {
            if (allWeapons[i].weaponType != WeaponType.Melee
                && allWeapons[i].weaponType != WeaponType.None)
                primaryIndices.Add(i);
        }
        // 有效特殊武器下标（读档不覆盖）
        if (specialWeapons != null)
        {
            for (int i = 0; i < specialWeapons.Length; i++)
            {
                if (specialWeapons[i] != null && !validSpecialIndices.Contains(i))
                    validSpecialIndices.Add(i);
            }
        }

        UpdateHPText();
        UpdateScoreText();
        UpdateGrenadeText();
        UpdateAmmoText();
        UpdateGoldText();
        UpdateFragmentText();
        UpdateBarrelSprite();
    }

    /// <summary>从 PlayerPrefs 读取永久强化，应用到基础属性</summary>
    void ApplyPermanentUpgrades()
    {
        // 生命：每级 +1
        maxHealth += Mathf.RoundToInt(PermanentUpgradeConfig.GetTotalBonus(PermanentUpgradeConfig.PermType.Health));

        // 移速：每级 +5%
        float speedBonus = PermanentUpgradeConfig.GetTotalBonus(PermanentUpgradeConfig.PermType.MoveSpeed);
        moveSpeed *= (1f + speedBonus);

        // 伤害乘数：每级 +10%
        permDamageMult = 1f + PermanentUpgradeConfig.GetTotalBonus(PermanentUpgradeConfig.PermType.Damage);

        // 磁铁乘数：每级 +15%
        permMagnetMult = 1f + PermanentUpgradeConfig.GetTotalBonus(PermanentUpgradeConfig.PermType.Magnet);
    }

    /// <summary>永久强化的磁铁倍率（拾取脚本用）</summary>
    public float PermMagnetMult => permMagnetMult;

    // ── 存档 ──
    public void SaveGame(int wave)
    {
        Dictionary<UpgradeType, int> upgStacks = new Dictionary<UpgradeType, int>();
        if (upgrades != null)
            for (int i = 0; i < 8; i++)
                upgStacks[(UpgradeType)i] = upgrades.Stacks((UpgradeType)i);

        int effectiveMax = maxHealth + (upgrades != null ? upgrades.MaxHealthBonus : 0);

        GameSaveData.Save(wave, gold, fragment, currentHealth, effectiveMax,
            grenadeCount, weaponAmmo, specialAmmo, specialWeaponIndex, upgStacks);
    }

    public void LoadGame()
    {
        SaveData data = GameSaveData.Load();
        if (data == null) return;

        gold         = data.gold;
        fragment     = data.fragment;
        currentHealth = data.health;
        maxHealth    = data.maxHealth;
        grenadeCount = data.grenade;

        // 恢复武器弹药
        weaponAmmo[WeaponType.Pistol]  = data.weaponAmmo[0];
        weaponAmmo[WeaponType.Shotgun] = data.weaponAmmo[1];
        weaponAmmo[WeaponType.SMG]     = data.weaponAmmo[2];
        weaponAmmo[WeaponType.Rifle]   = data.weaponAmmo[3];
        weaponAmmo[WeaponType.Melee]   = data.weaponAmmo[4];

        // 恢复特殊武器弹药
        if (data.specAmmo != null)
            for (int i = 0; i < data.specAmmo.Length && i < specialAmmo.Count; i++)
            {
                var keys = new System.Collections.Generic.List<int>(specialAmmo.Keys);
                if (i < keys.Count) specialAmmo[keys[i]] = data.specAmmo[i];
            }
        specialWeaponIndex = data.specIndex;

        // 恢复升级
        if (upgrades != null && data.upgrades != null)
            for (int i = 0; i < data.upgrades.Length; i++)
                for (int j = 0; j < data.upgrades[i]; j++)
                    upgrades.ApplyRaw((UpgradeType)i);

        // 让 WaveSpawner 知道从第几波开始
        WaveSpawner ws = FindAnyObjectByType<WaveSpawner>();
        if (ws != null) ws.SetWave(data.wave);
    }

    void OnEnable()
    {
        if (controls != null) controls.Player.Enable();
    }
     void OnDisable()
    {
        if (controls != null) controls.Player.Disable();
    }
    void Update()
    {
        if (!canAct) return;   // 升级选卡时冻结操作

        // 触控优先:移动=左摇杆，瞄准=右摇杆(松手保持上次朝向);无触控时回退键鼠
        Vector2 aimDirection;
        if (mobile != null)
        {
            moveInput = mobile.Move;
            if (mobile.Aiming) lastAimDir = mobile.Aim.normalized;
            aimDirection = lastAimDir;
        }
        else
        {
            moveInput = controls.Player.Move.ReadValue<Vector2>();
            Vector2 mouseWorldPos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            aimDirection = (mouseWorldPos - (Vector2)transform.position).normalized;
        }
        // 左右翻转：面朝【瞄准】方向（与枪一致），避免"向左走、向右打"的撕裂
        if (aimDirection.x < -0.1f) facingDir = -1;
        else if (aimDirection.x > 0.1f) facingDir = 1;
        // 用 flipX 翻身体（不再用 localScale 取负——修复子物体枪的负缩放镜像 bug）
        if (spriteRenderer != null) spriteRenderer.flipX = (facingDir < 0);
        // 瞄左侧时翻枪的 Y，避免枪上下颠倒
        if (barrelSpriteRenderer != null) barrelSpriteRenderer.flipY = (aimDirection.x < 0f);

        // 枪挂在"前手"一侧：朝左时把枢轴镜像到左边
        if (gunTransform != null)
        {
            Vector3 gp = gunBaseLocalPos;
            gp.x = Mathf.Abs(gunBaseLocalPos.x) * facingDir;
            gunTransform.localPosition = gp;
        }

        // 枪管带阻尼跟随鼠标（迟滞=有重量、像连在手臂上；swayDamping 很大≈原来的瞬间贴死）
        if (gunTransform != null)
        {
            float damping = (CurrentWeapon != null && CurrentWeapon.swayDamping > 0f) ? CurrentWeapon.swayDamping : 10f;
            gunTransform.up = Vector3.Slerp(gunTransform.up, (Vector3)aimDirection, 1f - Mathf.Exp(-damping * Time.deltaTime));
        }
        if (dashCooldownTimer > 0f)
            dashCooldownTimer -= Time.deltaTime;
        if (invincibleTimer > 0f)
            invincibleTimer -= Time.deltaTime;
        if (speedBoostTimer > 0f)
            speedBoostTimer -= Time.deltaTime;
        if (isDashing)
        {
            dashTimer -= Time.deltaTime;
            if (dashTimer <= 0f)
                isDashing = false;
        }
        bool overUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        bool firePressed = mobile != null ? mobile.Aiming : controls.Player.Attack.IsPressed();
        if (firePressed && fireTimer <= 0f && !overUI)
        {
            WeaponData wp = CurrentWeapon;
            if (wp != null && wp.weaponType == WeaponType.Melee)
                MeleeAttack();
            else
                Fire();
            fireTimer = (wp != null ? wp.fireRate : 0.5f) / (upgrades != null ? upgrades.FireRateMult : 1f);
        }
        if (comboCount > 0)
        {
            comboTimer -= Time.deltaTime;
            if (comboTimer <= 0f)
            {
                comboCount = 0;
                comboText.text = "";
            }
        }
        fireTimer -= Time.deltaTime;

        // ── 无触控层 → 直接读键盘鼠标（纯PC模式）──
        if (mobile == null)
        {
            // 1键（复用Previous动作）→ 主武器循环
            if (controls.Player.Previous.WasPressedThisFrame()) CyclePrimary();
            // 2键（复用Next动作）→ 手枪
            if (controls.Player.Next.WasPressedThisFrame()) SwitchToType(WeaponType.Pistol);
            // 3键 → 特殊武器
            if (Keyboard.current != null && Keyboard.current.digit3Key.wasPressedThisFrame)
            {
                if (validSpecialIndices.Count > 0)
                {
                    if (!isSpecialMode) SwitchToSpecial(0);
                    else CycleSpecial(1);
                }
            }
            // 近战（右键）
            if (Mouse.current.rightButton.wasPressedThisFrame && meleeTimer <= 0f)
                MeleeAttack();
            // 4键 → 手雷
            if (Keyboard.current != null && Keyboard.current.digit4Key.wasPressedThisFrame)
                ThrowGrenade();
            // 5键 → 呼叫支援
            if (Keyboard.current != null && Keyboard.current.digit5Key.wasPressedThisFrame)
            {
                AirStrikeManager air = FindAnyObjectByType<AirStrikeManager>();
                if (air != null)
                {
                    WaveSpawner ws2 = FindAnyObjectByType<WaveSpawner>();
                    air.TryCall(ws2 != null ? ws2.CurrentWave : 1);
                }
            }
            // F键 → 捡武器
            if (Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame)
                PickupNearbyWeapon();
            // ESC → 暂停
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                TogglePause();
        }

        // 鼠标滚轮（不受 mobile 影响，双模式都可用）
        Mouse m = Mouse.current;
        if (m != null)
        {
            float scrollY = m.scroll.ReadValue().y;
            if (scrollY > 0 && lastScrollY <= 0)
            {
                if (isSpecialMode) CycleSpecial(-1);
                else CyclePrimary(-1);
            }
            if (scrollY < 0 && lastScrollY >= 0)
            {
                if (isSpecialMode) CycleSpecial(1);
                else CyclePrimary(1);
            }
            lastScrollY = scrollY;
        }

        // ── 触控/编辑器模拟动作按钮 ──
        if (mobile != null)
        {
            if (mobile.ConsumeSwitch())                    CyclePrimary();
            if (mobile.ConsumeMelee() && meleeTimer <= 0f) MeleeAttack();
            if (mobile.ConsumeGrenade())                   ThrowGrenade();
            if (mobile.ConsumePickup())                    PickupNearbyWeapon();
            if (mobile.ConsumePause())                     TogglePause();
            if (mobile.ConsumeAirstrike())
            {
                AirStrikeManager air = FindAnyObjectByType<AirStrikeManager>();
                if (air != null)
                {
                    WaveSpawner ws2 = FindAnyObjectByType<WaveSpawner>();
                    air.TryCall(ws2 != null ? ws2.CurrentWave : 1);
                }
            }
            if (mobile.ConsumeDash()) dashRequested = true;
        }
        meleeTimer -= Time.deltaTime;

    }
    void Fire()
    {
        WeaponData weapon = CurrentWeapon;
        if (weapon == null) return;

        // 近战不在这里处理
        if (weapon.weaponType == WeaponType.Melee)
            return;

        // 任务上报标记：手枪只算普通击杀，主武器算主武器击杀
        lastAttackSpecificType = (weapon.weaponType != WeaponType.Pistol)
            ? QuestType.PrimaryKills : QuestType.KillEnemies;

        // 检查弹药
        if (isSpecialMode)
        {
            int ammo = specialAmmo.ContainsKey(specialWeaponIndex) ? specialAmmo[specialWeaponIndex] : 0;
            if (ammo <= 0) return;
            specialAmmo[specialWeaponIndex] = ammo - 1;
            UpdateAmmoText();
        }
        else if (weapon.ammoCapacity > 0)          // ammoCapacity=0=无限弹药（手枪/匕首）
        {
            int current = weaponAmmo[weapon.weaponType];
            if (current <= 0)
            {
                // 装备：弹药箱自动补满
                EquipmentManager eq2 = FindAnyObjectByType<EquipmentManager>();
                if (eq2 != null && eq2.HasAmmoBoxEquipped() && eq2.ConsumeItem(ItemType.AmmoBox))
                {
                    weaponAmmo[weapon.weaponType] = weapon.ammoCapacity;
                    UpdateAmmoText();
                }
                else return;
            }
            weaponAmmo[weapon.weaponType] = current - 1;
            UpdateAmmoText();
        }

        Camera.main.GetComponent<CameraShake>().Shake(shootShakeStrength, shootShakeDuration);

        int totalBullets = weapon.bulletCount + (upgrades != null ? upgrades.BulletCountBonus : 0);
        float spreadAngle = weapon.spreadAngle * (upgrades != null ? upgrades.SpreadMult : 1f);

        for (int i = 0; i < totalBullets; i++)
        {
            GameObject bulletObj = bulletPool.GetBullet();
            Bullet bullet = bulletObj.GetComponent<Bullet>();
            int baseDamage = weapon.damage;
            bullet.damage = Mathf.RoundToInt(baseDamage * permDamageMult * (upgrades != null ? upgrades.DamageMult : 1f));
            bullet.speed = weapon.bulletSpeed;

            // 特殊弹道参数
            bullet.behavior = weapon.bulletBehavior;
            bullet.bounceCount = weapon.bounceCount;
            bullet.bounceRange = weapon.bounceRange;
            bullet.homingStrength = weapon.homingStrength;
            bullet.pierceCount = weapon.pierceCount;
            bullet.explosionRadius = weapon.explosionRadius;

            // 按武器类型设子弹精灵
            Sprite bulletSpr = weapon.weaponType switch
            {
                WeaponType.Shotgun => bulletSpriteShotgun,
                WeaponType.SMG => bulletSpriteSmg,
                WeaponType.Rifle => bulletSpriteRifle,
                _ => bulletSpritePistol
            };
            bullet.SetSprite(bulletSpr);

            bulletObj.transform.position = firePoint.position;
            float angle = Random.Range(-spreadAngle, spreadAngle);
            Transform gunT = gunTransform != null ? gunTransform : transform;
            Quaternion spreadRotation = gunT.rotation * Quaternion.Euler(0, 0, angle);
            bulletObj.transform.rotation = spreadRotation;
            bulletObj.transform.Rotate(0, 0, 90);   // 水平方向，右向飞行
            bulletObj.SetActive(true);
            bullet.Shoot(spreadRotation * Vector3.up);
        }

        audioSource.PlayOneShot(shootClip);
        // 后坐力：朝射击反方向微退
        recoilTimer = 0.06f;
        recoilDir = -transform.up;
        // 动画开枪帧
        GetComponent<SpriteAnim>()?.TriggerShoot(weapon.fireRate * 1.2f);
    }
    void MeleeAttack()
    {
        if (knifeData == null) return;

        meleeTimer = knifeData.fireRate;
        meleeDashTimer = 0.08f;

        // 朝鼠标方向突进（不是固定朝上）
        Transform gunT = gunTransform != null ? gunTransform : transform;
        Vector2 dashDir = gunT.up;

        // 立即向前挪一小段（不等物理引擎）
        transform.position += (Vector3)(dashDir * 0.6f);
        rb.linearVelocity = dashDir * 10f;

        // 攻击动画 + 显示刀
        // 近战强制显示刀（覆盖当前武器精灵）
        GetComponent<SpriteAnim>()?.TriggerShoot(0.3f, barrelSpriteKnife);

        Camera.main.GetComponent<CameraShake>().Shake(0.4f, 0.1f);

        // 检测周身范围内敌人（360°全周攻击）
        float meleeRange = 3f;
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, meleeRange);
        foreach (var hit in hits)
        {
            if (hit.CompareTag("Enemy"))
            {
                // 击退（远离玩家方向）
                Vector2 toEnemy = (hit.transform.position - transform.position).normalized;
                hit.GetComponent<Rigidbody2D>().linearVelocity = toEnemy * 14f;

                // 造成伤害（走 TakeDamage → Die 流程）
                EnemyChaser enemy = hit.GetComponent<EnemyChaser>();
                if (enemy != null)
                {
                    lastAttackSpecificType = QuestType.MeleeKills; // 任务上报
                    enemy.TakeDamage(knifeData.damage);
                    // 击杀回血（配件加成）
                    if (!hit.gameObject.activeSelf)
                        Heal(1);
                }
            }
        }

        audioSource.PlayOneShot(shootClip);
    }


    void FixedUpdate()
    {
        if (!canAct) { rb.linearVelocity = Vector2.zero; return; }  // 升级选卡时冻结移动

        // 冲刺输入在 FixedUpdate 处理，无敌帧和物理同帧生效
        if ((dashRequested || controls.Player.Sprint.WasPressedThisFrame()) && dashCooldownTimer <= 0f && moveInput != Vector2.zero)
        {
            dashRequested = false;
            isDashing = true;
            dashTimer = dashDuration;
            dashCooldownTimer = dashCooldown;
            invincibleTimer = 0.9f;
        }

        if (meleeDashTimer > 0f)
        {
            meleeDashTimer -= Time.fixedDeltaTime;
            return;  // 近战突进中，不覆盖速度
        }
        if (isDashing)
            rb.linearVelocity = moveInput.normalized * dashSpeed;
        else
        {
            float baseSpeed = moveSpeed * (upgrades != null ? upgrades.MoveSpeedMult : 1f);
            float currentSpeed = speedBoostTimer > 0f ? baseSpeed * 1.5f : baseSpeed;
            Vector2 targetVel = moveInput * currentSpeed;
            // 加减速：起步快、急停略缓，给移动重量感（不再瞬间满速/急停）
            float rate = moveInput.sqrMagnitude > 0.01f ? moveAccel : moveDecel;
            rb.linearVelocity = Vector2.MoveTowards(rb.linearVelocity, targetVel, rate * Time.fixedDeltaTime);
        }

        // ── 视觉反馈 ──
        // 朝向已由 flipX 处理（见 Update）；scale.x 始终保持正，避免负缩放镜像 bug
        Vector3 targetScale = new Vector3(Mathf.Abs(baseScale.x), baseScale.y, baseScale.z);

        // 走路：上下弹动 + 左右摇摆（让移动"活"起来，不再像静图平移；不依赖走路帧差异）
        float walkTilt = 0f;
        if (moveInput.magnitude > 0.1f && !isDashing)
        {
            float w = Time.time * 11f;                              // 步频
            float bob = Mathf.Abs(Mathf.Sin(w));                   // 0..1 上下
            targetScale.y = baseScale.y * (1f + bob * walkBobAmount);
            targetScale.x = Mathf.Abs(baseScale.x) * (1f - bob * walkBobAmount * 0.5f);
            walkTilt = Mathf.Sin(w * 0.5f) * walkTiltDegrees;
        }

        // 冲刺拉长
        if (isDashing)
        {
            targetScale.x = baseScale.x * 0.8f;
            targetScale.y = baseScale.y * 1.2f;
        }

        // 受伤闪白消退
        if (hurtFlashTimer > 0f)
        {
            hurtFlashTimer -= Time.fixedDeltaTime;
            if (hurtFlashTimer <= 0f && spriteRenderer != null)
                spriteRenderer.color = Color.white;
        }

        // 后坐力消退
        if (recoilTimer > 0f)
        {
            recoilTimer -= Time.fixedDeltaTime;
            transform.position -= (Vector3)(recoilDir * 0.5f * Time.fixedDeltaTime);
        }

        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, 10f * Time.fixedDeltaTime);
        // 走路摇摆（停下时平滑回正）；枪用世界朝向，不受影响
        transform.localRotation = Quaternion.Lerp(transform.localRotation, Quaternion.Euler(0f, 0f, walkTilt), 12f * Time.fixedDeltaTime);
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            EnemyChaser enemy = collision.gameObject.GetComponent<EnemyChaser>();
            int damage = enemy != null ? enemy.ContactDamage : 1;
            TakeDamage(damage);
        }
    }

    public void TakeDamage(int damage)
    {
        if (invincibleTimer > 0f) return;   // 无敌帧
        currentHealth -= damage;

        // 装备：血量<30%自动用急救包
        int effectiveMax = maxHealth + (upgrades != null ? upgrades.MaxHealthBonus : 0);
        if (currentHealth > 0 && currentHealth < effectiveMax * 0.3f)
        {
            EquipmentManager eq3 = FindAnyObjectByType<EquipmentManager>();
            if (eq3 != null && eq3.HasMedkitEquipped() && eq3.ConsumeItem(ItemType.Medkit))
            {
                currentHealth = effectiveMax;
                UpdateHPText();
            }
        }

        invincibleTimer = 0.3f;
        UpdateHPText();
        audioSource.PlayOneShot(hurtClip);
        // 受伤闪白
        if (spriteRenderer != null) spriteRenderer.color = new Color(1f, 0.5f, 0.5f);
        hurtFlashTimer = 0.1f;
        if (currentHealth <= 0)
            Die();
    }
    void Die()
    {
        // ── 先问复活 ──
        ReviveManager rm = reviveManager;
        if (rm == null)
            rm = FindAnyObjectByType<ReviveManager>();
        if (rm != null && rm.TryOfferRevive())
        {
            // 复活弹窗弹出，把结算委托给它
            rm.SetPendingSettlement(FinalSettlement);
            return;  // 不结算，等玩家选
        }

        // 没复活次数 → 直接结算
        FinalSettlement();
    }

    /// <summary>复活（ReviveManager 调用）</summary>
    public void Revive()
    {
        int effectiveMax = maxHealth + (upgrades != null ? upgrades.MaxHealthBonus : 0);
        currentHealth = effectiveMax;
        invincibleTimer = 0.3f;  // 复活瞬间短暂无敌，防止被秒
        UpdateHPText();
    }

    /// <summary>真正结算（原来的 Die 逻辑，不动）</summary>
    void FinalSettlement()
    {
        // 死了存档作废
        GameSaveData.Clear();

        // 结算金币/碎片
        int currentWave = 1;
        WaveSpawner ws = FindAnyObjectByType<WaveSpawner>();
        if (ws != null) currentWave = ws.CurrentWave;

        // 存最大波次（军械库用）
        int maxWave = PlayerPrefs.GetInt("MaxWave", 0);
        if (currentWave > maxWave)
            PlayerPrefs.SetInt("MaxWave", currentWave);

        int waveGold = currentWave * 5;
        int totalGold = gold + waveGold;
        int waveFragment = currentWave / 5 + 1;
        int totalFragment = fragment + waveFragment;

        // 存进 PlayerPrefs（累加）
        int savedGold = PlayerPrefs.GetInt("Gold", 0);
        int savedFragment = PlayerPrefs.GetInt("Fragment", 0);
        PlayerPrefs.SetInt("Gold", savedGold + totalGold);
        PlayerPrefs.SetInt("Fragment", savedFragment + totalFragment);

        // 最高分
        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("HighScore", highScore);
        }

        // ── 新结算面板（优先）──
        if (settlementPanel != null)
        {
            settlementPanel.Show(score, highScore, currentWave, totalGold, totalFragment);
        }
        else
        {
            // 旧版兼容
            if (scoreResultText != null)
                scoreResultText.text = "Score: " + score;
            if (highScoreText != null)
                highScoreText.text = "Best: " + highScore;
            if (goldResultText != null)
                goldResultText.text = "Gold: +" + totalGold + " (wave +" + waveGold + ")";
            if (fragmentResultText != null)
                fragmentResultText.text = "Shards: +" + totalFragment;
            if (gameOverPanel != null)
                gameOverPanel.SetActive(true);
        }

        Time.timeScale = 0f;
    }
    void UpdateHPText()
    {
        hpText.text = "HP: " + currentHealth;
    }
    void UpdateScoreText()
    {
        scoreText.text = "Score: " + score;
    }
    void UpdateAmmoText()
    {
        WeaponData weapon = CurrentWeapon;
        if (weapon == null) { ammoText.text = ""; return; }

        if (isSpecialMode)
        {
            int ammo = specialAmmo.ContainsKey(specialWeaponIndex) ? specialAmmo[specialWeaponIndex] : 0;
            ammoText.text = weapon.weaponName + "  " + ammo;
        }
        else if (weapon.ammoCapacity == 0)
        {
            ammoText.text = weapon.weaponName + "  ∞";
        }
        else
        {
            int current = weaponAmmo[weapon.weaponType];
            ammoText.text = weapon.weaponName + "  " + current + "/" + weapon.ammoCapacity;
        }
    }
    public void AddKill()
    {
        comboCount++;                           // 连杀数+1
        comboTimer = comboTimeout;              // 重置超时
        int bonusScore = 10 + (comboCount - 1) * 5;  // 第1个=10分 第2个=15分 第3个=20分...
        AddScore(bonusScore);                   // 复用已有的加分逻辑

        // 每日任务上报
        DailyQuestData.ReportProgress(QuestType.KillEnemies, 1);
        if (lastAttackSpecificType == QuestType.PrimaryKills)
            DailyQuestData.ReportProgress(QuestType.PrimaryKills, 1);
        else if (lastAttackSpecificType == QuestType.MeleeKills)
            DailyQuestData.ReportProgress(QuestType.MeleeKills, 1);

        if (comboCount >= 3)
        {
            comboText.text = comboCount + " COMBO!";
        }
    }
    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreText();
    }
    void SwitchToType(WeaponType type)
    {
        isSpecialMode = false;
        UpdateAmmoText();
        for (int i = 0; i < allWeapons.Length; i++)
        {
            if (allWeapons[i].weaponType == type)
            {
                SwitchWeapon(i);
                return;
            }
        }
    }
    void CyclePrimary(int direction = 1)
    {
        isSpecialMode = false;
        UpdateAmmoText();
        if (primaryIndices.Count == 0) return;
        int idx = primaryIndices.IndexOf(currentWeaponIndex);
        if (idx == -1) idx = 0;
        else idx = (idx + direction + primaryIndices.Count) % primaryIndices.Count;
        SwitchWeapon(primaryIndices[idx]);
    }
    void SwitchToSpecial(int listIndex)
    {
        if (listIndex < 0 || listIndex >= validSpecialIndices.Count) return;
        int arrayIndex = validSpecialIndices[listIndex];
        // 没弹药不能切
        int ammo = specialAmmo.ContainsKey(arrayIndex) ? specialAmmo[arrayIndex] : 0;
        if (ammo <= 0) return;
        isSpecialMode = true;
        specialWeaponIndex = arrayIndex;
        fireTimer = specialWeapons[specialWeaponIndex].fireRate;
        UpdateAmmoText();
    }

    void CycleSpecial(int direction)
    {
        if (validSpecialIndices.Count == 0) return;
        // 找到当前 specialWeaponIndex 在 validSpecialIndices 里的位置
        int listIdx = validSpecialIndices.IndexOf(specialWeaponIndex);
        if (listIdx == -1) listIdx = 0;
        // 循环找一个有弹药的
        for (int attempt = 0; attempt < validSpecialIndices.Count; attempt++)
        {
            listIdx = (listIdx + direction + validSpecialIndices.Count) % validSpecialIndices.Count;
            int arrIdx = validSpecialIndices[listIdx];
            int ammo = specialAmmo.ContainsKey(arrIdx) ? specialAmmo[arrIdx] : 0;
            if (ammo > 0)
            {
                SwitchToSpecial(listIdx);
                return;
            }
        }
        // 全没弹药，不切
    }

    void SwitchWeapon(int index)
    {
        if (index < 0 || index >= allWeapons.Length) return;  // 越界保护
        if (index == currentWeaponIndex) return;               // 同一个不管
        currentWeaponIndex = index;
        fireTimer = allWeapons[currentWeaponIndex].fireRate;
        UpdateAmmoText();
        UpdateBarrelSprite();
    }

    void UpdateBarrelSprite() { ApplyCurrentWeaponBarrel(); }
    public void RestoreBarrelSprite() { ApplyCurrentWeaponBarrel(); }
    void ApplyCurrentWeaponBarrel()
    {
        if (barrelSpriteRenderer == null) { Debug.LogWarning("Barrel: barrelSpriteRenderer is null"); return; }
        WeaponData weapon = CurrentWeapon;
        if (weapon == null) { Debug.LogWarning("Barrel: CurrentWeapon is null"); return; }

        // 优先用武器自带的持握图；没有再按类型回退
        Sprite spr = weapon.barrelSprite != null ? weapon.barrelSprite : weapon.weaponType switch
        {
            WeaponType.Shotgun => barrelSpriteShotgun,
            WeaponType.SMG => barrelSpriteSmg,
            WeaponType.Rifle => barrelSpriteRifle,
            WeaponType.Melee => barrelSpriteKnife,
            _ => barrelSpriteSmg   // Pistol / 无图特殊枪 → 占位用 SMG（武器层常驻可见）
        };

        // 只设图，缩放和旋转从 WeaponData 读
        barrelSpriteRenderer.sprite = spr;

        float s = weapon.barrelScale > 0.001f ? weapon.barrelScale : 1f;
        barrelSpriteRenderer.transform.localScale = new Vector3(s, s, 1f);
        barrelSpriteRenderer.transform.localRotation = Quaternion.Euler(0f, 0f, weapon.barrelRotation);
    }
    WeaponData CurrentWeapon
    {
        get
        {
            if (isSpecialMode && specialWeaponIndex >= 0 && specialWeaponIndex < specialWeapons.Length)
                return specialWeapons[specialWeaponIndex];
            return allWeapons[currentWeaponIndex];
        }
    }

    public WeaponType CurrentWeaponType
    {
        get { return allWeapons[currentWeaponIndex].weaponType; }
    }

    // ── 特殊武器弹药 ──
    public void RefillSpecialAmmo(int amount)
    {
        foreach (int idx in validSpecialIndices)
        {
            if (specialAmmo.ContainsKey(idx))
                specialAmmo[idx] += amount;
            else
                specialAmmo[idx] = amount;
        }
        if (isSpecialMode) UpdateAmmoText();
    }

    public void RefillWeaponAmmo(WeaponType type, int amount)
    {
        WeaponData weapon = null;
        foreach (var w in allWeapons)
        {
            if (w.weaponType == type) { weapon = w; break; }
        }
        if (weapon == null || weapon.ammoCapacity == 0) return;
        weaponAmmo[type] = Mathf.Min(amount, weapon.ammoCapacity);
        if (type == allWeapons[currentWeaponIndex].weaponType)
            UpdateAmmoText();
    }

    public void AddSpecialWeapon(int arrayIndex, int initialAmmo)
    {
        if (arrayIndex < 0 || arrayIndex >= specialWeapons.Length) return;
        if (specialWeapons[arrayIndex] == null) return;
        specialAmmo[arrayIndex] = initialAmmo;
        if (!validSpecialIndices.Contains(arrayIndex))
            validSpecialIndices.Add(arrayIndex);
    }

    // AddAmmo 已砍——新弹药系统不需要弹药箱补给
    // 弹药在 P0 ③ 掉落改造时通过精英武器 / 段间补给恢复

    // ── 拾取道具效果 ──
    public void Heal(int amount)
    {
        int effectiveMax = maxHealth + (upgrades != null ? upgrades.MaxHealthBonus : 0);
        currentHealth = Mathf.Min(currentHealth + amount, effectiveMax);
        UpdateHPText();
    }

    public void ApplyMaxHealthUpgrade()
    {
        int effectiveMax = maxHealth + (upgrades != null ? upgrades.MaxHealthBonus : 0);
        currentHealth = effectiveMax;  // 升级血量时回满
        UpdateHPText();
    }

    public int EffectiveMaxHealth
    {
        get { return maxHealth + (upgrades != null ? upgrades.MaxHealthBonus : 0); }
    }

    public void ActivateSpeedBoost(float duration)
    {
        speedBoostTimer = duration;
    }

    public void ActivateInvincibility(float duration)
    {
        invincibleTimer = duration;
    }

    public void DeactivateInvincibility()
    {
        invincibleTimer = 0f;
    }

    // ── 手雷 ──
    void ThrowGrenade()
    {
        if (grenadePrefab == null) return;
        if (grenadeCount <= 0) return;
        grenadeCount--;
        UpdateGrenadeText();

        GameObject go = Instantiate(grenadePrefab, firePoint.position, Quaternion.identity);
        Grenade grenade = go.GetComponent<Grenade>();
        if (grenade != null)
        {
            Vector2 dir = gunTransform != null ? gunTransform.up : transform.up;
            grenade.Throw(dir);
        }
    }

    void UpdateGrenadeText()
    {
        if (grenadeText != null)
            grenadeText.text = "Grenade: " + grenadeCount;
    }

    public void AddGrenade(int amount)
    {
        grenadeCount += amount;
        UpdateGrenadeText();
    }

    // ── 金币/碎片 ──
    public void AddGold(int amount)
    {
        gold += amount;
        UpdateGoldText();
        DailyQuestData.ReportProgress(QuestType.CollectGold, amount);
    }

    public void AddFragment(int amount)
    {
        fragment += amount;
        UpdateFragmentText();
    }

    void UpdateFragmentText()
    {
        if (fragmentText != null) fragmentText.text = "Shards: " + fragment;
    }

    void UpdateGoldText()
    {
        if (goldText != null) goldText.text = "Gold: " + gold;
    }

    // ── F键捡武器 ──
    void PickupNearbyWeapon()
    {
        if (nearbyWeapon == null) return;
        nearbyWeapon.Pickup(this);
        nearbyWeapon = null;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        WeaponDrop wd = other.GetComponent<WeaponDrop>();
        if (wd != null)
            nearbyWeapon = wd;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        WeaponDrop wd = other.GetComponent<WeaponDrop>();
        if (wd != null && nearbyWeapon == wd)
            nearbyWeapon = null;
    }

    // ── 暂停 ──
    public void TogglePause()
    {
        isPaused = !isPaused;
        if (isPaused)
        {
            Time.timeScale = 0f;
            if (pausePanel != null) pausePanel.SetActive(true);
        }
        else
        {
            Time.timeScale = 1f;
            if (pausePanel != null) pausePanel.SetActive(false);
        }
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
