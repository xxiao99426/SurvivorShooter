using UnityEngine;

public class Grenade : MonoBehaviour
{
    [SerializeField] private float throwSpeed = 18f;
    [SerializeField] private float fuseTime = 1.2f;
    [SerializeField] private float explosionRadius = 4f;
    [SerializeField] private int damage = 30;
    [SerializeField] private AudioClip explosionClip;

    private float timer;
    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Throw(Vector2 direction)
    {
        timer = fuseTime;
        rb.linearVelocity = direction * throwSpeed;
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
            Explode();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
            Explode();
    }

    void Explode()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, explosionRadius);
        foreach (Collider2D hit in hits)
        {
            if (!hit.CompareTag("Enemy")) continue;
            EnemyChaser enemy = hit.GetComponent<EnemyChaser>();
            if (enemy != null)
                enemy.TakeDamage(damage);
        }

        if (explosionClip != null)
            AudioSource.PlayClipAtPoint(explosionClip, transform.position);

        Destroy(gameObject);
    }
}
