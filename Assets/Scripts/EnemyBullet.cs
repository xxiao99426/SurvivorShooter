using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    [SerializeField] private float speed = 8f;
    [SerializeField] private float lifeTime = 3f;

    private float timer;
    private int damage;
    private Vector3 direction;
    private bool isTracking;
    private Transform target;
    private float trackingStrength = 3f;
    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Shoot(Vector3 dir, int dmg, float spd = 8f)
    {
        direction = dir.normalized;
        damage = dmg;
        speed = spd;
        timer = lifeTime;
        isTracking = false;
    }

    public void ShootTracking(Transform target, int dmg)
    {
        this.target = target;
        damage = dmg;
        timer = 5f;
        isTracking = true;
        speed = 5f;   // 追踪弹慢一点
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            Destroy(gameObject);
            return;
        }

        if (isTracking && target != null)
        {
            Vector3 desired = (target.position - transform.position).normalized;
            direction = Vector3.MoveTowards(direction, desired, trackingStrength * Time.deltaTime).normalized;
        }

        transform.position += direction * speed * Time.deltaTime;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        PlayerController pc = other.GetComponent<PlayerController>();
        if (pc != null)
            pc.TakeDamage(damage);
        Destroy(gameObject);
    }
}
