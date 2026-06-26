using UnityEngine;

public class AreaWarning : MonoBehaviour
{
    [SerializeField] private float warningDuration = 1f;
    [SerializeField] private int damage = 1;
    [SerializeField] private SpriteRenderer fillSprite;      // 红色填充（渐显）
    [SerializeField] private SpriteRenderer borderSprite;    // 红色边框（闪烁）

    private float timer;
    private bool exploded;

    void OnEnable()
    {
        timer = warningDuration;
        exploded = false;
        if (fillSprite != null)
            fillSprite.color = new Color(1f, 0.2f, 0.2f, 0f);
    }

    void Update()
    {
        timer -= Time.deltaTime;

        // 渐显
        if (fillSprite != null && timer > 0f)
        {
            float progress = 1f - (timer / warningDuration);
            fillSprite.color = new Color(1f, 0.2f, 0.2f, progress * 0.5f);
        }

        // 边框闪烁
        if (borderSprite != null)
            borderSprite.enabled = Mathf.FloorToInt(timer * 8f) % 2 == 0;

        // 到时间炸
        if (timer <= 0f && !exploded)
            Explode();
    }

    void Explode()
    {
        exploded = true;
        // 检测圈内玩家
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, transform.localScale.x * 0.5f);
        foreach (Collider2D hit in hits)
        {
            if (!hit.CompareTag("Player")) continue;
            PlayerController pc = hit.GetComponent<PlayerController>();
            if (pc != null)
                pc.TakeDamage(damage);
            break;
        }
        Destroy(gameObject);
    }

    // 设置伤害（由 EnemyChaser 调用）
    public void SetDamage(int dmg)
    {
        damage = dmg;
    }
}
