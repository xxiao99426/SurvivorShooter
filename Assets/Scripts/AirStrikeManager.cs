using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 呼叫支援：看广告 → 全屏清小兵 + Boss 扣 20% 血。
/// 每局最多 2 次，冷却 5 波。
/// 挂在场景空物体上。
/// </summary>
public class AirStrikeManager : MonoBehaviour
{
    [SerializeField] private int maxUses = 2;
    [SerializeField] private int cooldownWaves = 5;
    [SerializeField] private float bossDamagePercent = 0.2f;
    [SerializeField] private Text hintText;   // 提示文字（如"呼叫支援就绪"）

    private int remainingUses;
    private int lastUsedWave = -999;   // 上次在哪一波用的

    void Awake()
    {
        remainingUses = maxUses;
    }

    /// <summary>是否可用</summary>
    public bool CanUse(int currentWave)
    {
        if (remainingUses <= 0) return false;
        if (currentWave - lastUsedWave < cooldownWaves) return false;
        return true;
    }

    public int RemainingUses => remainingUses;
    public int WavesUntilReady(int currentWave)
    {
        return Mathf.Max(0, cooldownWaves - (currentWave - lastUsedWave));
    }

    /// <summary>尝试呼叫（由 PlayerController 5 键触发）</summary>
    public void TryCall(int currentWave)
    {
        if (!CanUse(currentWave))
        {
            ShowHint("呼叫支援冷却中…");
            return;
        }

        AdManager.ShowRewardedAd(success =>
        {
            if (success)
            {
                remainingUses--;
                lastUsedWave = currentWave;
                ExecuteStrike();
            }
        });
    }

    /// <summary>执行清场</summary>
    void ExecuteStrike()
    {
        // —— 全场小兵 ——
        EnemyChaser[] allEnemies = FindObjectsByType<EnemyChaser>();
        int killed = 0;
        foreach (var enemy in allEnemies)
        {
            if (enemy == null || !enemy.gameObject.activeSelf) continue;

            // Boss 扣比例血
            if (enemy.data != null && enemy.data.enemyType == EnemyType.Boss)
            {
                int bossDamage = Mathf.RoundToInt(enemy.data.maxHealth * bossDamagePercent);
                enemy.TakeDamage(bossDamage);
            }
            else
            {
                // 小兵直接杀
                enemy.TakeDamage(9999);
                if (!enemy.gameObject.activeSelf)
                    killed++;
            }
        }

        ShowHint("呼叫支援！歼灭 " + killed + " 个敌人");

        // TODO：以后加动画/特效在这里
    }

    void ShowHint(string msg)
    {
        if (hintText != null)
        {
            hintText.text = msg;
            hintText.gameObject.SetActive(true);
            CancelInvoke(nameof(ClearHint));
            Invoke(nameof(ClearHint), 2f);
        }
        else
        {
            Debug.Log("[AirStrike] " + msg);
        }
    }

    void ClearHint()
    {
        if (hintText != null) hintText.gameObject.SetActive(false);
    }
}
