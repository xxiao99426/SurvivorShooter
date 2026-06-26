using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class WaveSpawner : MonoBehaviour
{
    [SerializeField] private EnemyData[] availableEnemies;
    [SerializeField] private EnemyData bossEnemy;
    [SerializeField] private int enemiesPerWave = 3;
    [SerializeField] private EnemyPool enemyPool;
    [SerializeField] private Text waveText;
    [SerializeField] private UpgradePanelManager upgradePanel;
    [SerializeField] private PlayerUpgrades playerUpgrades;
    [SerializeField] private UpgradeData[] allUpgrades;       // 全部可能的升级卡
    [SerializeField] private float eliteChance = 0.15f;        // 精英基础概率
    [SerializeField] private int maxElitesPerWave = 2;
    [SerializeField] private int specialAmmoRefill = 3;         // 每波清场补特殊弹药量
    [SerializeField] private BackgroundScroller bgScroller;      // 背景切换
    [SerializeField] private CameraFollow camFollow;              // 摄像机
    [SerializeField] private float wallTopY = 2f;         // 街上边界
    [SerializeField] private float wallBottomY = -2f;     // 街下边界
    [SerializeField] private float bossTopY = 6f;         // Boss广场上边界
    [SerializeField] private float bossBottomY = -6f;     // Boss广场下边界
    [SerializeField] private GameObject streetWalls;      // 街道墙组
    [SerializeField] private GameObject bossWalls;        // Boss墙组（默认不激活）

    private float currentTopY, currentBottomY;

    [SerializeField] private int currentWave;
    public int CurrentWave => currentWave;     // 结算用
    [SerializeField] private float walkDistance = 10f;       // 两波之间走的距离
    [SerializeField] private float firstWalkDistance = 8f;  // 开局走多远刷第一波

    private int aliveCount;
    private float nextSpawnX;
    private float leftBoundaryX;      // 每波锁定左边界
    private bool waveActive;
    private bool waitingForUpgrade;
    private float waveTextTimer;

    private void Start()
    {
        currentTopY    = wallTopY;
        currentBottomY = wallBottomY;
        leftBoundaryX  = 0f;
        if (bossWalls != null) bossWalls.SetActive(false);
        nextSpawnX     = firstWalkDistance;
        if (waveText != null) waveText.text = "";
        nextSpawnX     = firstWalkDistance;
    }

    /// <summary>存档恢复：从指定波次之后开始</summary>
    public void SetWave(int wave)
    {
        currentWave = wave;
        var player = GameObject.FindWithTag("Player");
        nextSpawnX = (player != null) ? player.transform.position.x + 2f : 10f;
        waveActive = false;
    }

    private void Update()
    {
        // ── 玩家边界 ──
        var p = GameObject.FindWithTag("Player");
        if (p != null)
        {
            Camera cam = Camera.main;
            float camHalfW = cam.orthographicSize * cam.aspect;
            Vector3 pp = p.transform.position;
            Rigidbody2D prb = p.GetComponent<Rigidbody2D>();

            // 不能退过本波起点
            if (pp.x < leftBoundaryX + 0.5f) { pp.x = leftBoundaryX + 0.5f; if (prb != null) prb.linearVelocity = new Vector2(0, prb.linearVelocity.y); }

            // 永远不超出摄像机左右边缘
            float leftLimit = cam.transform.position.x - camHalfW + 0.5f;
            float rightLimit = cam.transform.position.x + camHalfW - 0.5f;
            if (pp.x < leftLimit)  { pp.x = leftLimit;  if (prb != null) prb.linearVelocity = new Vector2(0, prb.linearVelocity.y); }
            if (pp.x > rightLimit) { pp.x = rightLimit; if (prb != null) prb.linearVelocity = new Vector2(0, prb.linearVelocity.y); }

            // 上下边界（跟随当前波次，Boss波更宽）
            if (pp.y > currentTopY - 0.5f)    { pp.y = currentTopY - 0.5f;    if (prb != null) prb.linearVelocity = new Vector2(prb.linearVelocity.x, 0); }
            if (pp.y < currentBottomY + 0.5f) { pp.y = currentBottomY + 0.5f; if (prb != null) prb.linearVelocity = new Vector2(prb.linearVelocity.x, 0); }

            p.transform.position = pp;
        }

        if (waveTextTimer > 0f)
        {
            waveTextTimer -= Time.deltaTime;
            if (waveTextTimer <= 0f && waveText != null)
                waveText.text = "";
        }

        if (waitingForUpgrade)
            return;   // 正在选卡，暂停一切

        if (waveActive)
        {
            if (aliveCount <= 0)
            {
                waveActive = false;

                // 每日任务：存活波次 +1
                DailyQuestData.ReportProgress(QuestType.SurviveWaves, 1);

                // 每波清场补特殊弹药
                var player = GameObject.FindWithTag("Player");
                if (player != null)
                    player.GetComponent<PlayerController>().RefillSpecialAmmo(specialAmmoRefill);

                // 每5波（非Boss波）补手雷
                if (currentWave % 5 == 0 && currentWave % 10 != 0)
                {
                    if (player != null)
                        player.GetComponent<PlayerController>().AddGrenade(1);
                }

                // 中断存档
                if (player != null)
                    player.GetComponent<PlayerController>().SaveGame(currentWave);

                // 第3/6/9…波清场 → 弹出升级
                if (currentWave % 3 == 0)
                {
                    waitingForUpgrade = true;
                    if (player != null)
                    {
                        player.GetComponent<PlayerController>().canAct = false;
                        player.GetComponent<PlayerController>().ActivateInvincibility(999f); // 选卡时无敌
                    }
                    var options = Pick3Upgrades();
                    upgradePanel.Show(options, OnUpgradeSelected);
                }
                else
                {
                    // 设下一个触发位置
                    if (player != null)
                        nextSpawnX = player.transform.position.x + walkDistance;
                }
            }
        }
        else if (!waitingForUpgrade)
        {
            // 走到位置触发
            var player = GameObject.FindWithTag("Player");
            if (player != null && player.transform.position.x >= nextSpawnX)
            {
                Camera cam = Camera.main;
                leftBoundaryX = cam.transform.position.x - cam.orthographicSize * cam.aspect;
                SpawnWave();
            }
        }
    }

    void SpawnWave()
    {
        currentWave++;
        waveActive = true;

        bool isBoss = currentWave % 10 == 0;
        bool isRush = currentWave % 5 == 0 && !isBoss;
        bool tankUnlocked = currentWave >= 3;
        int elitesThisWave = 0;

        // 切背景（用下面 Enter/Exit，不在这里）
        if (isBoss)
        {
            currentTopY    = bossTopY;
            currentBottomY = bossBottomY;
            if (streetWalls != null) streetWalls.SetActive(false);
            if (bossWalls != null)   bossWalls.SetActive(true);
            if (camFollow != null)   camFollow.Lock();
            if (bgScroller != null)  bgScroller.EnterBossArena(Camera.main.transform.position.x);
        }
        else
        {
            currentTopY    = wallTopY;
            currentBottomY = wallBottomY;
            if (bossWalls != null)   bossWalls.SetActive(false);
            if (streetWalls != null) streetWalls.SetActive(true);
            if (bgScroller != null)  bgScroller.ExitBossArena();
            if (camFollow != null)   camFollow.Unlock();
        }

        if (isBoss && bossEnemy != null)
        {
            // Boss 战：广场中间出场
            GameObject boss = enemyPool.GetEnemy(bossEnemy);
            if (boss != null)
            {
                EnemyChaser chaser = boss.GetComponent<EnemyChaser>();
                if (chaser != null) { chaser.data = bossEnemy; chaser.pool = enemyPool; }
                boss.transform.position = new Vector3(Camera.main.transform.position.x, 0, 0);
                boss.SetActive(true);
                aliveCount++;
            }
        }
        else
        {
            int count = isRush ? (enemiesPerWave + currentWave) * 2
                               : enemiesPerWave + currentWave;

            for (int i = 0; i < count; i++)
            {
                EnemyData chosen;
                if (isRush)
                    chosen = availableEnemies[0];
                else
                {
                    int maxIndex = tankUnlocked ? availableEnemies.Length : 1;
                    chosen = availableEnemies[Random.Range(0, maxIndex)];
                }
                SpawnOne(chosen, ref elitesThisWave);
            }
        }

        if (waveText != null)
        {
            if (isBoss)       waveText.text = "⚠ BOSS 战！击败领主前进！";
            else if (isRush)  waveText.text = "⚡ 第 " + currentWave + " 波！RUSH！";
            else              waveText.text = "第 " + currentWave + " 波";
            waveTextTimer = 2.5f;
        }
    }

    void SpawnOne(EnemyData chosen, ref int elitesSpawned)
    {
        // —— 精英判定 ——
        bool elite = false;
        if (chosen.enemyType != EnemyType.Boss && elitesSpawned < maxElitesPerWave)
        {
            float chance = Mathf.Min(eliteChance + currentWave * 0.01f, 0.3f);
            if (Random.value < chance)
            {
                elite = true;
                elitesSpawned++;
            }
        }

        // 从街道右侧画面边缘出现
        float camRight = Camera.main.ViewportToWorldPoint(new Vector3(1, 0, 0)).x;
        float spawnX = camRight + Random.Range(0.5f, 2f);
        float spawnY = Random.Range(currentBottomY + 0.5f, currentTopY - 0.5f);
        Vector2 spawnPos = new Vector2(spawnX, spawnY);
        GameObject enemy = enemyPool.GetEnemy(chosen);
        if (enemy == null) return;

        EnemyChaser chaser = enemy.GetComponent<EnemyChaser>();
        if (chaser != null)
        {
            chaser.data = chosen;
            chaser.pool = enemyPool;
            chaser.isElite = elite;
        }

        enemy.transform.position = spawnPos;
        enemy.SetActive(true);
        aliveCount++;
    }

    // Boss召唤小怪用 — 在指定位置生成敌人
    public GameObject SpawnEnemyAt(Vector2 position, EnemyType type)
    {
        EnemyData chosen = null;
        foreach (var e in availableEnemies)
        {
            if (e.enemyType == type) { chosen = e; break; }
        }
        if (chosen == null && bossEnemy != null && bossEnemy.enemyType == type)
            chosen = bossEnemy;
        if (chosen == null) return null;

        GameObject enemy = enemyPool.GetEnemy(chosen);
        if (enemy == null) return null;

        EnemyChaser chaser = enemy.GetComponent<EnemyChaser>();
        if (chaser != null)
        {
            chaser.data = chosen;
            chaser.pool = enemyPool;
            chaser.isElite = false;
        }

        enemy.transform.position = position;
        enemy.SetActive(true);
        aliveCount++;
        return enemy;
    }

    public void OnEnemyDied()
    {
        aliveCount--;
        if (aliveCount < 0) aliveCount = 0;
    }

    // ── 升级系统 ──
    List<UpgradeData> Pick3Upgrades()
    {
        List<UpgradeData> pool = new List<UpgradeData>(allUpgrades);
        List<UpgradeData> result = new List<UpgradeData>();
        for (int i = 0; i < 3 && pool.Count > 0; i++)
        {
            int idx = Random.Range(0, pool.Count);
            result.Add(pool[idx]);
            pool.RemoveAt(idx);
        }
        // 如果不够 3 张（总卡 < 3），用剩余的补
        while (result.Count < 3 && result.Count > 0)
            result.Add(result[0]);
        return result;
    }

    void OnUpgradeSelected(UpgradeData chosen)
    {
        if (playerUpgrades != null)
            playerUpgrades.Apply(chosen);

        var player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            player.GetComponent<PlayerController>().canAct = true;
            player.GetComponent<PlayerController>().DeactivateInvincibility();
        }

        waitingForUpgrade = false;
        if (player != null)
            nextSpawnX = player.transform.position.x + walkDistance;
    }
}
