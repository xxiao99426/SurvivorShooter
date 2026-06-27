using UnityEngine;
using System.Collections;

public class Grenade : MonoBehaviour
{
    [SerializeField] private float throwSpeed = 18f;
    [SerializeField] private float fuseTime = 1.2f;
    [SerializeField] private float explosionRadius = 4f;
    [SerializeField] private int damage = 30;
    [SerializeField] private float spinSpeed = 720f;
    [SerializeField] private float explosionDuration = 0.3f;
    [SerializeField] private float explosionScale = 3f;
    [SerializeField] private float shakeStrength = 0.3f;
    [SerializeField] private float shakeDuration = 0.1f;
    [SerializeField] private Sprite explosionSprite;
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
        transform.Rotate(0, 0, spinSpeed * Time.deltaTime);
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
        // 伤害
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, explosionRadius);
        foreach (Collider2D hit in hits)
        {
            if (!hit.CompareTag("Enemy")) continue;
            EnemyChaser enemy = hit.GetComponent<EnemyChaser>();
            if (enemy != null)
                enemy.TakeDamage(damage);
        }

        // 音效
        if (explosionClip != null)
            AudioSource.PlayClipAtPoint(explosionClip, transform.position);

        // 爆炸视觉
        if (explosionSprite != null)
            StartCoroutine(ExplosionVFX());

        // 震动
        Camera.main.GetComponent<CameraShake>()?.Shake(shakeStrength, shakeDuration);

        // 移除碰撞体，防止重复触发，等动画播完销毁
        var col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;
        var sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.enabled = false;
        Destroy(gameObject, explosionDuration + 0.05f);
    }

    IEnumerator ExplosionVFX()
    {
        var go = new GameObject("ExplosionVFX", typeof(SpriteRenderer));
        go.transform.position = transform.position;
        go.transform.localScale = Vector3.one;
        var sr = go.GetComponent<SpriteRenderer>();
        sr.sprite = explosionSprite;
        sr.sortingLayerName = "Default";
        sr.sortingOrder = 100;

        float elapsed = 0f;
        while (elapsed < explosionDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / explosionDuration;
            float scale = Mathf.Lerp(0.5f, explosionScale, t);
            go.transform.localScale = new Vector3(scale, scale, 1);
            sr.color = new Color(1, 1, 1, 1f - t);
            yield return null;
        }
        Destroy(go);
    }
}
