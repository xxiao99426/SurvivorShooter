using UnityEngine;
using UnityEngine.UI;
using System.Collections;

/// <summary>
/// 呼叫支援：看广告 → 全屏清小兵 + Boss 扣 20% 血。
/// 每局最多 3 次，冷却 5 波。
/// 按 5 键触发白闪 + 爆炸音效 + 清屏。
/// 挂在场景空物体上。
/// </summary>
public class AirStrikeManager : MonoBehaviour
{
    [SerializeField] private int maxUses = 3;
    [SerializeField] private int cooldownWaves = 5;
    [SerializeField] private float bossDamagePercent = 0.2f;
    [SerializeField] private Text hintText;

    // —— 白闪动画 ——
    [SerializeField] private Image whiteFlashImage;      // HUD 下全屏白色 Image，拖到检视面板
    [SerializeField] private float flashDuration = 0.3f;  // 闪白停留时间
    [SerializeField] private float fadeDuration = 0.2f;   // 渐消时间

    // —— 音效 ——
    [SerializeField] private AudioClip explosionSound;    // boom.wav

    private int remainingUses;
    private int lastUsedWave = -999;
    private AudioSource audioSource;
    private bool isFlashing;                              // 防连点

    void Awake()
    {
        remainingUses = maxUses;

        // 获取或创建 AudioSource
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    /// <summary>是否可用</summary>
    public bool CanUse(int currentWave)
    {
        if (isFlashing) return false;                     // 动画播放中，不可再次触发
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
            ShowHint("Support on cooldown...");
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

    /// <summary>执行清场：音效 + 白闪 + 清敌，三者同时触发</summary>
    void ExecuteStrike()
    {
        // —— 1. 播放爆炸音效 ——
        if (explosionSound != null)
        {
            audioSource.PlayOneShot(explosionSound);
        }

        // —— 2. 白闪动画 ——
        if (whiteFlashImage != null)
        {
            StartCoroutine(WhiteFlash());
        }

        // —— 3. 清屏 ——
        EnemyChaser[] allEnemies = FindObjectsByType<EnemyChaser>(FindObjectsSortMode.None);
        int killed = 0;
        foreach (var enemy in allEnemies)
        {
            if (enemy == null || !enemy.gameObject.activeSelf) continue;

            if (enemy.data != null && enemy.data.enemyType == EnemyType.Boss)
            {
                int bossDamage = Mathf.RoundToInt(enemy.data.maxHealth * bossDamagePercent);
                enemy.TakeDamage(bossDamage);
            }
            else
            {
                enemy.TakeDamage(9999);
                if (!enemy.gameObject.activeSelf)
                    killed++;
            }
        }

        ShowHint("Air support! " + killed + " wiped");
    }

    /// <summary>白闪协程：0.3s 全白 + 0.2s 渐消</summary>
    IEnumerator WhiteFlash()
    {
        isFlashing = true;
        Color c = whiteFlashImage.color;

        // 瞬间变白
        c.a = 1f;
        whiteFlashImage.color = c;
        whiteFlashImage.gameObject.SetActive(true);

        // 保持 0.3s
        yield return new WaitForSeconds(flashDuration);

        // 渐消 0.2s
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            c.a = 1f - (elapsed / fadeDuration);
            whiteFlashImage.color = c;
            yield return null;
        }

        // 收尾：完全透明，隐藏
        c.a = 0f;
        whiteFlashImage.color = c;
        whiteFlashImage.gameObject.SetActive(false);
        isFlashing = false;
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
