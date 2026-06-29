using UnityEngine;

public enum CurrencyType { Gold, Fragment }

public class CurrencyDrop : MonoBehaviour
{
    [SerializeField] private CurrencyType currencyType;
    [SerializeField] private int amount = 1;
    [SerializeField] private float lifeTime = 10f;
    [SerializeField] private float magnetRange = 3f;
    [SerializeField] private float magnetSpeed = 25f;       // 快速吸附，玩家不停金币不追着跑
    [SerializeField] private Sprite goldSprite;             // 金币图
    [SerializeField] private Sprite fragmentSprite;         // 碎片图

    private float timer;

    void OnEnable()
    {
        timer = lifeTime;
        ApplyVisual();
    }

    /// <summary>按货币类型显示对应的图（金币/碎片）</summary>
    void ApplyVisual()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr == null) return;
        Sprite s = currencyType == CurrencyType.Gold ? goldSprite : fragmentSprite;
        if (s != null) sr.sprite = s;
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            Destroy(gameObject);
            return;
        }

        // 磁铁吸引
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            PlayerUpgrades upg = player.GetComponent<PlayerUpgrades>();
            PlayerController pc = player.GetComponent<PlayerController>();
            float effectiveRange = magnetRange * (upg != null ? upg.MagnetRangeMult : 1f) * (pc != null ? pc.PermMagnetMult : 1f);
            float dist = Vector2.Distance(transform.position, player.transform.position);
            if (dist < effectiveRange)
            {
                Vector2 dir = (player.transform.position - transform.position).normalized;
                transform.position += (Vector3)(dir * magnetSpeed * Time.deltaTime);
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        PlayerController pc = other.GetComponent<PlayerController>();
        if (pc == null) return;

        if (currencyType == CurrencyType.Gold)
            pc.AddGold(amount);
        else
            pc.AddFragment(amount);

        Destroy(gameObject);
    }

    // 生成器：在指定位置创建金币/碎片
    public static CurrencyDrop Spawn(CurrencyDrop prefab, Vector2 position, CurrencyType type, int amount)
    {
        CurrencyDrop drop = Instantiate(prefab, position, Quaternion.identity);
        drop.currencyType = type;
        drop.amount = amount;
        drop.ApplyVisual();
        return drop;
    }
}
