using UnityEngine;
using System.Collections.Generic;

// 子弹行为类型
public enum BulletBehavior { Normal, HomingBounce, Piercing, Explosive }

public class Bullet : MonoBehaviour
{
    public float speed = 20f;
    public int damage;
    private Rigidbody2D rb;
    private float lifeTimer;
    public BulletPool pool;

    // ── 特殊弹道 ——————————————————
    public BulletBehavior behavior;
    public int bounceCount;              // 还能弹射几次
    public float bounceRange = 5f;       // 弹射搜索半径
    public float homingStrength = 4f;    // 追踪转向速度（越大拐弯越快）
    public int pierceCount;              // 穿透剩余次数（仅 Piercing）
    public float explosionRadius = 3f;   // 爆炸半径（仅 Explosive）

    private HashSet<GameObject> hitTargets = new HashSet<GameObject>();  // 本轮已打过的敌人
    private Transform currentTarget;     // 当前追踪目标
    private SpriteRenderer spriteRenderer;

    public void SetSprite(Sprite sprite)
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null && sprite != null)
            spriteRenderer.sprite = sprite;
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void OnEnable()
    {
        hitTargets.Clear();
        currentTarget = null;
    }

    public void Shoot(Vector2 direction)
    {
        lifeTimer = 5f;

        if (behavior == BulletBehavior.HomingBounce)
        {
            FindNearestTarget();
            if (currentTarget != null)
                direction = (currentTarget.position - transform.position).normalized;
        }

        rb.linearVelocity = direction * speed;
    }

    void Update()
    {
        lifeTimer -= Time.deltaTime;
        if (lifeTimer <= 0f)
        {
            pool.ReturnBullet(gameObject);
            return;
        }

        if (behavior == BulletBehavior.HomingBounce)
            SteerTowardTarget();
    }

    // ── 追踪转向 ——————————————————
    void SteerTowardTarget()
    {
        // 目标失效就换一个
        if (currentTarget == null || !currentTarget.gameObject.activeSelf)
            FindNearestTarget();

        if (currentTarget == null)
            return;   // 没敌人可追，直飞

        Vector2 currentDir = rb.linearVelocity.normalized;
        Vector2 desiredDir = (currentTarget.position - transform.position).normalized;
        Vector2 newDir = Vector2.MoveTowards(currentDir, desiredDir, homingStrength * Time.deltaTime);
        rb.linearVelocity = newDir * speed;
    }

    void FindNearestTarget()
    {
        currentTarget = null;
        float nearestDist = bounceRange;

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, bounceRange);
        foreach (Collider2D hit in hits)
        {
            if (!hit.CompareTag("Enemy")) continue;
            if (!hit.gameObject.activeSelf) continue;
            if (hitTargets.Contains(hit.gameObject)) continue;   // 不打重复目标

            float dist = Vector2.Distance(transform.position, hit.transform.position);
            if (dist < nearestDist)
            {
                nearestDist = dist;
                currentTarget = hit.transform;
            }
        }
    }

    // ── 命中 ——————————————————
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Enemy")) return;

        EnemyChaser enemy = other.GetComponent<EnemyChaser>();
        if (enemy == null) return;

        // 弹射链内不重复打同一敌人
        if (hitTargets.Contains(other.gameObject)) return;

        hitTargets.Add(other.gameObject);
        enemy.TakeDamage(damage);

        // ── 追踪弹射 ——————————————————
        if (behavior == BulletBehavior.HomingBounce && bounceCount > 0)
        {
            bounceCount--;
            FindNearestTarget();

            if (currentTarget != null)
            {
                Vector2 newDir = (currentTarget.position - transform.position).normalized;
                rb.linearVelocity = newDir * speed;
                return;
            }
        }

        // ── 穿透 ——————————————————
        if (behavior == BulletBehavior.Piercing && pierceCount > 0)
        {
            pierceCount--;
            return;   // 继续飞，不回收
        }

        // ── 爆炸 ——————————————————
        if (behavior == BulletBehavior.Explosive)
        {
            Collider2D[] aoeHits = Physics2D.OverlapCircleAll(transform.position, explosionRadius);
            foreach (Collider2D aoeHit in aoeHits)
            {
                if (!aoeHit.CompareTag("Enemy")) continue;
                if (aoeHit.gameObject == other.gameObject) continue;  // 已打过
                EnemyChaser aoeEnemy = aoeHit.GetComponent<EnemyChaser>();
                if (aoeEnemy != null)
                    aoeEnemy.TakeDamage(damage);
            }
        }

        pool.ReturnBullet(gameObject);
    }
}
