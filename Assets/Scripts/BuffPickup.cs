using UnityEngine;

public enum BuffType { Health, Speed, Invincibility }

public class BuffPickup : MonoBehaviour
{
    public BuffType buffType;
    public int healAmount = 2;             // 血包专用
    public float buffDuration = 5f;        // 加速/无敌专用
    private float lifeTimer = 10f;
    private float magnetRange = 3f;
    private float magnetSpeed = 8f;

    void Update()
    {
        lifeTimer -= Time.deltaTime;
        if (lifeTimer <= 0f)
            Destroy(gameObject);

        // 磁铁（范围吃升级加成）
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

        switch (buffType)
        {
            case BuffType.Health:
                pc.Heal(healAmount);
                break;
            case BuffType.Speed:
                pc.ActivateSpeedBoost(buffDuration);
                break;
            case BuffType.Invincibility:
                pc.ActivateInvincibility(buffDuration);
                break;
        }

        Destroy(gameObject);
    }
}
