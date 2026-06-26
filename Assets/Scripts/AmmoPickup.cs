using UnityEngine;

public class AmmoPickup : MonoBehaviour
{
    public WeaponType weaponType;
    public int amount = 5;
    private float lifeTimer = 10f;
    private float magnetRange = 3f;
    private float magnetSpeed = 8f;

    void Update()
    {
        lifeTimer -= Time.deltaTime;
        if (lifeTimer <= 0f)
            Destroy(gameObject);

        transform.Rotate(0, 0, 90f * Time.deltaTime);

        // 磁铁：离玩家够近就飞过去（范围吃升级加成）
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
        if (other.CompareTag("Player"))
        {
            // TODO P0③: 弹药箱改为金币/碎片拾取，此处暂时注释
            // other.GetComponent<PlayerController>().AddAmmo(weaponType, amount);
            Destroy(gameObject);
        }
    }
}
